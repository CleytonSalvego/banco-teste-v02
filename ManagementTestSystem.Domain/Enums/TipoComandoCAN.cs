using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum TipoComandoCAN
    {
        [Description("Escrita")]
        Escrita = 0,
        [Description("Leitura")]
        Leitura = 1
    }
}
