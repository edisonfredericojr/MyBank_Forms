using System;
using System.Reflection;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BLLCadContaBancaria
{
    /// <summary>
    /// Equivalentes em C# de Err.Number e My.Application.Info.AssemblyName, usados em GravarErro.
    /// </summary>
    public static class BLLTratamentoErro
    {
        public static int NumeroErro(Exception ex)
        {
            // O VB preenche Err ao entrar no Catch; em C# isso precisa ser pedido.
            ProjectData.SetProjectError(ex);
            return Information.Err().Number;
        }

        public static string NomeAplicacao
        {
            get { return (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()).GetName().Name; }
        }
    }
}
