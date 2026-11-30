using System;
using System.IO;
using System.Reflection;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BLLCadContaBancaria
{
    /// <summary>
    /// Ponto único de registro de erros: grava a exceção em erros.log (pasta do .exe) e depois na base de Erros
    /// via Globais.GravarErro. Também traz os equivalentes de Err.Number e My.Application.Info.AssemblyName.
    /// </summary>
    public static class BLLTratamentoErro
    {
        private const long TamanhoMaximoLog = 1024 * 1024;
        private static readonly object TravaLog = new object();

        /// <summary>
        /// Substitui GravarErro(ex, NumeroErro(ex), NomeAplicacao). O registro local vem antes para que a
        /// exceção original fique legível mesmo quando a base de Erros não está configurada.
        /// </summary>
        public static int Gravar(Exception ex)
        {
            RegistrarLocal("Exceção", ex);
            try
            {
                return Globais.TrataErros.GravarErro(ex, NumeroErro(ex), NomeAplicacao);
            }
            catch (Exception falha)
            {
                RegistrarLocal("Falha em GravarErro", falha);
                throw;
            }
        }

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

        public static string CaminhoLog
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erros.log"); }
        }

        private static void RegistrarLocal(string titulo, Exception ex)
        {
            try
            {
                lock (TravaLog)
                {
                    string caminho = CaminhoLog;
                    if (File.Exists(caminho) && new FileInfo(caminho).Length > TamanhoMaximoLog)
                    {
                        File.Copy(caminho, caminho + ".1", true);
                        File.Delete(caminho);
                    }
                    File.AppendAllText(caminho,
                        "=== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " | " + titulo + Environment.NewLine +
                        ex + Environment.NewLine + Environment.NewLine);
                }
            }
            catch
            {
                // O registro local nunca pode substituir o erro original.
            }
        }
    }
}
