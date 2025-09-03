using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Service.MQTT;
using OpenTap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Threading;
using System.Threading.Tasks;
using vxlapi_NET;


namespace ManagementTestSystem.Service.PlanoTeste
{
    public class DynamicCanFDTestStep : TestStepCustom
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern int WaitForSingleObject(int handle, int timeOut);

        private IResultListener _resultListener;

        private XLDriver _xl = new XLDriver();
        private int _portHandle;
        private static int eventHandle = -1;
        private uint _chan1, _chan2;
        private static UInt64 txMask = 0;
        private static UInt64 rxMask = 0;
        private static bool blockRxThread = false;
        private static Thread rxThread;
        private byte DigitalOutput = 0;
        private byte RXDigitalInput = 0;
        private bool WaitRead = false;
        private int[] AnalogInput = new int[8];
        private DynamicCommand comando;
        private string ResultRead = "";
        private string CurrentBitInfo = "";
        private string NewBitStatus = "";

        //[Display("CAN1 ID")] public uint Can1Id { get; set; } = 0x80;
        //[Display("CAN2 ID")] public uint Can2Id { get; set; } = 0x81;

        private const string AppName = "OpenTapCanApp";

        public string StepName { get; set; }
        public DynamicInstrument Instrument { get; set; }
        public string CommandName { get; set; }

        public DynamicCanFDTestStep(IResultListener resultListener)
        {
            _resultListener = resultListener;
        }


        public override async void Run()
        {
            try
            {
                ResultRead = "";
                comando = Instrument?.GetCommand(CommandName);

                if(comando == null || comando.Command == null)
                {
                    Verdict = Verdict.Fail;
                    PublishLog("Erro", "Comando não encontrado!");
                    return;
                }


                var config = new XLClass.xl_driver_config();
                var status = _xl.XL_GetDriverConfig(ref config);
                if (status != XLDefine.XL_Status.XL_SUCCESS)
                {
                    Verdict = Verdict.Fail;
                    PublishLog("Erro", "Erro ao obter configuração");
                }
                    

                EnsureChannelConfig(AppName, 0,ref txMask); //CAN1
                EnsureChannelConfig(AppName, 1,ref rxMask); //CAN2

                (_chan1, _chan2) = FindCanChannels(config);

                ulong mask = (1UL << (int)_chan1) | (1UL << (int)_chan2);
                ulong permission = mask;

                status = _xl.XL_OpenPort(ref _portHandle, AppName, mask, ref permission, 16000,
                                          XLDefine.XL_InterfaceVersion.XL_INTERFACE_VERSION_V4,
                                          XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN);
                if (status != XLDefine.XL_Status.XL_SUCCESS)
                {
                    Verdict = Verdict.Fail;
                    PublishLog("Erro", $"Erro ao abrir porta");
                }
                    

                // Set CAN FD config
                XLClass.XLcanFdConf canFdConf = new XLClass.XLcanFdConf();

                // arbitration bitrate
                canFdConf.arbitrationBitRate = 1000000;
                canFdConf.tseg1Abr = 6;
                canFdConf.tseg2Abr = 3;
                canFdConf.sjwAbr = 2;

                // data bitrate
                canFdConf.dataBitRate = canFdConf.arbitrationBitRate * 2;
                canFdConf.tseg1Dbr = 6;
                canFdConf.tseg2Dbr = 3;
                canFdConf.sjwDbr = 2;
                canFdConf.options = 0;

                status = _xl.XL_CanFdSetConfiguration(_portHandle, mask, canFdConf);
                if (status != XLDefine.XL_Status.XL_SUCCESS)
                {
                    Verdict = Verdict.Fail;
                    PublishLog("Erro", $"Erro ao configurar CAN FD");
                    return;
                }
                    

                // Get RX event handle
                status = _xl.XL_SetNotification(_portHandle, ref eventHandle, 1);
                if (status != XLDefine.XL_Status.XL_SUCCESS)
                {
                    Verdict = Verdict.Fail;
                    PublishLog("Erro", $"Erro ao configurar  RX event handle");
                    return;
                }
                    

                _xl.XL_ActivateChannel(_portHandle, mask, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN,XLDefine.XL_AC_Flags.XL_ACTIVATE_RESET_CLOCK);
                if (status != XLDefine.XL_Status.XL_SUCCESS)
                {
                    Verdict = Verdict.Fail;
                    PublishLog("Erro", $"Erro ao ativar o canal");
                    return;
                }
                    

                rxThread = new Thread(new ThreadStart(RXThread));
                rxThread.Start();

                //Envia Comando
                var identificador = uint.Parse(Instrument.Identifier.ToLower().Replace("0x", ""), NumberStyles.AllowHexSpecifier);

                NewBitStatus = comando.Command;

                if ((TipoComandoCAN)comando.TipoComandoCAN == TipoComandoCAN.Escrita)
                {
                    //Realiza Leitura do Status Atual
                    ReadCan(identificador);

                    // 2. Aguarda leitura (timeout de 1 segundo)
                    while (WaitRead) Thread.Sleep(250);

                    Console.WriteLine(CurrentBitInfo);

                    if(NewBitStatus != "0b00000000" && NewBitStatus != "0b11111111")
                        NewBitStatus = MapNewBitStatus(CurrentBitInfo, comando.PosicaoLeitura, comando.Valor, NewBitStatus);
                }

                SendCan(identificador, NewBitStatus, comando.TipoComandoCAN);
                
                while (WaitRead) Thread.Sleep(250);
                //WaitRead = ((TipoComandoCAN)comando.TipoComandoCAN == TipoComandoCAN.Leitura ? true : false);

                //while (WaitRead)
                //{
                //    Console.WriteLine("Leitura Realizada");
                //}

                if ((TipoComandoCAN)comando.TipoComandoCAN == TipoComandoCAN.Leitura)
                {
                    PublishLog("Resultado", ResultRead);
                    Resultado = ResultRead;
                }
                
                Verdict = Verdict.Pass;
            }
            catch (Exception ex)
            {
                PublishLog("Erro", $"{ex.Message}");
                Verdict = Verdict.Error;
            }
            finally
            {

                var input = new TestPlanDTO()
                {
                    PlanTestName = PlanTestName,
                    StepName = StepName,
                    Name = Name,
                    Order = StepOrder,
                    Type = Type,
                    Description = Description,
                    Status = Verdict.ToString(),
                    Result = Resultado,
                    ExecutionDate = DateTime.Now,
                };

                TestPlantExecutionService.Insert(input);

                MQTTService.PublishMessageAsync(input);

                if (rxThread != null)
                    rxThread.Abort();

                _xl.XL_ClosePort(_portHandle);
                _xl.XL_CloseDriver();
                OpenTap.TapThread.Sleep(500);
            }

        }

