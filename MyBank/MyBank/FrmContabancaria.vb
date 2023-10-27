Public Class FrmContaBancaria
    Dim _dadosConta As ContaBancaria
    Private Function Consiste() As Boolean

        If String.IsNullOrWhiteSpace(TxtNome.Text) Then

            EMensagem.Msg("É necessário preencher o campo nome", EMensagemBase.tipo_mensagem.AVISO, "Campo nome")
            'MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            TxtNome.Focus()
            Return False

        End If

        If TxtNome.Text.Length < 3 OrElse TxtNome.Text.All(Function(c) c = " "c) Then

            EMensagem.Msg("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", EMensagemBase.tipo_mensagem.AVISO)
            'MsgBox("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", MsgBoxStyle.Exclamation)
            TxtNome.Focus()
            Return False

        End If

        If Not IsNumeric(TxtCpf.Text) Then

            EMensagem.Msg("É necessário preencher o campo cpf.", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            'MsgBox("É necessário preencher o campo cpf.", MsgBoxStyle.Exclamation, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        If OptCpf.Checked AndAlso TxtCpf.Text.Length < 11 Then

            EMensagem.Msg("Informe um número de CPF válido com 11 digítos!.", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        If OptCnpj.Checked AndAlso TxtCpf.Text.Length < 14 Then

            EMensagem.Msg("Informe um número de CNPJ válido com 14 digítos!.", EMensagemBase.tipo_mensagem.AVISO)
            TxtCpf.Focus()
            Return False

        End If

        If _dadosConta IsNot Nothing Then

            EMensagem.Msg("Conta já cadastrada. Número da conta: " & _dadosConta.Numero, EMensagemBase.tipo_mensagem.AVISO)
            'MsgBox("Conta já cadastrada. Número da conta: " & _dadosConta.Numero, MsgBoxStyle.Information, "Cadastro de conta")
            Return False

        End If

        Return True

    End Function

    Private Sub CmdCadastrarConta_Click(sender As Object, e As EventArgs) Handles CmdCadastrarConta.Click

        If Consiste() = False Then
            Exit Sub
        End If

        'If _dadosConta Is Nothing Then (coloquei dentro do CONSISTE - apenas para estudo mantive o comentario

        _dadosConta = New ContaBancaria(TxtNome.Text, TxtCpf.Text, 0.00)

            LblNumeroConta.Text = (_dadosConta.Numero.ToString())
        'MsgBox("Numero da conta é: " & _dadosConta.Numero, MsgBoxStyle.Information)
        EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " & _dadosConta.Numero, EMensagemBase.tipo_mensagem.INFORMACAO)

        LblNumeroConta.Enabled = True
        CmdSacar.Enabled = True
        CmdDepositar.Enabled = True

        'Else

        '    MsgBox("Conta já cadastrada. O número da conta é: " & _dadosConta.Numero, MsgBoxStyle.Information)

        'End If

    End Sub

    Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click

        Me.Close()

    End Sub

    Private Sub CmdSacar_Click(sender As Object, e As EventArgs) Handles CmdSacar.Click

        Dim frmSaque As New FrmSaque(_dadosConta)
        Dim modal As New EModal(frmSaque)

        modal.ShowModal()

        CarregarTransacoes()

    End Sub

    Private Sub CmdDepositar_Click(sender As Object, e As EventArgs) Handles CmdDepositar.Click

        'If _dadosConta Is Nothing Then
        '    MsgBox("Cadstre primeiro seu tchongo")
        '    TxtNome.Focus()
        '    Exit Sub
        'End If

        Dim frmDeposito As New FrmDeposito(_dadosConta)
        Dim modal As New EModal(frmDeposito)
        '_frm.Show()     'form normal - permite multi telas
        '_frm.ShowDialog()   'form modal
        'Dim objModal As New EModal(_frm)
        'objModal.ShowModal()

        'frmDeposito.ShowDialog()
        modal.ShowModal()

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
        'ValidacoesSistema.RemoverBotaoFechar(Me)
    End Sub

    Public Sub CarregarTransacoes()

        LstExtrato.Items.Clear()

        LstExtrato.Items.Add("")

        Dim saldoAtual As Decimal = 0

        For Each transacao In _dadosConta.ListaTransacoes

            Dim item As New ListViewItem()

            item.Text = transacao.Data.ToString("dd/MM/yyyy HH:mm:ss")

            If transacao.Tipo = "Debito" Then

                saldoAtual -= transacao.Valor

                item.SubItems.Add(transacao.Valor.ToString("- 0.00"))
                item.SubItems.Add(transacao.Tipo)
                item.SubItems.Add(saldoAtual.ToString("0.00"))
                '1,55354
                '0.0
                '1,6

                '1 - um
                '250 - duzneots e cinquenta
                '1000000 - um milhão
                '#,##0.000 - format
                '1.000.000,00
                '0.50 - cinquenta centavos
                '1,6
                '0.00000
                '1,60000

                item.BackColor = Color.LightPink
                item.ForeColor = Color.Red

            ElseIf transacao.Tipo = "Credito" Then

                saldoAtual += transacao.Valor

                item.SubItems.Add(transacao.Valor.ToString("+ 0.00"))
                item.SubItems.Add(transacao.Tipo)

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

    Private Sub OptCpf_CheckedChanged(sender As Object, e As EventArgs) Handles OptCpf.CheckedChanged

        If OptCpf.Checked = True Then

            LblCpf.Visible = True
            LblNome.Visible = True

            LblCNPJ.Visible = False
            LblRazaoSocial.Visible = False

            TxtCpf.MaxLength = 11
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()
            'ChkCpfCnpj.Text = "Pessoa jurídica"

        End If

    End Sub

    Private Sub OptCnpj_CheckedChanged(sender As Object, e As EventArgs) Handles OptCnpj.CheckedChanged

        If OptCnpj.Checked = True Then

            LblCNPJ.Visible = True
            LblRazaoSocial.Visible = True

            LblCpf.Visible = False
            LblNome.Visible = False

            TxtCpf.MaxLength = 14
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()
            'ChkCpfCnpj.Text = "Pessoa física"

        End If

    End Sub

    Private Sub FrmContaBancaria_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            e.Handled = True
            System.Windows.Forms.SendKeys.Send("{TAB}")
        End If
    End Sub

End Class
