using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Interfaces.Adapters
{
    public interface IVisaManager
    {
        IEnumerable<string> GetInstrumentsList();
        string ObtemInformacoes(string instrumentName);
        //string ObtemDados(string instrumentName, string comando);

        string ObtemDados(string instrumentName);
        void OpenSession(string instrumentName);
        bool IsOpenSession();
        void Write(string command);
        string Read();
        string Query(string command);
        string QueryCommand(string instrumentName, string command);
        void Dispose();

        string TestCommunication(string instrumentName, string command);

        IList<string> FindResources();
    }
}
