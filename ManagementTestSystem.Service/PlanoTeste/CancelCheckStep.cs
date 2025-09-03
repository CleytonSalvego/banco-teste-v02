using OpenTap;
using System;

namespace ManagementTestSystem.Service.PlanoTeste
{
    public class CancelCheckStep : TestStep
    {
        //public override void Run()
        //{
        //    // Proteção contra TapThread nulo
        //    if (TapThread.Current == null)
        //        return;

        //    // Verifica se houve pedido de abort (IsAborted é a property usada na 9.28)
        //    try
        //    {
        //        if (TapThread.Current)
        //        {
        //            Log.Info("Cancelamento detectado. Abortando execução...");
        //            TapThread.Current.Abort();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Loga qualquer problema ao verificar/abortar, mas não deixe explodir sem controle
        //        Log.Warning($"Erro durante CancelCheckStep: {ex.Message}");
        //        // ainda assim tenta abortar
        //        try { TapThread.Current.Abort(); } catch { }
        //    }
        //}
    }
}
