Public Class FrmContaBancaria
    Dim _dadosConta As ContaBancaria

    'Private Function ConsisteCpf() As Boolean

    '    If ValidarCpfCnpj() = False Then
    '        Return False
    '    End If

    '    Return True

    'End Function
    Private Function Consiste() As Boolean

        'Dados Pessoais

        If String.IsNullOrWhiteSpace(TxtCpf.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""CPF / CNPJ""!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            'MsgBox("É necessário preencher o campo cpf.", MsgBoxStyle.Exclamation, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        If OptCpf.Checked AndAlso TxtCpf.Text.Length < 11 Then

            EMensagem.Msg("Informe um número de CPF válido com 11 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        If OptCnpj.Checked AndAlso TxtCpf.Text.Length < 14 Then

            EMensagem.Msg("Informe um número de CNPJ válido com 14 digítos!", EMensagemBase.tipo_mensagem.AVISO)
            TxtCpf.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(TxtNome.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""NOME""!", EMensagemBase.tipo_mensagem.AVISO, "Campo nome")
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

        If String.IsNullOrWhiteSpace(TxtEmail.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""E-MAIL""!", EMensagemBase.tipo_mensagem.AVISO, "Campo e-mail")
            'MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            TxtEmail.Focus()
            Return False

        End If

        If Not IsNumeric(TxtCelular.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""CELULAR""!", EMensagemBase.tipo_mensagem.AVISO, "Campo celular")
            'MsgBox("É necessário preencher o campo cpf.", MsgBoxStyle.Exclamation, "Campo cpf")
            TxtCelular.Focus()
            Return False

        End If

        If TxtCelular.Text.Length < 11 Then

            EMensagem.Msg("Informe um número de celular válido com (DDD) + 09 números!", EMensagemBase.tipo_mensagem.AVISO, "Campo celular")
            TxtCelular.Focus()
            Return False

        End If

        If _dadosConta IsNot Nothing Then

            EMensagem.Msg("Conta já cadastrada! Número da conta: " & _dadosConta.Numero, EMensagemBase.tipo_mensagem.AVISO)
            'MsgBox("Conta já cadastrada. Número da conta: " & _dadosConta.Numero, MsgBoxStyle.Information, "Cadastro de conta")
            Return False

        End If

        'Endereço

        If Not IsNumeric(TxtCep.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""CEP""!", EMensagemBase.tipo_mensagem.AVISO, "Campo cep")
            'MsgBox("É necessário preencher o campo cpf.", MsgBoxStyle.Exclamation, "Campo cpf")
            TxtCep.Focus()
            Return False

        End If

        If TxtCep.Text.Length < 8 Then

            EMensagem.Msg("Informe um número de CEP válido com 08 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo cep")
            TxtCep.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(TxtEndereco.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""ENDEREÇO""!", EMensagemBase.tipo_mensagem.AVISO, "Campo endereço")
            'MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            TxtEndereco.Focus()
            Return False

        End If

        If Not IsNumeric(TxtNumero.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""NUMERO""!", EMensagemBase.tipo_mensagem.AVISO, "Campo número")
            'MsgBox("É necessário preencher o campo cpf.", MsgBoxStyle.Exclamation, "Campo cpf")
            TxtNumero.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(TxtBairro.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""BAIRRO""!", EMensagemBase.tipo_mensagem.AVISO, "Campo bairro")
            'MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            TxtBairro.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(TxtCidade.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""CIDADE""!", EMensagemBase.tipo_mensagem.AVISO, "Campo cidade")
            'MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            TxtCidade.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(CmbEstado.Text) Then

            EMensagem.Msg("É necessário preencher o campo ""ESTADO""!", EMensagemBase.tipo_mensagem.AVISO, "Campo estado")
            'MsgBox("É necessário preencher o campo nome.", MsgBoxStyle.Exclamation, "Campo nome")
            CmbEstado.Focus()
            Return False

        End If

        If CmbEstado.Text.Length < 2 Then

            EMensagem.Msg("Informe um Estado com 02 caracteres válidos!", EMensagemBase.tipo_mensagem.AVISO, "Campo estado")
            CmbEstado.Focus()
            Return False

        End If

        'Dados bancários

        'If TxtAgencia.Text.Length < 4 Then

        '    EMensagem.Msg("Informe um número de agência válida com 04 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo agência")
        '    TxtAgencia.Focus()
        '    Return False

        'End If

        Return True

    End Function

    Private Sub CmdCadastrarConta_Click(sender As Object, e As EventArgs) Handles CmdCadastrarConta.Click

        If OptCpf.Checked = True Then

            If ValidarCpf() = False Then
                Exit Sub
            End If

        End If

        If OptCnpj.Checked = True Then

            If ValidarCnpj() = False Then
                Exit Sub
            End If

        End If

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
        CmbConta.Focus()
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

            'LblCpf.Visible = True
            LblNome.Visible = True

            'LblCNPJ.Visible = False
            LblRazaoSocial.Visible = False

            TxtCpf.MaxLength = 11
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()
            ''ChkCpfCnpj.Text = "Pessoa jurídica"

        End If

    End Sub

    Private Sub OptCnpj_CheckedChanged(sender As Object, e As EventArgs) Handles OptCnpj.CheckedChanged

        If OptCnpj.Checked = True Then

            'LblCNPJ.Visible = True
            LblRazaoSocial.Visible = True

            'LblCpf.Visible = False
            LblNome.Visible = False

            TxtCpf.MaxLength = 14
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()
            ''ChkCpfCnpj.Text = "Pessoa física"

        End If

    End Sub

    Private Sub FrmContaBancaria_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            e.Handled = True
            System.Windows.Forms.SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub TxtCelular_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCelular.KeyPress
        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If
    End Sub

    Private Sub TxtTelefone_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtTelefone.KeyPress

        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If

    End Sub

    Private Sub TxtCep_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCep.KeyPress

        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If

    End Sub

    Private Sub TxtNumero_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNumero.KeyPress

        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If

    End Sub

    Private Sub CmbEstado_KeyPress(sender As Object, e As KeyPressEventArgs) Handles CmbEstado.KeyPress

        ' Verifica se o caractere digitado não é uma letra ou espaço.

        If Not Char.IsLetter(e.KeyChar) AndAlso Not Char.IsWhiteSpace(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Se não for uma letra, espaço ou tecla de backspace, cancela a entrada.
            e.Handled = True

        End If

    End Sub

    Private Sub CmbConta_KeyPress(sender As Object, e As KeyPressEventArgs) Handles CmbConta.KeyPress

        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If

    End Sub

    Private Sub TxtAgencia_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtAgencia.KeyPress

        ' Verifique se o caractere digitado não é um número (0-9) ou o backspace.
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then

            ' Caractere inválido, não permita que ele seja inserido.
            e.Handled = True

        End If

    End Sub

    Private Sub PicFoto_Click(sender As Object, e As EventArgs) Handles PicFoto.Click

        ' Cria uma instância do OpenFileDialog
        Dim foto_perfil As New OpenFileDialog()

        ' Configurações do OpenFileDialog
        foto_perfil.Title = "Selecione uma imagem"
        foto_perfil.Filter = "Arquivos de imagem|*.jpg;*.jpeg;*.png;*.bmp"
        'arquivo_imagem.Filter = "Arquivos de imagem|*.jpg;*.jpeg;*.png;*.bmp|Todos os Arquivos|*.*"
        foto_perfil.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
        foto_perfil.Multiselect = False

        ' Exibe o diálogo de seleção de arquivo
        If foto_perfil.ShowDialog() = DialogResult.OK Then

            ' Obtém o caminho do arquivo selecionado
            Dim caminhoDaImagem As String = foto_perfil.FileName

            ' Carrega a imagem selecionada no PictureBox
            PicFoto.Image = Image.FromFile(caminhoDaImagem)

        End If

    End Sub

    Private Sub PicFoto_MouseEnter(sender As Object, e As EventArgs) Handles PicFoto.MouseEnter

        ' Altera o cursor do mouse para uma mão ao passar por cima da PictureBox
        Me.Cursor = Cursors.Hand

    End Sub

    Private Sub PicFoto_MouseLeave(sender As Object, e As EventArgs) Handles PicFoto.MouseLeave

        ' Restaura o cursor do mouse ao sair da PictureBox
        Me.Cursor = Cursors.Default

    End Sub

    Private Function ValidarCpf()

        Dim cpf As String = TxtCpf.Text
        Dim cpf_digito_01 As String = cpf.Substring(0, 1)
        Dim cpf_digito_02 As String = cpf.Substring(1, 1)
        Dim cpf_digito_03 As String = cpf.Substring(2, 1)
        Dim cpf_digito_04 As String = cpf.Substring(3, 1)
        Dim cpf_digito_05 As String = cpf.Substring(4, 1)
        Dim cpf_digito_06 As String = cpf.Substring(5, 1)
        Dim cpf_digito_07 As String = cpf.Substring(6, 1)
        Dim cpf_digito_08 As String = cpf.Substring(7, 1)
        Dim cpf_digito_09 As String = cpf.Substring(8, 1)
        Dim cpf_digito_verificador_01 As String = cpf.Substring(9, 1)
        Dim cpf_digito_verificador_02 As String = cpf.Substring(10, 1)
        Dim soma_cpf_dig_verificador_01, soma_cpf_dig_verificador_02 As String

        'Algoritimo para validar o primeiro digito verificador do CPF :
        'Multiplica-se os 09 primeiros dígitos do CPF pela sequência decrescente de números de 10 à 02:
        '10,9,8,7,6,7,4,3,2

        soma_cpf_dig_verificador_01 = (cpf_digito_01 * 10) + (cpf_digito_02 * 9) + (cpf_digito_03 * 8) + (cpf_digito_04 * 7) +
                                      (cpf_digito_05 * 6) + (cpf_digito_06 * 5) + (cpf_digito_07 * 4) + (cpf_digito_08 * 3) + (cpf_digito_09 * 2)

        Dim sobra_cpf_dig_verificador_01 As String = (soma_cpf_dig_verificador_01 * 10) Mod 11

        If sobra_cpf_dig_verificador_01 = 10 Then

            sobra_cpf_dig_verificador_01 = 0

        End If

        If sobra_cpf_dig_verificador_01 <> cpf_digito_verificador_01 Then

            EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        'Algoritimo para validar o segundo digito verificador do CPF :
        'Multiplica-se os 09 primeiros dígitos E o primeiro digito verificador do CPF,
        'pela sequência decrescente de números de 11 à 02:
        '11,10,9,8,7,6,7,4,3,2

        soma_cpf_dig_verificador_02 = (cpf_digito_01 * 11) + (cpf_digito_02 * 10) + (cpf_digito_03 * 9) +
                                      (cpf_digito_04 * 8) + (cpf_digito_05 * 7) + (cpf_digito_06 * 6) +
                                      (cpf_digito_07 * 5) + (cpf_digito_08 * 4) + (cpf_digito_09 * 3) + (cpf_digito_verificador_01 * 2)

        Dim sobra_cpf_dig_verificador_02 As String = (soma_cpf_dig_verificador_02 * 10) Mod 11

        If sobra_cpf_dig_verificador_02 = 10 Then

            sobra_cpf_dig_verificador_02 = 0

        End If

        If sobra_cpf_dig_verificador_02 <> cpf_digito_verificador_02 Then

            EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        Return True

    End Function

    Private Function ValidarCnpj()

        Dim cnpj As String = TxtCpf.Text
        Dim cnpj_digito_01 As String = cnpj.Substring(0, 1)
        Dim cnpj_digito_02 As String = cnpj.Substring(1, 1)
        Dim cnpj_digito_03 As String = cnpj.Substring(2, 1)
        Dim cnpj_digito_04 As String = cnpj.Substring(3, 1)
        Dim cnpj_digito_05 As String = cnpj.Substring(4, 1)
        Dim cnpj_digito_06 As String = cnpj.Substring(5, 1)
        Dim cnpj_digito_07 As String = cnpj.Substring(6, 1)
        Dim cnpj_digito_08 As String = cnpj.Substring(7, 1)
        Dim cnpj_digito_09 As String = cnpj.Substring(8, 1)
        Dim cnpj_digito_10 As String = cnpj.Substring(9, 1)
        Dim cnpj_digito_11 As String = cnpj.Substring(10, 1)
        Dim cnpj_digito_12 As String = cnpj.Substring(11, 1)
        Dim cnpj_dig_vericador_01 As String = cnpj.Substring(12, 1)
        Dim cnpj_dig_vericador_02 As String = cnpj.Substring(13, 1)
        Dim soma_cnpj_dig_verificador_01, soma_cnpj_dig_verificador_02 As String

        'Algoritimo para validar o primeiro digito verificar de CNPJ:
        'Distribua os 12 primeiros dígitos do CNPJ, multiplicando-os na sequencia:
        '5,4,3,2,9,8,7,6,5,4,3,2

        soma_cnpj_dig_verificador_01 = (cnpj_digito_01 * 5) + (cnpj_digito_02 * 4) + (cnpj_digito_03 * 3) + (cnpj_digito_04 * 2) +
                              (cnpj_digito_05 * 9) + (cnpj_digito_06 * 8) + (cnpj_digito_07 * 7) + (cnpj_digito_08 * 6) +
                              (cnpj_digito_09 * 5) + (cnpj_digito_10 * 4) + (cnpj_digito_11 * 3) + (cnpj_digito_12 * 2)

        Dim sobra_cnpj_dig_verificador_01 As String = soma_cnpj_dig_verificador_01 Mod 11

        If sobra_cnpj_dig_verificador_01 < 2 Then

            sobra_cnpj_dig_verificador_01 = 0

        Else

            sobra_cnpj_dig_verificador_01 = (11 - (sobra_cnpj_dig_verificador_01))

        End If

        If sobra_cnpj_dig_verificador_01 <> cnpj_dig_vericador_01 Then

            EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        'Algoritimo para validar o segundo digito verificar de CNPJ:
        'Distribua os 12 primeiros dígitos E o primeiro digito verificador do CNPJ , multiplicando-os na sequencia:
        '6,5,4,3,2,9,8,7,6,5,4,3,2

        soma_cnpj_dig_verificador_02 = (cnpj_digito_01 * 6) + (cnpj_digito_02 * 5) + (cnpj_digito_03 * 4) + (cnpj_digito_04 * 3) +
                                (cnpj_digito_05 * 2) + (cnpj_digito_06 * 9) + (cnpj_digito_07 * 8) + (cnpj_digito_08 * 7) +
                                (cnpj_digito_09 * 6) + (cnpj_digito_10 * 5) + (cnpj_digito_11 * 4) + (cnpj_digito_12 * 3) +
                                (cnpj_dig_vericador_01 * 2)

        'Dim sobra_cnpj_dig_verificador_02 As String = (soma_cnpj_dig_verificador_02 / 11) Mod 11

        Dim sobra_cnpj_dig_verificador_02 As String = soma_cnpj_dig_verificador_02 Mod 11

        If sobra_cnpj_dig_verificador_02 < 2 Then

            sobra_cnpj_dig_verificador_02 = 0

        Else

            sobra_cnpj_dig_verificador_02 = (11 - (sobra_cnpj_dig_verificador_02))

        End If

        If sobra_cnpj_dig_verificador_02 <> cnpj_dig_vericador_02 Then

            EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
            TxtCpf.Focus()
            Return False

        End If

        Return True

    End Function

End Class