        private void EnsureChannelConfig(string appName, uint appChannel, ref UInt64 chMask)
        {
            XLDefine.XL_HardwareType hwType = XLDefine.XL_HardwareType.XL_HWTYPE_NONE;
            uint hwIndex = 0;
            uint hwChannel = 0;

            var status = _xl.XL_GetApplConfig(appName, appChannel, ref hwType, ref hwIndex, ref hwChannel, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN);

            if (status != XLDefine.XL_Status.XL_SUCCESS)
            {
                Log.Info($"Configuração '{appName}' não encontrada. Tentando criar...");

                // Buscando hardware detectado
                var driverConfig = new XLClass.xl_driver_config();
                _xl.XL_GetDriverConfig(ref driverConfig);

                for (int i = 0; i < driverConfig.channelCount; i++)
                {
                    var channel = driverConfig.channel[i];

                    if ((channel.channelCapabilities & XLDefine.XL_ChannelCapabilities.XL_CHANNEL_FLAG_CANFD_ISO_SUPPORT) != 0)
                    {
                        hwType = channel.hwType;
                        hwIndex = channel.hwIndex;
                        hwChannel = channel.hwChannel;
                        
                        var configStatus = _xl.XL_SetApplConfig(appName, appChannel, XLDefine.XL_HardwareType.XL_HWTYPE_NONE, 0, 0, XLDefine.XL_BusTypes.XL_BUS_TYPE_CAN);

                        if (configStatus == XLDefine.XL_Status.XL_SUCCESS)
                        {
                            Log.Info($"Canal: {0} CAN associado à aplicação '{appName}' com sucesso.");
                        }
                        else
                        {
                            PublishLog("Erro", $"Erro ao configurar canal CAN: {configStatus}");
                        }

                        return;
                    }
                }

                PublishLog("Erro", $"Nenhum canal CAN disponível para configurar");
            }
            else
            {
                Log.Info($"Canal '{appName}' já está configurado.");
            }
            chMask = _xl.XL_GetChannelMask(hwType, (int)hwIndex, (int)hwChannel);
        }


