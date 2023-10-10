Imports System.Runtime.Intrinsics

Public Class FrmSaque

    'Passar/injetar objeto via propriedade
    'Public DadosConta As ContaBancaria
    Dim _dadosConta As ContaBancaria

    Public Sub New(conta As ContaBancaria)
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        _dadosConta = conta
    End Sub

    Private Sub FrmSaque_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ValidacoesSistema.RemoverBotaoFechar(Me)

        LblVlrSaldo.Text = (_dadosConta.Saldo.ToString("0.00"))

    End Sub

    Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click

        Me.Close()

    End Sub

    Private Sub CmdSacar_Click(sender As Object, e As EventArgs) Handles CmdSacar.Click

        If String.IsNullOrWhiteSpace(TxtVlrSaque.Text) Then

            MsgBox("É necessário informar um valor!", MsgBoxStyle.Exclamation, "Campo nome")
            TxtVlrSaque.Focus()

        Else

            Dim valorSaque As Decimal = Decimal.Parse(TxtVlrSaque.Text, System.Globalization.CultureInfo.InvariantCulture)

            If valorSaque > _dadosConta.Saldo Then

                MsgBox("Saldo insuficiente!", MsgBoxStyle.Exclamation, "Saldo Insuficiente")

            Else

                ' Realizar o saque
                _dadosConta.RealizarSaque(valorSaque, "Saque realizado")

                ' Atualizar o saldo
                LblVlrSaldo.Text = _dadosConta.Saldo.ToString("0.00")

                ' Limpar o campo
                TxtVlrSaque.Clear()

                FrmContaBancaria.CarregarTransacoes()

                MsgBox("Saque realizado com sucesso!", MsgBoxStyle.Information)

                Me.Close()

            End If

        End If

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
        If e.KeyChar = ","c Then
            e.KeyChar = "."c
        End If

        ' Verifique se já existe um ponto decimal no campo.
        If e.KeyChar = "."c AndAlso (sender.Text.Contains(".") OrElse sender.Text.Contains(",")) Then
            e.Handled = True
        End If

        ' Limitar o número de casas decimais após a vírgula a duas.
        If sender.Text.Contains(".") OrElse sender.Text.Contains(",") Then
            Dim decimalSeparatorIndex As Integer = Math.Max(sender.Text.LastIndexOf("."), sender.Text.LastIndexOf(","))
            If sender.Text.Length - decimalSeparatorIndex > 2 Then
                e.Handled = True
            End If
        End If

    End Sub
End Class