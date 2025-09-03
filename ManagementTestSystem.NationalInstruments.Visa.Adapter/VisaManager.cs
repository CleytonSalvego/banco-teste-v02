using Ivi.Visa;
using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Interfaces.Adapters;
using NationalInstruments.Visa;
using System;
using System.Collections;
using System.Collections.Generic;
using static System.Collections.Specialized.BitVector32;

namespace ManagementTestSystem.NationalInstruments.Visa.Adapter
{
    public class VisaManager : IVisaManager
    {
        private MessageBasedSession _messageBasedSession;
        private bool _isOpenSession = false;

        public VisaManager()
        {
            _isOpenSession = false;
        }

        public IEnumerable<string> GetInstrumentsList()
        {
            IEnumerable<string> instruments = new List<string>();
            try
            {
                using (var rmSession = new ResourceManager())
                {
                    //var instruments = rmSession.Find("(ASRL|GPIB|TCPIP|USB)?*");
                    instruments = rmSession.Find("?*");
                    //var instruments = rmSession.Find("?*INSTR");

                    return instruments;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return instruments;
            }

        }

        public IList<string> FindResources()
        {

            IList<string> instruments = new List<string>();
            // This example uses an instance of the NationalInstruments.Visa.ResourceManager class to find resources on the system.
            // Alternatively, static methods provided by the Ivi.Visa.ResourceManager class may be used when an application
            // requires additional VISA .NET implementations.
            using (var rm = new ResourceManager())
            {
                try
                {
                    IEnumerable<string> resources = rm.Find("TCPIP?*");
                    foreach (string source in resources)
                    {
                        ParseResult parseResult = rm.Parse(source);
                        var interfaceType = parseResult.InterfaceType;
                        instruments.Add(parseResult.AliasIfExists);
                    }

                    return instruments;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                return instruments;
            }

        }

        public string ObtemInformacoes(string instrumentName)
        {
            try
            {
                using (var rmSession = new ResourceManager())
                {
                    try
                    {
                        _messageBasedSession = (MessageBasedSession)rmSession.Open(instrumentName);
                        _messageBasedSession.TimeoutMilliseconds = 2000;
                        _messageBasedSession.FormattedIO.WriteLine("*IDN?");
                        var idn = _messageBasedSession.FormattedIO.ReadLine();
                        return idn;
                        
                    }
                    catch (InvalidCastException)
                    {
                        throw new InvalidCastException("Resource selected must be a message-based session");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   -> Erro ao identificar: {ex.Message}");
                return "";
            }
            finally
            {
                Dispose();
            }
        }

        public string ObtemDadosOld(string instrumentName, string comando)
        {
            try
            {
                using (var rmSession = new ResourceManager())
                {
                    try
                    {
                        //var input = ReplaceCommonEscapeSequences(comando);
                        _messageBasedSession = (MessageBasedSession)rmSession.Open(instrumentName);
                        _messageBasedSession.TimeoutMilliseconds = 250;
                        _messageBasedSession.FormattedIO.WriteLine(comando);
                        var result = _messageBasedSession.FormattedIO.ReadLine();
                        return result;

                    }
                    catch (InvalidCastException)
                    {
                        throw new InvalidCastException("Resource selected must be a message-based session");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   -> Erro ao identificar: {ex.Message}");
                return "";
            }
            finally
            {
                Dispose();
            }
        }

        public void OpenSessionOld(string instrumentName)
        {
            using (var rmSession = new ResourceManager())
            {
                try
                {
                    _messageBasedSession = (MessageBasedSession)rmSession.Open(instrumentName);
                    _isOpenSession = true;
                }
                catch (InvalidCastException)
                {
                    throw new InvalidCastException("Resource selected must be a message-based session");
                }
                catch (Exception ex) 
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public void OpenSession(string instrumentName)
        {
            try
            {
                var rmSession = new ResourceManager();
                _messageBasedSession = (MessageBasedSession)rmSession.Open(instrumentName);
                _messageBasedSession.TimeoutMilliseconds = 2000; // Timeout mais seguro
                _isOpenSession = true;
            }
            catch (InvalidCastException)
            {
                throw new InvalidCastException("Resource selected must be a message-based session");
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao abrir sessão: {ex.Message}");
            }
        }

        public string ObtemDados(string comando)
        {
            if (!_isOpenSession || _messageBasedSession == null)
                throw new InvalidOperationException("Sessão não está aberta.");

            try
            {
                _messageBasedSession.FormattedIO.WriteLine(comando);
                return _messageBasedSession.FormattedIO.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   -> Erro ao enviar comando: {ex.Message}");
                return "";
            }
        }

        public void CloseSession()
        {
            try
            {
                _messageBasedSession?.Dispose();
                _messageBasedSession = null;
                _isOpenSession = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao fechar sessão: {ex.Message}");
            }
        }


        public bool IsOpenSession()
        {
            return _isOpenSession;
        }

        public void Write(string command)
        {
            try
            {
                string commandFormated = ReplaceCommonEscapeSequences(command);
                _messageBasedSession.RawIO.Write(commandFormated);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string Read()
        {
            try
            {
                return InsertCommonEscapeSequences(_messageBasedSession.RawIO.ReadString());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string Query(string command)
        {
            try
            {
                string commandFormated = ReplaceCommonEscapeSequences(command);
                _messageBasedSession.RawIO.Write(commandFormated);
                return InsertCommonEscapeSequences(_messageBasedSession.RawIO.ReadString());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string QueryCommand(string instrumentName, string command)
        {

            using (var rmSession = new ResourceManager())
            {
                try
                {
                    _messageBasedSession = (MessageBasedSession)rmSession.Open(instrumentName);
                    _messageBasedSession.TimeoutMilliseconds = 200;
                    string commandFormated = ReplaceCommonEscapeSequences(command);
                    _messageBasedSession.RawIO.Write(commandFormated);
                    //return InsertCommonEscapeSequences(_messageBasedSession.RawIO.ReadString());
                    return _messageBasedSession.RawIO.ReadString();

                }
                catch (InvalidCastException)
                {
                    throw new InvalidCastException("QueryCommand selected must be a message-based session");
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }

        public string TestCommunication(string instrumentName, string command)
        {
            try
            {
                using (var rmSession = new ResourceManager())
                {
                    try
                    {
                        _messageBasedSession = (MessageBasedSession)rmSession.Open(instrumentName);
                        _messageBasedSession.TimeoutMilliseconds = 2000;
                        string commandFormated = ReplaceCommonEscapeSequences(command);
                        _messageBasedSession.RawIO.Write(commandFormated);
                        return InsertCommonEscapeSequences(_messageBasedSession.RawIO.ReadString());

                    }
                    catch (InvalidCastException)
                    {
                        throw new InvalidCastException("Resource selected must be a message-based session");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   -> Erro ao identificar: {ex.Message}");
                return "";
            }
            finally
            {
                Dispose();
            }
        }

        public void Dispose()
        {
            _isOpenSession = false;
            if(_messageBasedSession != null)
                _messageBasedSession.Dispose();
        }

        private string ReplaceCommonEscapeSequences(string s)
        {
            return s.Replace("\\n", "\n").Replace("\\r", "\r");
        }

        private string InsertCommonEscapeSequences(string s)
        {
            return s.Replace("\n", "\\n").Replace("\r", "\\r");
        }
    }
}