        private (uint, uint) FindCanChannels(XLClass.xl_driver_config cfg)
        {
            uint? can1 = null, can2 = null;

            for (uint i = 0; i < cfg.channelCount; i++)
            {
                var ch = cfg.channel[i];

                // Verifica se é canal CAN e está disponível
                if (ch.channelBusCapabilities.HasFlag(XLDefine.XL_BusCapabilities.XL_BUS_ACTIVE_CAP_CAN))
                {
                    if (can1 == null)
                        can1 = i;
                    else if (can2 == null)
                    {
                        can2 = i;
                        break;
                    }
                }
            }

            if (can1 == null || can2 == null)
                PublishLog("Erro", $"Não foi possível encontrar dois canais CAN válidos.");

            return (can1.Value, can2.Value);
        }

        public string MapNewBitStatus(string currentStatus, int ledIndex, string value, string comando)
        {
            if (!currentStatus.StartsWith("0b"))
                throw new ArgumentException("A string deve começar com '0b'.");

            string bits = currentStatus.Substring(2).PadLeft(8, '0');

            if (ledIndex < 0 || ledIndex > 7)
                throw new ArgumentOutOfRangeException(nameof(ledIndex), "Índice deve estar entre 0 e 7.");

            char[] bitArray = bits.ToCharArray();

            // Converter o índice (0 = bit menos significativo, direita)
            int bitPos = 7 - ledIndex;

            char newValue = new char();

            if (string.IsNullOrEmpty(value))
            {
                string bitComando = comando.Substring(2).PadLeft(8, '0');
                char[] bitComandoArray = bitComando.ToCharArray();
                newValue = bitComandoArray[7 - ledIndex];
            }
            else
            {
                newValue = value.ToCharArray().FirstOrDefault();
            }

            bitArray[bitPos] = newValue;

            return "0b" + new string(bitArray);
        }

        private void SendCan(uint messageId, string data, int tipoComando)
        {
            var dados = new List<ResultColumn>();
            var resultadoErro = new string[] { };
            ResultColumn[] colunasArray;

            XLDefine.XL_Status txStatus;
            // Create an event collection with 1 message (events)
            XLClass.xl_canfd_event_collection xlEventCollection = new XLClass.xl_canfd_event_collection(1);

            // event 1
            xlEventCollection.xlCANFDEvent[0].tag = XLDefine.XL_CANFD_TX_EventTags.XL_CAN_EV_TAG_TX_MSG;
            xlEventCollection.xlCANFDEvent[0].tagData.canId = messageId;  // ID da placa UAS.
            xlEventCollection.xlCANFDEvent[0].tagData.dlc = XLDefine.XL_CANFD_DLC.DLC_CANFD_20_BYTES;
            xlEventCollection.xlCANFDEvent[0].tagData.msgFlags = XLDefine.XL_CANFD_TX_MessageFlags.XL_CAN_TXMSG_FLAG_EDL;

            xlEventCollection.xlCANFDEvent[0].tagData.data[1] = (byte)((TipoComandoCAN)tipoComando == TipoComandoCAN.Leitura ? 0x00 : 0x0FF);  // Informa que é um comando para saída DIGITAL.
            xlEventCollection.xlCANFDEvent[0].tagData.data[2] = (byte)BinToDecimal(data.ToLower());  // Valor para saída digital da placa UAS.
            xlEventCollection.xlCANFDEvent[0].tagData.data[3] = 0x00;  // Entrada digital. Comando irrelevante.
            
            uint messageCounterSent = 0;
            txStatus = _xl.XL_CanTransmitEx(_portHandle, txMask, ref messageCounterSent, xlEventCollection);
            if (txStatus != XLDefine.XL_Status.XL_SUCCESS)
            {
                PublishLog("Erro", $"Send CAN - {txStatus}");
                return;
            }

            if((TipoComandoCAN)tipoComando == TipoComandoCAN.Leitura)
                WaitRead = true;

        }

