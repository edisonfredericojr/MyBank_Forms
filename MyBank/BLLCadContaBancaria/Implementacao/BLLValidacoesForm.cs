using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BLLCadContaBancaria
{
    public static class BLLValidacoesForm
    {
        // Importar as funções da user32.dll necessárias

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport("user32.dll")]
        private static extern bool RemoveMenu(IntPtr hMenu, uint uPosition, uint uFlags);

        private const uint SC_CLOSE = 0xF060;
        private const uint MF_BYCOMMAND = 0x0;

        // Método para remover o botão "Fechar" do formulário
        public static void RemoverBotaoFechar(Form form)
        {
            IntPtr hWnd = form.Handle;
            IntPtr hMenu = GetSystemMenu(hWnd, false);

            if (hMenu != IntPtr.Zero)
            {
                // Remove o botão "Fechar" do menu do sistema
                RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND);
            }
        }
    }
}
