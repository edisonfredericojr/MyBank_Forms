Imports Globais
Imports BLLCadContaBancaria
Public Class FrmDeposito
    Private ReadOnly _conta As EBLLContaBancaria
    Private ReadOnly _movimentacao As IBLLMovimentacao

    Public Sub New(conta As EBLLContaBancaria, movimentacao As IBLLMovimentacao)
        InitializeComponent()
        If conta Is Nothing OrElse conta.codigo_conta <= 0 Then Throw New ArgumentException("Selecione uma conta cadastrada.")
        If movimentacao Is Nothing Then Throw New ArgumentNullException(NameOf(movimentacao))
        _conta = conta
        _movimentacao = movimentacao
    End Sub

    Private Sub FrmDeposito_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BLLValidacoesForm.RemoverBotaoFechar(Me)
        LblVlrSaldo.Text = _conta.saldo.ToString("0.00")
    End Sub

    Private Sub CmdDepositar_Click(sender As Object, e As EventArgs) Handles CmdDepositar.Click
        Dim valor As Decimal
        If Not Decimal.TryParse(TxtVlrDeposito.Text, valor) OrElse valor <= 0D Then
            EMensagem.Msg("É necessário informar um valor válido!", EMensagem.tipo_mensagem.AVISO)
            TxtVlrDeposito.Focus()
            Return
        End If
        CmdDepositar.Enabled = False
        Try
            ' Só atualiza o objeto selecionado depois do retorno da BLL.
            _conta.saldo = _movimentacao.Creditar(_conta.codigo_conta, valor, "Depósito realizado")
            LblVlrSaldo.Text = _conta.saldo.ToString("0.00")
            EMensagem.Msg("Depósito realizado com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)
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
            CmdDepositar.Enabled = True
        End Try
    End Sub

    Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click
        Close()
    End Sub

    Private Sub TxtVlrDeposito_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtVlrDeposito.KeyPress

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
' 
' Public Class FrmDeposito
' 
'     'Passar/injetar objeto via propriedade
'     'Public DadosConta As ContaBancaria
'     Dim _dadosConta As BLLGeradorIDs
'     Dim _saldoConta As EBLLContaBancaria
' 
'     Public Sub New(conta As BLLGeradorIDs)
'         ' This call is required by the designer.
'         InitializeComponent()
' 
'         ' Add any initialization after the InitializeComponent() call.
'         _dadosConta = conta
' 
'     End Sub
' 
'     Public Function Consiste()
' 
'         If Not IsNumeric(TxtVlrDeposito.Text) OrElse TxtVlrDeposito.Text = 0 Then
' 
'             'Exibir mensagem para preencher o campo nome
'             'MsgBox("É necessário informar um valor!", MsgBoxStyle.Exclamation, "Campo valor de depósito")
'             EMensagem.Msg("É necessário informar um valor válido!", EMensagem.tipo_mensagem.AVISO)
'             TxtVlrDeposito.Focus()
'             Return False
' 
'         End If
' 
'         Return True
' 
'     End Function
' 
'     Private Sub FrmDeposito_Load(sender As Object, e As EventArgs) Handles MyBase.Load
' 
'         BLLValidacoesForm.RemoverBotaoFechar(Me)
' 
'         If _saldoConta Is Nothing Then
' 
'             _saldoConta = New EBLLContaBancaria()
'             LblVlrSaldo.Text = _saldoConta.saldo.ToString("0.00")
' 
'         End If
' 
'     End Sub
' 
'     Private Sub CmdDepositar_Click(sender As Object, e As EventArgs) Handles CmdDepositar.Click
' 
'         If Consiste() = False Then
'             Exit Sub
'         End If
' 
'         'Dim valorDeposito As Decimal = Decimal.Parse(TxtVlrDeposito.Text, System.Globalization.CultureInfo.InvariantCulture)
'         Dim valorDeposito As Decimal = CDec(TxtVlrDeposito.Text)
' 
'         ' Realizar o depósito
'         _dadosConta.RealizarDeposito(valorDeposito, "Depósito realizado")
' 
'         ' Atualizar o saldo
'         LblVlrSaldo.Text = _saldoConta.saldo.ToString("0.00")
' 
'         ' Limpar o campo
'         'TxtVlrDeposito.Clear()
'         TxtVlrDeposito.Text = String.Empty
' 
'         FrmCadastroConta.CarregarTransacoes()
' 
'         'MsgBox("Depósito realizado com sucesso!", MsgBoxStyle.Information)
'         EMensagem.Msg("Depósito realizado com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)
' 
'         Me.Close()
' 
'     End Sub
' 
'     Private Sub CmdSair_Click_1(sender As Object, e As EventArgs) Handles CmdSair.Click
' 
'         Me.Close()
' 
'     End Sub
' 
'     Private Sub TxtVlrDeposito_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtVlrDeposito.KeyPress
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