        private void ReadCan(uint messageId)
        {
            var dados = new List<ResultColumn>();
            var resultadoErro = new string[] { };
            ResultColumn[] colunasArray;

            XLDefine.XL_Status txStatus;
            // Create an event collection with 1 message (events)
            XLClass.xl_canfd_event_collection xlEventCollection = new XLClass.xl_canfd_event_collection(1);

            // event 1
            xlEventCollection.xlCANFDEvent[0].tag = XLDefine.XL_CANFD_TX_EventTags.XL_CAN_EV_TAG_TX_MSG;
            xlEventCollection.xlCANFDEvent[0].tagData.canId = messageId;  // ID da placa UAS.
            xlEventCollection.xlCANFDEvent[0].tagData.dlc = XLDefine.XL_CANFD_DLC.DLC_CANFD_20_BYTES;
            xlEventCollection.xlCANFDEvent[0].tagData.msgFlags = XLDefine.XL_CANFD_TX_MessageFlags.XL_CAN_TXMSG_FLAG_EDL;
            xlEventCollection.xlCANFDEvent[0].tagData.data[1] = 0x00; // Leitura do instrumento
            
            uint messageCounterSent = 0;
            txStatus = _xl.XL_CanTransmitEx(_portHandle, txMask, ref messageCounterSent, xlEventCollection);
            if (txStatus != XLDefine.XL_Status.XL_SUCCESS)
            {
                PublishLog("Erro", $"Read CAN - {txStatus}");
                return;
            }

            WaitRead = true;
        }

        private int BinToDecimal(string bin)
        {
            if (string.IsNullOrWhiteSpace(bin) || !bin.StartsWith("0b"))
                throw new ArgumentException("Formato binário inválido. Deve começar com '0b'.");

            string binary = bin.Substring(2); // Remove o "0b"
            return Convert.ToInt32(binary, 2); // Converte da base 2 para inteiro
        }

        private byte LedsON()
        {
            return 0b11111111;
        }

        private byte LedsOFF()
        {
            return 0b00000000;
        }

        public async void RXThread()
        {
            // Create new object containing received data 
            XLClass.XLcanRxEvent receivedEvent = new XLClass.XLcanRxEvent();

            // Result of XL Driver function calls
            XLDefine.XL_Status xlStatus = XLDefine.XL_Status.XL_SUCCESS;

            // Result values of WaitForSingleObject 
            XLDefine.WaitResults waitResult = new XLDefine.WaitResults();


            // Note: this thread will be destroyed by MAIN
            while (true)
            {
                // Wait for hardware events
                waitResult = (XLDefine.WaitResults)WaitForSingleObject(eventHandle, 1000);

                // If event occurred...
                if (waitResult != XLDefine.WaitResults.WAIT_TIMEOUT)
                {
                    // ...init xlStatus first
                    xlStatus = XLDefine.XL_Status.XL_SUCCESS;

                    // afterwards: while hw queue is not empty...
                    while (xlStatus != XLDefine.XL_Status.XL_ERR_QUEUE_IS_EMPTY)
                    {
                        // ...block RX thread to generate RX-Queue overflows
                        while (blockRxThread) Thread.Sleep(1000);

                        // ...receive data from hardware.
                        xlStatus = _xl.XL_CanReceive(_portHandle, ref receivedEvent);

                        //  If receiving succeed....
                        if (xlStatus == XLDefine.XL_Status.XL_SUCCESS)
                        {

                            uint teste = receivedEvent.tagData.canRxOkMsg.canId;

                            if (receivedEvent.tagData.canRxOkMsg.totalBitCnt <= 0)
                                continue;

                            //if ((TipoComandoCAN)comando.TipoComandoCAN == TipoComandoCAN.Leitura)
                            //    await MapReturnData(receivedEvent.tagData.canRxOkMsg.data);

                            await MapReturnData(receivedEvent.tagData.canRxOkMsg.data);

                        }
                    }
                }
                // No event occurred
            }
        }

        private void PublishLog(string Title, string message)
        {
            var dados = new List<ResultColumn>();
            string[] resultado = new string[] { message };
            dados = new List<ResultColumn>();
            dados.Add(new ResultColumn($"{StepName}", resultado));
            ResultColumn[] colunasArray = dados.ToArray();
            var resultTable = new ResultTable(Title, colunasArray);
            _resultListener.OnResultPublished(Id, resultTable);
        }

