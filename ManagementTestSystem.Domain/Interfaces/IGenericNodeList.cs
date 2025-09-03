using System;

namespace ManagementTestSystem.Domain.Interfaces
{
    public interface IGenericNodeList
    {
        public Guid Id { get; set; }
        public string Identifier { get; set; }
        public string Name { get; set; }
    }
}
