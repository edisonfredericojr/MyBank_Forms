Public Class FrmContaBancaria
    '_dadosConta = Variável
    '2 tipos de variavel - Tipos Primitivos (string, integer, decimal, boolean, date), Tipos Complexos = objetos em geral
    'NULL => Ausência de valor 
    'Dim nome As Date 'DEFAULT

    Private _dadosConta As ContaBancaria
    Private _cadClientes As New CadastroClientes

    Private Function Consiste() As Boolean

        Dim metodos As New Metodos
        Dim valida_campos As String = metodos.Valida_Controles(Me.Controls)

        If valida_campos <> "" Then

            EMensagem.Msg("Os seguintes campos não foram preenchidos: " & vbNewLine & valida_campos, EMensagemBase.tipo_mensagem.AVISO)
            Return False

        End If

        'If OptCpf.Checked AndAlso _dadosclientes.CpfCnpj.Length < 11 Then

        '    EMensagem.Msg("Informe um número de CPF válido com 11 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
        '    TxtCpf.Focus()
        '    Return False

        'End If

        'If OptCnpj.Checked AndAlso TxtCpf.Text.Length < 14 Then

        '    EMensagem.Msg("Informe um número de CNPJ válido com 14 digítos!", EMensagemBase.tipo_mensagem.AVISO)
        '    TxtCpf.Focus()
        '    Return False

        'End If
        'escopo de variaveis e funções
        'privado, pulbico (global)

        'Variaves dados pessoais
        _cadClientes.CpfCnpj = RetornaNumeros(TxtCpf.Text)
        _cadClientes.Proprietario = TxtNome.Text
        _cadClientes.Email = TxtEmail.Text
        _cadClientes.Telefone = RetornaNumeros(TxtTelefone.Text)
        _cadClientes.Celular = RetornaNumeros(TxtCelular.Text)
        _cadClientes.Foto = PicFoto.ImageLocation

        'Variaveis Endereço
        _cadClientes.Cep = RetornaNumeros(TxtCep.Text)
        _cadClientes.Endereco = TxtEndereco.Text
        _cadClientes.Numero = RetornaNumeros(TxtNumero.Text)
        _cadClientes.Complemento = TxtComplemento.Text
        _cadClientes.Referencia = TxtReferencia.Text
        _cadClientes.Bairro = TxtBairro.Text
        _cadClientes.Cidade = TxtCidade.Text
        _cadClientes.Estado = CmbEstado.Text

        'Variaveis dados da conta bancária

        _cadClientes.TipoConta = CmbTipoConta.Text
        _cadClientes.TipoCliente = CmbTipoCliente.Text
        _cadClientes.Agencia = RetornaNumeros(TxtAgencia.Text)

        Dim validacao As New ValidacoesCadastrais()

        If OptCpf.Checked = True Then

            If validacao.ValidarCpf(_cadClientes.CpfCnpj) = False Then

                EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
                TxtCpf.Focus()
                Return False

            End If

        End If

        If OptCnpj.Checked = True Then

            If validacao.ValidarCnpj(_cadClientes.CpfCnpj) = False Then

                EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo Cnpj")
                TxtCpf.Focus()
                Return False

            End If

        End If

        If validacao.ValidarNome(_cadClientes.Proprietario) = False Then

            EMensagem.Msg("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", EMensagemBase.tipo_mensagem.AVISO)
            'MsgBox("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", MsgBoxStyle.Exclamation)
            TxtNome.Focus()
            Return False

        End If

        If validacao.ValidarNumeroTelefone(_cadClientes.Celular) = False Then

            EMensagem.Msg("Informe um número de celular válido com (DDD) + 09 números!", EMensagemBase.tipo_mensagem.AVISO, "Campo celular")
            TxtCelular.Focus()
            Return False

        End If

        'Endereço

        '_dadosCliente = New CadastroClientes
        '_cep = RetornaNumeros(TxtCep.Text)

        If validacao.ValidarCep(_cadClientes.Cep) = False Then

            EMensagem.Msg("Informe um número de CEP válido com 08 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo cep")
            TxtCep.Focus()
            Return False

        End If

        'If CmbEstado.Text.Length <> 2 Then

        '    EMensagem.Msg("Informe um Estado com 02 caracteres válidos!", EMensagemBase.tipo_mensagem.AVISO, "Campo estado")
        '    CmbEstado.Focus()
        '    Return False

        'End If

        'Dados bancários

        If _dadosConta IsNot Nothing Then

            EMensagem.Msg("Conta já cadastrada! Número da conta: " & _dadosConta.NumeroContaBancaria, EMensagemBase.tipo_mensagem.AVISO)
            'MsgBox("Conta já cadastrada. Número da conta: " & _dadosConta.Numero, MsgBoxStyle.Information, "Cadastro de conta")
            Return False

        End If

        'If TxtAgencia.Text.Length < 4 Then

        '    EMensagem.Msg("Informe um número de agência válida com 04 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo agência")
        '    TxtAgencia.Focus()
        '    Return False

        'End If

        Return True

    End Function

    'Private Function _dadosclientes() As CadastroClientes
    '    Throw New NotImplementedException()
    'End Function

    Private Sub CmdCadastrarConta_Click(sender As Object, e As EventArgs) Handles CmdCadastrarConta.Click

        If Consiste() = False Then
            Exit Sub
        End If

        'If _dadosConta Is Nothing Then (coloquei dentro do CONSISTE - apenas para estudo mantive o comentario
        _dadosConta = New ContaBancaria(_cadClientes.Proprietario, _cadClientes.CpfCnpj, 0.00)

        LblNumeroConta.Text = (_dadosConta.NumeroContaBancaria.ToString())
        '_cadClientes.NumeroConta = (_dadosConta.NumeroContaBancaria)
        'MsgBox("Numero da conta é: " & _dadosConta.Numero, MsgBoxStyle.Information)
        EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " & _dadosConta.NumeroContaBancaria, EMensagemBase.tipo_mensagem.INFORMACAO)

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

            'TxtCpf.MaxLength = 14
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

            'TxtCpf.MaxLength = 18
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()
            ''ChkCpfCnpj.Text = "Pessoa física"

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

    Private Sub CmdNovoCadastro_Click(sender As Object, e As EventArgs) Handles CmdNovoCadastro.Click
        LimparCamposNovoCadastro()
    End Sub

    Private Sub LimparCamposNovoCadastro()

        CmbConta.Focus()

        CmbConta.Text = String.Empty
        LblNumeroConta.Text = "Não Cadastrada"
        TxtCpf.Text = String.Empty
        TxtNome.Text = String.Empty
        TxtEmail.Text = String.Empty
        TxtTelefone.Text = String.Empty
        TxtCelular.Text = String.Empty
        PicFoto.Text = String.Empty
        TxtCep.Text = String.Empty
        TxtEndereco.Text = String.Empty
        TxtNumero.Text = String.Empty
        TxtComplemento.Text = String.Empty
        TxtReferencia.Text = String.Empty
        TxtBairro.Text = String.Empty
        TxtCidade.Text = String.Empty
        CmbEstado.Text = String.Empty
        CmbTipoConta.Text = String.Empty
        CmbTipoCliente.Text = String.Empty
        TxtAgencia.Text = String.Empty

    End Sub

End Class