        private async Task<bool> MapReturnData(byte[] returnData)
        {
            var dados = new List<ResultColumn>();

            try
            {
                DigitalOutput = returnData[2];
                RXDigitalInput = returnData[3];

                AnalogInput[0] = (returnData[4] << 8) + returnData[5];  // Salva leitura ADC1 da UAS.
                AnalogInput[1] = (returnData[6] << 8) + returnData[7];  // Salva leitura ADC1 da UAS.
                AnalogInput[2] = (returnData[8] << 8) + returnData[9];  // Salva leitura ADC1 da UAS.
                AnalogInput[3] = (returnData[10] << 8) + returnData[11];  // Salva leitura ADC1 da UAS.
                AnalogInput[4] = (returnData[12] << 8) + returnData[13];  // Salva leitura ADC1 da UAS.
                AnalogInput[5] = (returnData[14] << 8) + returnData[15];  // Salva leitura ADC1 da UAS.
                AnalogInput[6] = (returnData[16] << 8) + returnData[17];  // Salva leitura ADC1 da UAS.
                AnalogInput[7] = (returnData[18] << 8) + returnData[19];  // Salva leitura ADC1 da UAS.

                if((ModoLeituraEnum)comando.ModoLeitura == ModoLeituraEnum.BIT)
                {
                    ResultRead = await ObterBitsCorrespondentes(comando.Command, await ByteParaStringBinaria(RXDigitalInput));
                }
                else
                {
                    ResultRead = AnalogInput[comando.PosicaoLeitura].ToString();
                }


                return true;

                //var readOutputByte = await ObterBitsCorrespondentes(comando.Command, await ByteParaStringBinaria(RXDigitalInput));
                //var resultado = new string[] { "" };
                //dados.Add(new ResultColumn($"Comando [1]", (new string[] { comando.Command })));
                //dados.Add(new ResultColumn($"Output [2]", (new string[] { await ByteParaStringBinaria(DigitalOutput) })));
                //dados.Add(new ResultColumn($"Input Response [3]", (new string[] { await ByteParaStringBinaria(RXDigitalInput) })));
                //dados.Add(new ResultColumn($"Input Read", (new string[] { readOutputByte })));

                //dados.Add(new ResultColumn($"AD0", (new string[] { AnalogInput[0].ToString() })));
                //dados.Add(new ResultColumn($"AD1", (new string[] { AnalogInput[1].ToString() })));
                //dados.Add(new ResultColumn($"AD2", (new string[] { AnalogInput[2].ToString() })));
                //dados.Add(new ResultColumn($"AD3", (new string[] { AnalogInput[3].ToString() })));
                //dados.Add(new ResultColumn($"AD4", (new string[] { AnalogInput[4].ToString() })));
                //dados.Add(new ResultColumn($"AD5", (new string[] { AnalogInput[5].ToString() })));
                //dados.Add(new ResultColumn($"AD6", (new string[] { AnalogInput[6].ToString() })));
                //dados.Add(new ResultColumn($"AD7", (new string[] { AnalogInput[7].ToString() })));

                //ResultColumn[] colunasArrayErro = dados.ToArray();
                //var resultTableError = new ResultTable("", colunasArrayErro);

                //_resultListener.OnResultPublished(Id, resultTableError);
                //return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
                return false;
            }
            finally{
                WaitRead = false;
            }
        }

        private async Task<byte[]> ConverterStringParaByteArray(string binario)
        {
            if (string.IsNullOrWhiteSpace(binario) || !binario.StartsWith("0b"))
                throw new ArgumentException("A string deve começar com '0b' e conter apenas dígitos binários.");

            string somenteBits = binario.Substring(2); // Remove o prefixo "0b"

            // Completa à esquerda com zeros para múltiplos de 8 bits
            int padding = 8 - (somenteBits.Length % 8);
            if (padding < 8) somenteBits = new string('0', padding) + somenteBits;

            List<byte> resultado = new List<byte>();

            for (int i = 0; i < somenteBits.Length; i += 8)
            {
                string bloco = somenteBits.Substring(i, 8);
                byte valor = Convert.ToByte(bloco, 2);
                resultado.Add(valor);
            }

            return resultado.ToArray();
        }

        private async  Task<string> ByteParaStringBinaria(byte valor)
        {
            string binario = Convert.ToString(valor, 2).PadLeft(8, '0');
            CurrentBitInfo = "0b" + binario;
            return CurrentBitInfo;
        }


        private async  Task<string> ObterBitsCorrespondentes(string comparador, string resultado)
        {
            if (!comparador.StartsWith("0b") || !resultado.StartsWith("0b"))
                return "";

            string compBits = comparador.Substring(2);
            string resBits = resultado.Substring(2);

            if (compBits.Length != resBits.Length)
                return "";

            List<char> valores = new List<char>();

            for (int i = 0; i < compBits.Length; i++)
            {
                if (compBits[i] == '1')
                    return resBits[i].ToString();
            }

            return "";
        }


    }
}
