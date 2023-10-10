Imports System.Runtime.InteropServices
Imports System.Drawing

Public Class ValidacoesSistema
    ' Importar as funções da user32.dll necessárias

    <DllImport("user32.dll")>
    Private Shared Function GetSystemMenu(hWnd As IntPtr, bRevert As Boolean) As IntPtr

    End Function

    <DllImport("user32.dll")>
    Private Shared Function RemoveMenu(hMenu As IntPtr, uPosition As UInteger, uFlags As UInteger) As Boolean

    End Function

    Private Const SC_CLOSE As UInteger = &HF060
    Private Const MF_BYCOMMAND As UInteger = &H0

    ' Método para remover o botão "Fechar" do formulário
    Public Shared Sub RemoverBotaoFechar(form As Form)

        Dim hWnd As IntPtr = form.Handle
        Dim hMenu As IntPtr = GetSystemMenu(hWnd, False)
        If hMenu <> IntPtr.Zero Then

            ' Remove o botão "Fechar" do menu do sistema
            RemoveMenu(hMenu, SC_CLOSE, MF_BYCOMMAND)

        End If

    End Sub

End Class