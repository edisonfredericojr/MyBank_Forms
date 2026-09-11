Imports Globais
Imports BLLCadContaBancaria
Public Class FrmSaque
    Private ReadOnly _conta As EBLLContaBancaria
    Private ReadOnly _movimentacao As IBLLMovimentacao

    Public Sub New(conta As EBLLContaBancaria, movimentacao As IBLLMovimentacao)
        InitializeComponent()
        If conta Is Nothing OrElse conta.codigo_conta <= 0 Then Throw New ArgumentException("Selecione uma conta cadastrada.")
        If movimentacao Is Nothing Then Throw New ArgumentNullException(NameOf(movimentacao))
        _conta = conta
        _movimentacao = movimentacao
    End Sub

    Private Sub FrmSaque_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BLLValidacoesForm.RemoverBotaoFechar(Me)
        LblVlrSaldo.Text = _conta.saldo.ToString("0.00")
    End Sub

    Private Sub CmdSacar_Click(sender As Object, e As EventArgs) Handles CmdSacar.Click
        Dim valor As Decimal
        If Not Decimal.TryParse(TxtVlrSaque.Text, valor) OrElse valor <= 0D Then
            EMensagem.Msg("É necessário informar um valor válido!", EMensagem.tipo_mensagem.AVISO)
            TxtVlrSaque.Focus()
            Return
        End If
        CmdSacar.Enabled = False
        Try
            ' Só atualiza o objeto selecionado depois do retorno da BLL.
            _conta.saldo = _movimentacao.Debitar(_conta.codigo_conta, valor, "Saque realizado")
            LblVlrSaldo.Text = _conta.saldo.ToString("0.00")
            EMensagem.Msg("Saque realizado com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)
            DialogResult = DialogResult.OK
            Close()
        Catch ex As ArgumentException When ex.Data.Contains("Movimentacao.FalhaEsperada") AndAlso ex.InnerException Is Nothing
            EMensagem.Msg(ex.Message, EMensagem.tipo_mensagem.AVISO)
        Catch ex As InvalidOperationException When ex.Data.Contains("Movimentacao.FalhaEsperada") AndAlso ex.InnerException Is Nothing
            EMensagem.Msg(ex.Message, EMensagem.tipo_mensagem.AVISO)
        Catch ex As Exception
            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
        Finally
            CmdSacar.Enabled = True
        End Try
    End Sub

    Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click
        Close()
    End Sub

    Private Sub TxtVlrSaque_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtVlrSaque.KeyPress

        '' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        'If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
        '    ' Caractere inválido, não permita que ele seja inserido.
        '    e.Handled = True

        'End If

        ' Verifique se o caractere digitado não é um número (0-9), ponto (.) ou vírgula (,) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> ","c AndAlso e.KeyChar <> ControlChars.Back Then
            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True
        End If

        ' Se o caractere digitado for uma vírgula (,) substitua por um ponto (.) para garantir compatibilidade com números decimais.
        If e.KeyChar = "."c Then
            e.KeyChar = ","c
        End If

        ' Verifique se já existe um ponto decimal no campo.
        If e.KeyChar = ","c AndAlso sender.Text.Contains(",") Then
            e.Handled = True
        End If

        ' Limitar o número de casas decimais após a vírgula a duas.
        If sender.Text.Contains(",") Then
            Dim decimalSeparatorIndex As Integer = sender.Text.LastIndexOf(",")
            If sender.Text.Length - decimalSeparatorIndex > 2 Then
                e.Handled = True
            End If
        End If

    End Sub
End Class

' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
' Imports BLLCadContaBancaria
' Public Class FrmSaque
' 
'     'Passar/injetar objeto via propriedade
'     'Public DadosConta As ContaBancaria
'     Dim _conta As BLLGeradorIDs
'     Dim _dadosConta As EBLLContaBancaria
' 
'     Public Sub New(conta As BLLGeradorIDs)
'         ' This call is required by the designer.
'         InitializeComponent()
' 
'         ' Add any initialization after the InitializeComponent() call.
'         _conta = conta
'     End Sub
' 
'     Public Function Consiste()
' 
'         If Not IsNumeric(TxtVlrSaque.Text) OrElse TxtVlrSaque.Text = 0 Then
' 
'             'MsgBox("É necessário informar um valor!", MsgBoxStyle.Exclamation, "Campo valor de saque")
'             EMensagem.Msg("É necessário informar um valor válido!", EMensagem.tipo_mensagem.AVISO)
'             TxtVlrSaque.Focus()
'             Return False
' 
'         End If
' 
'         Return True
' 
'     End Function
' 
'     Private Sub FrmSaque_Load(sender As Object, e As EventArgs) Handles MyBase.Load
' 
'         BLLValidacoesForm.RemoverBotaoFechar(Me)
' 
'         If _dadosConta Is Nothing Then
'             _dadosConta = New EBLLContaBancaria
' 
'             LblVlrSaldo.Text = _dadosConta.saldo.ToString("0.00")
'         End If
' 
'     End Sub
' 
'     Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click
' 
'         Me.Close()
' 
'     End Sub
' 
'     Private Sub CmdSacar_Click(sender As Object, e As EventArgs) Handles CmdSacar.Click
' 
'         If Consiste() = False Then
'             Exit Sub
'         End If
' 
'         Dim valorSaque As Decimal = CDec(TxtVlrSaque.Text)
' 
'         If valorSaque > _dadosConta.saldo Then
' 
'             'MsgBox("Saldo em conta insuficiente!", MsgBoxStyle.Exclamation, "Saldo Insuficiente")
'             EMensagem.Msg("Saldo em conta insuficiente!", EMensagem.tipo_mensagem.AVISO)
' 
'         Else
' 
'             ' Realizar o saque
'             _conta.RealizarSaque(valorSaque, "Saque realizado", "")
' 
'             ' Atualizar o saldo
'             LblVlrSaldo.Text = _dadosConta.saldo.ToString("0.00")
' 
'             ' Limpar o campo
'             'TxtVlrSaque.Clear()
'             TxtVlrSaque.Text = String.Empty
' 
'             FrmCadastroConta.CarregarTransacoes()
' 
'             'MsgBox("Saque realizado com sucesso!", MsgBoxStyle.Information)
'             EMensagem.Msg("Saque realizado com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)
' 
'             Me.Close()
' 
'         End If
' 
'     End Sub
' 
'     Private Sub TxtVlrSaque_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtVlrSaque.KeyPress
' 
'         '' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
'         'If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
'         '    ' Caractere inválido, não permita que ele seja inserido.
'         '    e.Handled = True
' 
'         'End If
' 
'         ' Verifique se o caractere digitado não é um número (0-9), ponto (.) ou vírgula (,) ou o backspace.
'         If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> ","c AndAlso e.KeyChar <> ControlChars.Back Then
'             ' Caractere inválido, não permita que ele seja inserido.
'             e.Handled = True
'         End If
' 
'         ' Se o caractere digitado for uma vírgula (,) substitua por um ponto (.) para garantir compatibilidade com números decimais.
'         If e.KeyChar = "."c Then
'             e.KeyChar = ","c
'         End If
' 
'         ' Verifique se já existe um ponto decimal no campo.
'         If e.KeyChar = ","c AndAlso sender.Text.Contains(",") Then
'             e.Handled = True
'         End If
' 
'         ' Limitar o número de casas decimais após a vírgula a duas.
'         If sender.Text.Contains(",") Then
'             Dim decimalSeparatorIndex As Integer = sender.Text.LastIndexOf(",")
'             If sender.Text.Length - decimalSeparatorIndex > 2 Then
'                 e.Handled = True
'             End If
'         End If
' 
'     End Sub
' 
' End Class
