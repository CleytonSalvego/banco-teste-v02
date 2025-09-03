using ManagementTestSystem.Infra.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementTestSystem.Service
{
    public class TesteService : ITesteService
    {
        private readonly ITestRepository _repository;

        public TesteService(ITestRepository repository)
        {
            _repository = repository;
        }


        public void Teste()
        {
            _repository.Teste();
        }
    }
}
