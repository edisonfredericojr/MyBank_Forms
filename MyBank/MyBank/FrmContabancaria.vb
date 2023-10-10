Imports System.Reflection.Emit
Imports System.Runtime.CompilerServices
Imports System.Windows
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window

Public Class FrmContaBancaria

    Dim _dadosConta As ContaBancaria

    Private Sub CmdCadastrarConta_Click(sender As Object, e As EventArgs) Handles CmdCadastrarConta.Click

        If String.IsNullOrWhiteSpace(TxtNome.Text) Then

            MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            TxtNome.Focus()

        ElseIf TxtNome.Text.Length < 3 OrElse TxtNome.Text.All(Function(c) c = " "c) Then

            MsgBox("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", MsgBoxStyle.Exclamation)
            TxtNome.Focus()

        ElseIf String.IsNullOrWhiteSpace(TxtCpf.Text) Then

            MsgBox("É necessário preencher o campo cpf.", MsgBoxStyle.Exclamation, "Campo cpf")
            TxtCpf.Focus()

        Else

            _dadosConta = New ContaBancaria(TxtNome.Text, TxtCpf.Text, 0.00)

            LblNumeroContaGerada.Text = (_dadosConta.Numero.ToString())
            MsgBox("Numero da conta é: " & _dadosConta.Numero, MsgBoxStyle.Information)
            CmdSacar.Enabled = True
            CmdDepositar.Enabled = True

        End If

    End Sub

    Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click

        Me.Close()

    End Sub

    Private Sub CmdSacar_Click(sender As Object, e As EventArgs) Handles CmdSacar.Click

        Dim frmSaque As New FrmSaque(_dadosConta)

        frmSaque.ShowDialog()

        CarregarTransacoes()

    End Sub

    Private Sub CmdDepositar_Click(sender As Object, e As EventArgs) Handles CmdDepositar.Click

        'If _dadosConta Is Nothing Then
        '    MsgBox("Cadstre primeiro seu tchongo")
        '    TxtNome.Focus()
        '    Exit Sub
        'End If

        Dim frmDeposito As New FrmDeposito(_dadosConta)
        '_frm.Show()     'form normal - permite multi telas
        '_frm.ShowDialog()   'form modal
        'Dim objModal As New EModal(_frm)
        'objModal.ShowModal()

        frmDeposito.ShowDialog()

        CarregarTransacoes()

    End Sub

    Private Sub TxtNome_Enter(sender As Object, e As EventArgs) Handles TxtNome.Enter

        TxtNome.SelectionStart = TxtNome.Text.Length ' Coloca o cursor no final do texto

    End Sub

    Private Sub TxtNome_TextChanged(sender As Object, e As EventArgs) Handles TxtNome.TextChanged

        ' Remove espaços em branco extras no início e no final da entrada
        Dim textoSemEspacos = TxtNome.Text.Trim()

    End Sub

    Private Sub TxtNome_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNome.KeyPress

        ' Verifica se o caractere digitado não é uma letra ou espaço.

        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsWhiteSpace(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Se não for uma letra, espaço ou tecla de backspace, cancela a entrada.
            e.Handled = True

        End If

    End Sub



    Private Sub TxtCpf_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCpf.KeyPress

        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If

    End Sub

    Public Sub FrmContaBancaria_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ValidacoesSistema.RemoverBotaoFechar(Me)

    End Sub

    Public Sub CarregarTransacoes()

        LstExtrato.Items.Clear()

        LstExtrato.Items.Add("")

        Dim saldoAtual As Decimal = 0

        For Each transacao In _dadosConta.ListaTransacoes

            Dim item As New ListViewItem()

            item.Text = transacao.Data.ToString("dd/MM/yyyy HH:mm:ss")

            If transacao.Tipo = "Debito" Then

                item.SubItems.Add(transacao.Valor.ToString("- 0.00"))
                item.SubItems.Add(transacao.Tipo)

                saldoAtual -= transacao.Valor
                item.SubItems.Add(saldoAtual.ToString("0.00"))

                item.BackColor = Color.LightPink
                item.ForeColor = Color.Red

            ElseIf transacao.Tipo = "Credito" Then

                item.SubItems.Add(transacao.Valor.ToString("+ 0.00"))
                item.SubItems.Add(transacao.Tipo)

                saldoAtual += transacao.Valor
                item.SubItems.Add(saldoAtual.ToString("0.00"))

                item.BackColor = SystemColors.GradientActiveCaption
                item.ForeColor = Color.Blue

            Else

                ' Restaure as cores padrão para outros tipos de transações
                item.BackColor = SystemColors.Window
                item.ForeColor = SystemColors.ControlText

            End If



            LstExtrato.Items.Add(item)
            LstExtrato.Items.Add("")

        Next

        Dim posicaoLabelSaldo As String = ("Lançamentos: " & _dadosConta.ListaTransacoes.Count())

        LstExtrato.Items.Add(posicaoLabelSaldo)
        LstExtrato.Items.Add("")
        LstExtrato.Items.Add("Saldo do dia: " & _dadosConta.Saldo.ToString("0.00"))

    End Sub

    Private Sub ChkCpfCnpj_CheckedChanged(sender As Object, e As EventArgs) Handles ChkCpfCnpj.CheckedChanged

        TxtCpf.Clear()

        If LblCpf.Text = "Digite o CPF:" Then

            LblCpf.Text = "Digite o CNPJ:"
            TxtCpf.MaxLength = 14
            ChkCpfCnpj.Text = "Pessoa física"

        Else

            LblCpf.Text = "Digite o CPF:"
            TxtCpf.MaxLength = 11
            ChkCpfCnpj.Text = "Pessoa jurídica"

        End If

    End Sub


End Class
