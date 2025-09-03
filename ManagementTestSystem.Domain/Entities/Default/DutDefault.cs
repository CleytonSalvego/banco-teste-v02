using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Entities.Default
{
    public class DutDefault : DutBase
    {
        List<DutBase> DutList = new List<DutBase>();
        public DutDefault()
        {
            CreateDeafult();
        }

        public List<DutBase> GetDefault()
        {
            return DutList;
        }

        private void CreateDeafult()
        {
            DutList.Add(CreateMCE());
        }

        private DutBase CreateMCE()
        {
            return new DutBase
            {
                Name = "MCE",
                Identifier = "MCE-01",
                //Protocol = ProtocolEnum.Private,
                Interface = "Eletrical"

            };
        }
    }
}
