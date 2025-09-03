using System.ComponentModel;

namespace ManagementTestSystem.Domain.Enums
{
    public enum ModoLeituraEnum
    {
        [Description("Bit")] 
        BIT = 1,
        [Description("AD")]
        AD = 2
    }

    public enum PosicaoLeituraEnum
    {
        Primeiro = 0,
        Segundo = 1,
        Terceiro = 2,
        Quarto = 3,
        Quinto = 4,
        Sexto = 5,
        Setimo = 6,
        Oitavo = 7
    }
}
