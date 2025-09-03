using ManagementTestSystem.App.Shared.Modules;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Services;
using ManagementTestSystem.Service.PlanoTeste;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using OpenTap;
using System.Linq;
using ManagementTestSystem.Domain.Modelos;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using ManagementTestSystem.Domain.Enums;
using vxlapi_NET;
using System.ComponentModel.Design;
using System.Xml.Linq;
using System.Diagnostics.Metrics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace ManagementTestSystem.App.Pages.Telas
{
    public partial class frmCadastroInstrumento : Form
    {
        private DynamicInstrument instrumento = new DynamicInstrument();
        private readonly IInstrumentService _instrumentService;
        private readonly IVisaManager _visaManager;
        public string _instrumentId = "";
        private TreeNode? _deleteNode;

        TextInfo textInfo = new CultureInfo("pt-BR", false).TextInfo;

        public frmCadastroInstrumento(IInstrumentService instrumentService, IVisaManager visaManager)
        {
            InitializeComponent();
            _instrumentService = instrumentService;
            _visaManager = visaManager;
        }

        private void LoadControles(int protocol)
        {
            txtNome.Enabled = true;
            cboInstrumentosConectados.SelectedIndex = -1;
            cboInstrumentosConectados.Enabled = (ProtocolEnum)protocol == ProtocolEnum.CANFD ? false : true;
            txtIdentificador.Enabled = true;
            txtNumroSerie.Enabled = (ProtocolEnum)protocol == ProtocolEnum.CANFD ? false : true;
            txtDescricao.Enabled = true;
            txtEndereco.Enabled = (ProtocolEnum)protocol == ProtocolEnum.CANFD ? false : true;
            cboDLC.Enabled = (ProtocolEnum)protocol == ProtocolEnum.CANFD ? true : false;
            cboTipoComandoCAN.Enabled = (ProtocolEnum)protocol == ProtocolEnum.CANFD ? true : false;
            cboCaracterFinal.Enabled = (ProtocolEnum)protocol == ProtocolEnum.CANFD ? true : false;

            txtComando.Enabled = true;

            cboModo.Enabled = ((ProtocolEnum)protocol == ProtocolEnum.CANFD ) ? true : false;
            cboPosicao.Enabled = ((ProtocolEnum)protocol == ProtocolEnum.CANFD)  ? true : false;

        }

        private void AddInstrument_Load(object sender, EventArgs e)
        {
            try
            {
                _deleteNode = null;

                modFunction.LoadComboEnum<ProtocolEnum>(cboProtocol);
                cboProtocol.SelectedValue = Convert.ToInt16(ProtocolEnum.SCPI);

                modFunction.LoadComboEnum<XLDefine.XL_CANFD_DLC>(cboDLC);
                cboDLC.SelectedValue = Convert.ToInt16(XLDefine.XL_CANFD_DLC.DLC_CANFD_20_BYTES);

                modFunction.LoadComboEnum<TipoComandoCAN>(cboTipoComandoCAN);
                cboTipoComandoCAN.SelectedValue = Convert.ToInt16(TipoComandoCAN.Escrita);

                modFunction.LoadComboEnum<ModoLeituraEnum>(cboModo);
                cboModo.SelectedIndex = -1;

                modFunction.LoadComboEnum<PosicaoLeituraEnum>(cboPosicao);
                cboPosicao.SelectedIndex = -1;

                modFunction.LoadComboCaracterFinal(cboCaracterFinal);
                cboCaracterFinal.SelectedIndex = -1;

                try
                {
                    var devicesConnected = _visaManager.GetInstrumentsList();

                    if (devicesConnected.Any())
                        modFunction.LoadComboDevicesConnectedVisa(cboInstrumentosConectados, devicesConnected);
                }
                catch (Exception ex)
                {
                    OpenTap.Log.Error(null, $"Erro ao obter instrumentos conectados!");
                    OpenTap.Log.Error(null, ex.Message);

                    MessageBox.Show($"Erro ao obter instrumentos conectados: {ex.Message}");
                }
               

                //trvInstrument.Nodes.Clear();
                //trvInstrument.CheckBoxes = false;
                //instrumentList = LoadData();
                //modFunction.LoadComboList(cboInstrument, LoadData());

                LoadControles(Convert.ToInt16(cboProtocol.SelectedValue));

                if (_instrumentId != "")
                    LoadData();
            }
            catch (Exception)
            {

                throw;
            }
           

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
            this.Dispose();

        }

        private void Save(bool showMessage = true)
        {
            if (cboProtocol.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um protocolo!", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((Convert.ToInt32(cboProtocol.SelectedValue) == Convert.ToInt32(ProtocolEnum.SCPI)) &&
                cboInstrumentosConectados.SelectedIndex == -1 &&
                cboInstrumentosConectados.Text == "")
            {
                MessageBox.Show("Selecione um instrumento!", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            instrumento.Name = txtNome.Text;
            instrumento.CustomName = txtNome.Text;
            instrumento.Description = txtDescricao.Text;
            instrumento.Identifier = txtIdentificador.Text;
            instrumento.SerialNumber = txtNumroSerie.Text;
            instrumento.IpAdress = txtEndereco.Text;
            instrumento.DeviceName = cboInstrumentosConectados.Text;
            instrumento.Protocol = Convert.ToInt16(cboProtocol.SelectedValue);

            Guid? result = null;


            if (_instrumentId == "")
            {
                result = _instrumentService.Insert(instrumento);
                if (result != null && showMessage)
                    MessageBox.Show("Cadastro realizado com sucesso", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _instrumentId = result.ToString();
            }
            else
            {
                result = _instrumentService.Update(instrumento);
                if (result != null && showMessage)
                    MessageBox.Show("Cadastro atualizado com sucesso", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            if (result == null)
            {
                MessageBox.Show("Houve um erro ao cadastrar/atualizar o instrumento", "Mensagem", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        public void LoadData()
        {
            instrumento = _instrumentService.GetById(_instrumentId);

            if (instrumento is null)
                return;

            cboProtocol.SelectedValue = instrumento.Protocol;

            if(instrumento.DeviceName is not null)
                cboInstrumentosConectados.SelectedValue = instrumento.DeviceName;
            txtNome.Text = instrumento.Name;
            txtIdentificador.Text = instrumento.Identifier;
            txtNumroSerie.Text = instrumento.SerialNumber ;
            txtDescricao.Text = instrumento.Description;
            txtEndereco.Text = instrumento.IpAdress;

            if (!instrumento.Commands.Any())
                return;

            var listaComandos = instrumento.Commands.OrderBy(x => x.Name);

            foreach (var item in listaComandos)
            {
                //var comando = $"{item.Key} - {item.Value}";
                var comando = $"{item.Name} - {item.Command}";
                var protocolo = Convert.ToInt32(cboProtocol.SelectedValue);

                if (Convert.ToInt32(cboProtocol.SelectedValue) == Convert.ToInt32(ProtocolEnum.CANFD))
                {
                    comando = $"{comando} ({(item.TipoComandoCAN == 0 ? "Escrita" : "Leitura")})";
                }

                trvInstrument.Nodes.Add(comando, comando);
            }
           
            trvInstrument.Refresh();
            trvInstrument.ExpandAll();

        }

        private void trvInstrument_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //if (MessageBox.Show("Would you like to delete checked itens?", "Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    modFunction.RemoveCheckedNodes(trvInstrument.Nodes, itemSelectedList);

        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja realmente excluír este comando?", "Mensagem", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            var protocol = cboProtocol.SelectedIndex == -1 ? 1 : Convert.ToInt32(cboProtocol.SelectedValue);

            modFunction.RemoveNodeDynamicComando<List<DynamicCommand>>(trvInstrument.Nodes, trvInstrument.SelectedNode, instrumento.Commands, protocol);
            Save(false);
        }

        private void cboInstrumentosConectados_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboInstrumentosConectados.SelectedIndex == -1)
            {
                txtIdentificador.Text = "";
                txtNumroSerie.Text = "";
                txtDescricao.Text = "";
                txtEndereco.Text = "";
                return;
            }

            var infoInstrumento = _visaManager.ObtemInformacoes(cboInstrumentosConectados.Text);

            if (infoInstrumento is null || infoInstrumento == "")
                return;

            //MessageBox.Show(infoInstrumento);

            var dados = infoInstrumento.Split(',');

            txtDescricao.Text = dados.Length > 0 ? dados[0].Trim() : "";
            txtIdentificador.Text = dados.Length > 1 ? dados[1].Trim() : "";
            txtNumroSerie.Text = dados.Length > 2 ? dados[2].Trim() : "";
            txtEndereco.Text = dados.Length > 3 ? dados[3].Trim() : "";
        }

        private void btnAdicionarComando_Click(object sender, EventArgs e)
        {
            var novoComando = txtComando.Text;
            var dlc = cboDLC.SelectedIndex == -1 ? 11 : Convert.ToInt32(cboDLC.SelectedValue);
            var tipoComandoCAN = cboTipoComandoCAN.SelectedIndex == -1 ? 0 : Convert.ToInt32(cboTipoComandoCAN.SelectedValue);
            var caraccterFinal = "";
            var modoLeitura = cboModo.SelectedIndex == -1 ? 1 : Convert.ToInt32(cboModo.SelectedValue);
            var posicaoLeitura = cboPosicao.SelectedIndex == -1 ? 0 : Convert.ToInt32(cboPosicao.SelectedValue);
            var valor = txtValor.Text;

            if (cboCaracterFinal.SelectedIndex > -1)
            {
                caraccterFinal = cboCaracterFinal.SelectedValue.ToString();
                if (!txtComando.Text.Contains(caraccterFinal))
                    novoComando = $"{txtComando.Text}{cboCaracterFinal.SelectedValue.ToString()}";
            }

            var comando = $"{txtComandoNome.Text} - {novoComando}";
            var comandos = instrumento.GetCommands();
            var validate = comandos.Where(x => $"{x.Name} - {x.Command}" == comando);
            
            if(_deleteNode != null)
            {

                var protocol = cboProtocol.SelectedIndex == -1 ? 1 : Convert.ToInt32(cboProtocol.SelectedValue);
                modFunction.RemoveNodeDynamicComando<List<DynamicCommand>>(trvInstrument.Nodes, _deleteNode, instrumento.Commands, protocol);
                _deleteNode = null;
            }

            var commandId = instrumento.AddCommand(txtComandoNome.Text, novoComando, dlc, tipoComandoCAN, caraccterFinal, modoLeitura, posicaoLeitura, valor);

            if (Convert.ToInt32(cboProtocol.SelectedValue) == Convert.ToInt32(ProtocolEnum.CANFD))
            {
                comando = $"{comando} ({(Convert.ToInt32(cboTipoComandoCAN.SelectedValue) == 0 ? "Escrita" : "Leitura")})";
            }

            trvInstrument.Nodes.Add(comando, comando);

            var currentNode = trvInstrument.Nodes.Find(comando, false).FirstOrDefault();
            currentNode.Tag = commandId;

            trvInstrument.Refresh();
            trvInstrument.ExpandAll();
            Save(false);

            txtComandoNome.Text = "";
            txtComando.Text ="";
            txtValor.Text = "";
            cboDLC.SelectedValue = Convert.ToInt16(XLDefine.XL_CANFD_DLC.DLC_CANFD_20_BYTES);
            cboTipoComandoCAN.SelectedValue = Convert.ToInt16(TipoComandoCAN.Escrita);
            cboModo.SelectedIndex = -1;
            cboPosicao.SelectedIndex = -1;
            cboCaracterFinal.SelectedIndex = -1;
        }

        private void btnTeste_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(cboInstrumentosConectados.Text);
            //var infoInstrumento = _visaManager.TestCommunication(cboInstrumentosConectados.Text, txtTeste.Text);

            //MessageBox.Show(infoInstrumento);
        }

        private void cboProtocol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProtocol.SelectedIndex == -1)
            {
                cboProtocol.SelectedIndex = -1;
                return;
            }

            LoadControles(Convert.ToInt16(cboProtocol.SelectedValue));

        }

        private void trvInstrument_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var itemList = new DynamicCommand();

            if (Convert.ToInt32(cboProtocol.SelectedValue) == Convert.ToInt32(ProtocolEnum.SCPI))
            {
                itemList = instrumento.Commands.Where(x => $"{x.Name.ToLower()} - {x.Command.ToLower()}" == e.Node.Text.ToLower()).FirstOrDefault();
            }
            else
            {
                itemList = instrumento.Commands.Where(x => $"{x.Name.ToLower()} - {x.Command.ToLower()} ({(x.TipoComandoCAN == 0 ? "escrita" : "leitura")})" == e.Node.Text.ToLower()).FirstOrDefault();
            }

            if (itemList == null || itemList.Name == null)
                return;

            _deleteNode = e.Node;

            txtComandoNome.Text = itemList.Name;
            
            cboDLC.SelectedValue = itemList.DLC;
            cboTipoComandoCAN.SelectedValue = itemList.TipoComandoCAN;
            
            if(itemList.ModoLeitura == -1)
            {
                cboModo.SelectedIndex = -1;
            }
            else
            {
                cboModo.SelectedValue = itemList.ModoLeitura;
            }

            if(itemList.PosicaoLeitura == -1)
            {
                cboPosicao.SelectedIndex = -1;
            }
            else
            {
                cboPosicao.SelectedValue = itemList.PosicaoLeitura;
            }

            txtValor.Text = itemList.Valor ?? "";
            txtComando.Text = itemList.Command;

            cboCaracterFinal.SelectedIndex = -1;

        }

        private void cboTipoComandoCAN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTipoComandoCAN.SelectedIndex == -1 || Convert.ToInt32(cboTipoComandoCAN.SelectedValue) == Convert.ToInt32(TipoComandoCAN.Escrita))
            {
                cboModo.SelectedIndex = -1;
                cboPosicao.SelectedIndex = -1;
                cboModo.Enabled = true;
                cboPosicao.Enabled = true;
                txtComando.Text = "";
                txtComando.Enabled = true;
            }
            else
            {
                cboModo.Enabled = true;
                cboPosicao.Enabled = true;
                txtComando.Enabled = true;
            }

              
        }

        private void cboModo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboPosicao.SelectedIndex = -1;
            txtComando.Text = "";
            txtComando.Enabled = (cboModo.SelectedIndex == -1 || Convert.ToInt32(cboModo.SelectedValue) == Convert.ToInt32(ModoLeituraEnum.BIT) || Convert.ToInt32(cboTipoComandoCAN.SelectedValue) == Convert.ToInt32(TipoComandoCAN.Escrita)) ? true : false;
        }

        private string AtualizarHexadecimal(int posicao)
        {
            int valor = 1 << posicao; // Move o bit 1 para a posição desejada
            string binario = Convert.ToString(valor, 2).PadLeft(8, '0'); // Garante 8 bits
            return $"0b{binario}";
        }

        private void cboPosicao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPosicao.SelectedIndex == -1)
            {
                cboModo.SelectedIndex = -1;
                cboPosicao.SelectedIndex = -1;
                txtComando.Text = "";
                txtComando.Enabled = true;
            }
            else
            {
                txtComando.Text = AtualizarHexadecimal(Convert.ToInt32(cboPosicao.SelectedValue));
                //txtComando.Enabled = false;
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            if (txtValor.Text == "")
                return;

            if (txtValor.Text != "1" && txtValor.Text != "0")
                txtValor.Text = string.Empty;
        }
    }
}
