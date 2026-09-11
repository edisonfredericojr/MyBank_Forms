Imports System.IO
Imports System.Text
Imports Impressao
Imports Globais
Imports BLLCadContaBancaria
Imports EcleticaBox

Public Class FrmCadastroConta

    Private _movimentacao As IBLLMovimentacao
    Private _cliente As New EBLLCliente
    Private _conta As New EBLLContaBancaria
    Private _enderecoCliente As New EBLLEnderecoCliente
    Private _dadosConta As IBLLCadContasBancarias
    Private _dadosCliente As IBLLCadCliente
    Private _dadosEndereco As IBLLCadEndereco
    'ReadOnly _geradorIDs As New BLLGeradorIDs ' Legado: chamadas migradas para IBLLCadContasBancarias.
    Private _codigoReferencia As UInt32
    ' O acesso ao CRUD fica nas implementações BLL.
    Dim _tpBanco As Tipo_Banco

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Public Sub New(conta As IBLLCadContasBancarias, cliente As IBLLCadCliente, endereco As IBLLCadEndereco)

        InitializeComponent()
        _dadosConta = conta
        _dadosCliente = cliente
        _dadosEndereco = endereco

    End Sub

    Private Function Consiste() As Boolean

        Try
            ''Validações dos componentes

            'SAT - 
            'EfetuarVenda, Status, CancelarVenda

            'IOperacoesSAT - EfetuarVenda, Status, CancelarVenda

            Dim metodos As New Metodos
            Dim valida_campos As String = metodos.Valida_Controles(Me.Controls)

            If valida_campos <> "" Then

                EMensagem.Msg("Os seguintes campos não foram preenchidos: " & vbNewLine & valida_campos, EMensagem.tipo_mensagem.AVISO)
                Return False

            End If

            'Validações dados pessoais

            Dim validacao As New BLLValidacoesCadastrais()

            If OptCpf.Checked = True Then

                If validacao.ValidarCpf(TxtCpf.Text) = False Then

                    EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagem.tipo_mensagem.AVISO, "Campo cpf")
                    TxtCpf.Focus()
                    Return False

                End If

            End If

            If OptCnpj.Checked = True Then

                If validacao.ValidarCnpj(TxtCpf.Text) = False Then

                    EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagem.tipo_mensagem.AVISO, "Campo Cnpj")
                    TxtCpf.Focus()
                    Return False

                End If

            End If

            If validacao.ValidarNome(TxtNome.Text) = False Then

                EMensagem.Msg("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", EMensagem.tipo_mensagem.AVISO)
                TxtNome.Focus()
                Return False

            End If

            If validacao.ValidarNumeroTelefone(TxtCelular.Text) = False Then

                EMensagem.Msg("Informe um número de celular válido com (DDD) + 09 números!", EMensagem.tipo_mensagem.AVISO, "Campo celular")
                TxtCelular.Focus()
                Return False

            End If

            'Validações de endereço

            If validacao.ValidarCep(TxtCep.Text) = False Then

                EMensagem.Msg("Informe um número de CEP válido com 08 digítos!", EMensagem.tipo_mensagem.AVISO, "Campo cep")
                TxtCep.Focus()
                Return False

            End If

            If validacao.ValidarNumeroResidencial(TxtNumero.Text) = False Then

                EMensagem.Msg("Informe um número de residência válido!", EMensagem.tipo_mensagem.AVISO, "Campo numero")
                TxtNumero.Focus()
                Return False

            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        End Try

        Return True

    End Function

    Private Sub CmdCadastrarConta_Click(sender As Object, e As EventArgs) Handles CmdCadastrarConta.Click

        If Consiste() = False Then
            Exit Sub
        End If

        Try

            If CmdCadastrarConta.Text = "&Gravar conta" Then

                _codigoReferencia = _dadosConta.GerarCodigoCliente()
                _cliente = CarregarDadosCliente(_codigoReferencia)
                _conta = CarregarDadosConta(_codigoReferencia)
                _enderecoCliente = CarregarDadosEndereco(_codigoReferencia)
                _conta.codigo_conta = _dadosConta.GerarCodigoConta()
                _enderecoCliente.codigo_endereco = _dadosConta.GerarCodigoEndereco()
                _conta.numero = _dadosConta.GerarNumeroContaBancaria()

                Dim nomeCliente As String = Nothing
                Dim cpfCliente As String = Nothing

                If ValidarCadastroContaBancaria(_cliente.cpf_cnpj, nomeCliente, cpfCliente) Then

                    EMensagem.Msg("CPF/CNPJ já cadastrado!" & vbCrLf & vbCrLf &
                    "Cliente: " & nomeCliente & vbCrLf & vbCrLf &
                    "CPF/CNPJ: " & cpfCliente & vbCrLf & vbCrLf &
                    "Insira um novo CPF/CNPJ para continuar com o cadastro da nova conta bancária!", EMensagem.tipo_mensagem.AVISO, "Campo CPF")

                    TxtCpf.Focus()

                    Exit Sub

                End If

                CadastrarContaBancaria()

                CarregarComboContasBancarias()

                If CmbNumeroConta.Items.Contains(_conta.numero.ToString()) Then
                    CmbNumeroConta.SelectedItem = _conta.numero.ToString()
                Else
                    CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1
                End If

                LblNumeroConta.Text = _conta.numero
                LblNumeroConta.Enabled = True
                CmdSacar.Enabled = True
                CmdDepositar.Enabled = True
                CmdCadastrarConta.Text = If(CmbNumeroConta.Items.Count = 0, "&Gravar conta", "&Editar conta")
                TxtCpf.Enabled = False

                If OptCnpj.Checked = True Then

                    OptCpf.Enabled = False

                Else

                    OptCnpj.Enabled = False

                End If

                EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " & LblNumeroConta.Text, EMensagem.tipo_mensagem.INFORMACAO)

                Cursor = Cursors.WaitCursor
                Threading.Thread.Sleep(1000)

            Else

                ' Atualiza os dados da conta existente

                If CmbNumeroConta.SelectedItem Is Nothing Then
                    EMensagem.Msg("Selecione uma conta para editar.", EMensagem.tipo_mensagem.AVISO)
                    Return
                End If
                Dim numeroConta As String = CmbNumeroConta.SelectedItem.ToString()
                Dim codigoReferencia As ULong = ObterClientePorNumeroConta(numeroConta)

                _cliente = CarregarDadosCliente(codigoReferencia)
                Dim contaSelecionada = _dadosConta.CarregarNumeroConta(numeroConta)
                If contaSelecionada Is Nothing Then Throw New InvalidOperationException("Conta não encontrada.")
                _conta = CarregarDadosConta(codigoReferencia)
                _conta.codigo_conta = contaSelecionada.codigo_conta
                _conta.saldo = contaSelecionada.saldo
                _enderecoCliente = CarregarDadosEndereco(codigoReferencia)
                _conta.numero = numeroConta

                If CmbNumeroConta.SelectedItem Is Nothing Then

                    EMensagem.Msg("Selecione uma conta bancária para editar informações!", EMensagem.tipo_mensagem.AVISO)
                    Exit Sub

                End If

                EditarContaBancaria()

                CarregarComboContasBancarias()

                If CmbNumeroConta.Items.Contains(_conta.numero.ToString()) Then

                    CmbNumeroConta.SelectedItem = _conta.numero.ToString()

                Else

                    CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1

                End If

                LblNumeroConta.Text = _conta.numero
                LblNumeroConta.Enabled = True
                CmdSacar.Enabled = True
                CmdDepositar.Enabled = True
                TxtCpf.Enabled = False

                If OptCnpj.Checked = True Then

                    OptCpf.Enabled = False

                Else

                    OptCnpj.Enabled = False

                End If

                EMensagem.Msg("Conta bancária editada com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)

                Cursor = Cursors.WaitCursor
                Threading.Thread.Sleep(1000)

            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

        Cursor = Cursors.Default

    End Sub

    Private Sub CmdSair_Click(sender As Object, e As EventArgs) Handles CmdSair.Click

        Me.Close()

    End Sub

    Private Sub CmdSacar_Click(sender As Object, e As EventArgs) Handles CmdSacar.Click

        Try

            If CmbNumeroConta.SelectedItem Is Nothing OrElse _conta Is Nothing OrElse _conta.codigo_conta <= 0 Then
                EMensagem.Msg("Selecione uma conta cadastrada.", EMensagem.tipo_mensagem.AVISO)
                Return
            End If
            _conta = _dadosConta.CarregarNumeroConta(CmbNumeroConta.SelectedItem.ToString())
            Dim frmSaque As New FrmSaque(_conta, _movimentacao)
            Dim modal As New EModal(frmSaque)
            modal.ShowModal()

            CarregarTransacoes()

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Sub CmdDepositar_Click(sender As Object, e As EventArgs) Handles CmdDepositar.Click

        Try

            If CmbNumeroConta.SelectedItem Is Nothing OrElse _conta Is Nothing OrElse _conta.codigo_conta <= 0 Then
                EMensagem.Msg("Selecione uma conta cadastrada.", EMensagem.tipo_mensagem.AVISO)
                Return
            End If
            _conta = _dadosConta.CarregarNumeroConta(CmbNumeroConta.SelectedItem.ToString())
            Dim frmDeposito As New FrmDeposito(_conta, _movimentacao)
            Dim modal As New EModal(frmDeposito)
            modal.ShowModal()

            CarregarTransacoes()

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Sub TxtNome_Enter(sender As Object, e As EventArgs) Handles TxtNome.Enter

        TxtNome.SelectionStart = TxtNome.Text.Length ' Coloca o cursor no final do texto

    End Sub

    Public Sub CarregarTransacoes()
        Try
            LstExtrato.Items.Clear()
            If _conta Is Nothing OrElse _conta.codigo_conta <= 0 OrElse CmbNumeroConta.SelectedItem Is Nothing Then Return
            _conta = _dadosConta.CarregarNumeroConta(CmbNumeroConta.SelectedItem.ToString())
            If _conta Is Nothing Then Throw New InvalidOperationException("Não foi possível atualizar a conta selecionada.")
            Dim movimentos = _movimentacao.ObterExtrato(_conta.codigo_conta)
            For Each transacao In movimentos
                Dim debito = transacao.tipo = CByte(EBLLMovimentacao.TipoMovimentacao.Debito)
                Dim item As New ListViewItem(transacao.data_transacao.ToString("dd/MM/yyyy HH:mm:ss"))
                item.SubItems.Add(If(debito, "- ", "+ ") & transacao.valor.ToString("0.00"))
                item.SubItems.Add(If(debito, "Débito", "Crédito"))
                ' A tabela não armazena saldo histórico: não inventar um saldo inicial zero.
                item.SubItems.Add(transacao.observacao)
                item.ToolTipText = transacao.observacao
                item.ForeColor = If(debito, Color.Red, Color.Blue)
                LstExtrato.Items.Add(item)
            Next
            LstExtrato.Items.Add("Lançamentos: " & movimentos.Count.ToString())
            LstExtrato.Items.Add("Saldo atual: " & _conta.saldo.ToString("0.00"))
        Catch ex As Exception
            EMensagem.Msg(ex.Message, EMensagem.tipo_mensagem.PROBLEMA)
        End Try
    End Sub

' LEGADO: preservado para estudo; substituído por IBLLMovimentacao.
'     Public Sub CarregarTransacoes()
' 
'         Try
' 
'             LstExtrato.Items.Clear()
' 
'             LstExtrato.Items.Add("")
' 
'             Dim saldoAtual As Decimal = 0
' 
'             For Each transacao In _dadosConta.ListaTransacoes
' 
'                 Dim item As New ListViewItem()
' 
'                 item.Text = transacao.Data.ToString("dd/MM/yyyy HH:mm:ss")
' 
'                 If transacao.Tipo = "Debito" Then
' 
'                     saldoAtual -= transacao.Valor
' 
'                     item.SubItems.Add(transacao.Valor.ToString("- 0.00"))
'                     item.SubItems.Add(transacao.Tipo)
'                     item.SubItems.Add(saldoAtual.ToString("0.00"))
' 
'                     item.BackColor = Color.LightPink
'                     item.ForeColor = Color.Red
' 
'                 ElseIf transacao.Tipo = "Credito" Then
' 
'                     saldoAtual += transacao.Valor
' 
'                     item.SubItems.Add(transacao.Valor.ToString("+ 0.00"))
'                     item.SubItems.Add(transacao.Tipo)
' 
'                     item.SubItems.Add(saldoAtual.ToString("0.00"))
' 
'                     item.BackColor = SystemColors.GradientActiveCaption
'                     item.ForeColor = Color.Blue
' 
'                 Else
' 
'                     ' Restaure as cores padrão para outros tipos de transações
'                     item.BackColor = SystemColors.Window
'                     item.ForeColor = SystemColors.ControlText
' 
'                 End If
' 
'                 LstExtrato.Items.Add(item)
'                 LstExtrato.Items.Add("")
' 
'             Next
' 
'             Dim posicaoLabelSaldo As String = ("Lançamentos: " & _dadosConta.ListaTransacoes.Count())
' 
'             LstExtrato.Items.Add(posicaoLabelSaldo)
'             LstExtrato.Items.Add("")
'             LstExtrato.Items.Add("Saldo do dia: " & _conta.saldo.ToString("0.00"))
' 
'         Catch ex As Exception
' 
'             Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
'             EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
' 
'         End Try
' 
'     End Sub


    Private Sub OptCpf_CheckedChanged(sender As Object, e As EventArgs) Handles OptCpf.CheckedChanged

        If OptCpf.Checked = True Then

            LblNome.Visible = True
            LblRazaoSocial.Visible = False
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()

        End If

    End Sub

    Private Sub OptCnpj_CheckedChanged(sender As Object, e As EventArgs) Handles OptCnpj.CheckedChanged

        If OptCnpj.Checked = True Then

            LblRazaoSocial.Visible = True
            LblNome.Visible = False
            TxtCpf.Text = String.Empty
            TxtCpf.Focus()

        End If

    End Sub

    Private Sub PicFoto_Click(sender As Object, e As EventArgs) Handles PicFoto.Click

        Try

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

                'If File.Exists(caminhoDaImagem) Then
                ' Carrega a imagem selecionada no PictureBox
                PicFoto.ImageLocation = caminhoDaImagem
                ' Armazena o caminho da imagem no Tag do PictureBox
                'PicFoto.Tag = caminhoDaImagem

                'Else
                '    ' Exibe uma mensagem informando que o arquivo de imagem não foi encontrado
                '    MessageBox.Show("O arquivo de imagem selecionado não foi encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                'End If

            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Sub CmdNovoCadastro_Click(sender As Object, e As EventArgs) Handles CmdNovoCadastro.Click

        Try

            Cursor = Cursors.WaitCursor

            IniciarNovoCadastro()

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        Finally

            Cursor = Cursors.Default

        End Try

    End Sub

    Private Sub LimparCampos()

        Dim campos As New Metodos
        campos.Limpar(Me.Controls, CmbNumeroConta)

    End Sub

    Private Function CarregarDadosCliente(codigo As UInt64) As EBLLCliente

        Try

            Dim cliente = New EBLLCliente

            'Variaves dados pessoais

            cliente.codigo_cliente = codigo
            cliente.cpf_cnpj = TxtCpf.Text
            cliente.nome = TxtNome.Text
            cliente.email = TxtEmail.Text
            cliente.telefone = TxtTelefone.Text
            cliente.celular = TxtCelular.Text
            cliente.foto = PicFoto.ImageLocation
            cliente.tipo_cliente = CmbTipoCliente.Text

            Return cliente

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    Private Function CarregarDadosEndereco(codigo As UInt64) As EBLLEnderecoCliente

        Try

            Dim endereco = New EBLLEnderecoCliente

            ''Variaveis Endereço
            endereco.codigo_cliente = codigo
            endereco.cep = TxtCep.Text
            endereco.endereco = TxtEndereco.Text
            endereco.numero = TxtNumero.Text
            endereco.complemento = TxtComplemento.Text
            endereco.referencia = TxtReferencia.Text
            endereco.bairro = TxtBairro.Text
            endereco.cidade = TxtCidade.Text
            endereco.estado = CmbEstado.Text

            Return endereco

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    Private Function CarregarDadosConta(codigo As UInt64) As EBLLContaBancaria

        Try

            Dim conta = New EBLLContaBancaria

            conta.codigo_cliente = codigo
            conta.tipo = CmbTipoConta.Text
            'conta.TipoCliente = CmbTipoCliente.Text
            conta.agencia = TxtAgencia.Text

            Return conta

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return Nothing

        End Try

    End Function

    Private Sub CmbNumeroConta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNumeroConta.SelectedIndexChanged

        Try

            _conta = Nothing
            CmdSacar.Enabled = False
            CmdDepositar.Enabled = False
            LstExtrato.Items.Clear()
            If CmbNumeroConta.SelectedItem Is Nothing Then Exit Sub

            Dim conta As New EBLLContaBancaria
            Dim cliente As New EBLLCliente
            Dim endereco As New EBLLEnderecoCliente

            If CarregarContaBancaria(conta, cliente, endereco) Then

                CmdCadastrarConta.Text = "&Editar conta"
                LblNumeroConta.Enabled = True
                TxtCpf.Enabled = False
                CmdSacar.Enabled = True
                CmdDepositar.Enabled = True

                If OptCnpj.Checked Then
                    OptCpf.Enabled = False
                Else
                    OptCnpj.Enabled = False
                End If

                _conta = conta
                _cliente = cliente
                _enderecoCliente = endereco
                PreencherCamposConta(conta)
                CarregarTransacoes()

                PreencherCamposCliente(cliente)

                PreencherCamposEndereco(endereco)

            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Sub PreencherCamposConta(conta As EBLLContaBancaria)

        CmbTipoConta.Text = conta.tipo
        TxtAgencia.Text = conta.agencia
        LblNumeroConta.Text = conta.numero

    End Sub

    Private Sub PreencherCamposCliente(cliente As EBLLCliente)

        TxtCpf.Text = cliente.cpf_cnpj
        TxtNome.Text = cliente.nome
        TxtEmail.Text = cliente.email
        TxtTelefone.Text = cliente.telefone
        TxtCelular.Text = cliente.celular

        If String.IsNullOrEmpty(cliente.foto) Then
            PicFoto.Image = My.Resources.perfil_de_usuario_128_128
        Else
            PicFoto.ImageLocation = cliente.foto
        End If

        CmbTipoCliente.Text = cliente.tipo_cliente

    End Sub

    Private Sub PreencherCamposEndereco(endereco As EBLLEnderecoCliente)

        TxtCep.Text = endereco.cep
        TxtEndereco.Text = endereco.endereco
        TxtNumero.Text = endereco.numero
        TxtComplemento.Text = endereco.complemento
        TxtReferencia.Text = endereco.referencia
        TxtBairro.Text = endereco.bairro
        TxtCidade.Text = endereco.cidade
        CmbEstado.Text = endereco.estado

    End Sub

    Private Function ValidarCadastroContaBancaria(cpf As String, ByRef nomeExistente As String, ByRef cpfExistente As String) As Boolean

        Try

            Dim cliente As EBLLCliente = _dadosCliente.CarregarPorCpf(cpf)

            If cliente IsNot Nothing Then

                nomeExistente = cliente.nome
                cpfExistente = cliente.cpf_cnpj

                Return True ' CPF já existe

            Else

                nomeExistente = String.Empty
                cpfExistente = String.Empty

                Return False ' CPF não existe

            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
            Throw

        End Try

    End Function

    Private Sub IniciarNovoCadastro()

        Try

            CmbNumeroConta.SelectedIndex = -1
            _conta = Nothing
            LstExtrato.Items.Clear()
            LimparCampos()
            CmbNumeroConta.Focus()
            LblNumeroConta.Enabled = False
            TxtCpf.Enabled = True
            OptCpf.Enabled = True
            OptCnpj.Enabled = True
            CmdDepositar.Enabled = False
            CmdSacar.Enabled = False
            PicFoto.ImageLocation = ""
            PicFoto.Image = My.Resources.perfil_de_usuario_128_128
            LblNumeroConta.Text = "Não Cadastrada"
            CmdCadastrarConta.Text = "&Gravar conta"

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Sub CmdExcluirCadastro_Click(sender As Object, e As EventArgs) Handles CmdExcluirCadastro.Click

        Try

            ' Valida se há uma conta selecionada
            If CmbNumeroConta.SelectedItem Is Nothing Then

                EMensagem.Msg("Selecione uma conta bancária para exclusão!", EMensagem.tipo_mensagem.AVISO)
                Exit Sub

            End If

            Dim conta As New EBLLContaBancaria
            Dim cliente As New EBLLCliente
            Dim endereco As New EBLLEnderecoCliente

            If CarregarContaBancaria(conta, cliente, endereco) = True Then

                ' Confirma a exclusão
                Dim resposta As EMensagem.botao_clicado = EMensagem.Msg("Tem certeza que deseja excluir a conta bancária?", EMensagem.tipo_mensagem.PERGUNTA)

                If resposta = EMensagem.botao_clicado.SIM Then

                    ExcluirContaBancaria(conta, cliente, endereco)

                    CarregarComboContasBancarias()

                    ' Limpar os campos de exibição do registro excluído
                    IniciarNovoCadastro()

                    EMensagem.Msg("Conta bancária excluída com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)

                End If

            Else
                EMensagem.Msg("Conta bancária não encontrada no banco de dados!", EMensagem.tipo_mensagem.PROBLEMA)
            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Function ObterClientePorNumeroConta(numeroConta As String) As ULong

        Try

            Return _dadosConta.ObterCodigoClientePorNumeroConta(numeroConta)

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))
            Return 0

        End Try

    End Function

    Private Sub EditarContaBancaria()
        _dadosConta.AtualizarCadastro(_conta)
        _dadosCliente.AtualizarCadastro(_cliente)
        _dadosEndereco.AtualizarCadastro(_enderecoCliente)
    End Sub

    Private Sub FrmCadastroConta_KeyPress(sender As Object, tecla As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress

        If tecla.KeyChar = Convert.ToChar(13) Then

            tecla.Handled = True
            System.Windows.Forms.SendKeys.Send("{TAB}")

        End If

    End Sub

    Private Sub CadastrarContaBancaria()

        Try

            If Not CBool(_dadosCliente.InserirDadosCliente(_cliente)) Then Throw New InvalidOperationException("Falha ao gravar cliente.")

            If Not CBool(_dadosConta.InserirDadosContaBancaria(_conta)) Then Throw New InvalidOperationException("Falha ao gravar conta.")

            If Not CBool(_dadosEndereco.InserirDadosEndereco(_enderecoCliente)) Then Throw New InvalidOperationException("Falha ao gravar endereço.")

        Catch
            Throw
        End Try

    End Sub

    Private Sub FrmCadastroConta_Load(sender As Object, e As EventArgs) Handles Me.Load

        Try

            If _dadosConta Is Nothing Then
                _dadosConta = New BLLCadContasBancarias()
            End If

            If _dadosCliente Is Nothing Then
                _dadosCliente = New BLLCadCliente()
            End If

            If _dadosEndereco Is Nothing Then
                _dadosEndereco = New BLLCadEndereco()
            End If

            LstExtrato.ShowItemToolTips = True
            If _movimentacao Is Nothing Then _movimentacao = New BLLMovimentacao()

            DadosConexaoGenerica = New eDadosConexao(Tipo_Banco.Generico)
            DadosConexaoGenerica.host = "127.0.0.1"
            DadosConexaoGenerica.nomeBanco = "contabancaria"

            CarregarComboContasBancarias()

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    Private Sub CarregarComboContasBancarias()

        Try

            Dim lst_contas = _dadosConta.ListarNumerosContas()

            Dim contaAnterior = _conta
            CmbNumeroConta.Items.Clear()
            _conta = contaAnterior

            If lst_contas.Count > 0 Then

                For Each numero As String In lst_contas
                    CmbNumeroConta.Items.Add(numero)
                    Debug.Print(numero)
                Next

            End If

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub
    Private Sub ExcluirContaBancaria(ByRef conta As EBLLContaBancaria, ByRef cliente As EBLLCliente, ByRef endereco As EBLLEnderecoCliente)

        Try

            _dadosConta.ExcluirConta(conta)

            _dadosCliente.ExcluirCliente(conta, cliente)

            _dadosEndereco.ExcluirEndereco(conta, endereco)

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

    End Sub

    ''' <summary>
    ''' Carrega os dados completos de conta, cliente e endereço a partir do número da conta selecionada.
    ''' Retorna True se todos os dados foram encontrados, caso contrário, False.
    ''' </summary>
    ''' 
    Private Function CarregarContaBancaria(ByRef conta As EBLLContaBancaria, ByRef cliente As EBLLCliente, ByRef endereco As EBLLEnderecoCliente) As Boolean

        Try

            If CmbNumeroConta.SelectedItem Is Nothing Then
                Return False
            End If

            Dim conta_selecionada As String = CmbNumeroConta.SelectedItem

            conta = _dadosConta.CarregarNumeroConta(conta_selecionada)
            If conta Is Nothing Then Return False

            cliente = _dadosCliente.CarregarCliente(conta.codigo_cliente)
            If cliente Is Nothing Then Return False

            endereco = _dadosEndereco.CarregarEnderecoCliente(conta.codigo_cliente)
            If endereco Is Nothing Then Return False

            Return True

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

            Return False

        Finally
            Cursor = Cursors.Default
        End Try

    End Function

    'Private Function CarregarRegistrosContaBancaria(ByRef conta As EBLLConta, ByRef cliente As EBLLCliente, ByRef endereco As EBLLEnderecoCliente) As Boolean

    '    ' Recuperar o valor do item selecionado na ComboBox
    '    Dim conta_selecionada As ULong = CmbNumeroConta.SelectedItem

    '    ' Obter a conta do cliente selecionado

    '    Dim sql As New StringBuilder()

    '    sql.AppendFormat("SELECT * ")
    '    sql.AppendFormat("FROM contas_bancarias ")
    '    sql.AppendFormat("WHERE numero = '" & conta_selecionada & "'")

    '    conta = _crud.ExibirUnico(Of EBLLConta)(sql.ToString(), Tipo_Banco.Generico)
    '    sql.Clear()

    '    If conta Is Nothing Then
    '        Return False
    '    End If

    '    ' Obter o cliente da conta

    '    sql.AppendFormat("SELECT * ")
    '    sql.AppendFormat("FROM clientes ")
    '    sql.AppendFormat("WHERE codigo_cliente = '" & conta.codigo_cliente & "'")

    '    cliente = _crud.ExibirUnico(Of EBLLCliente)(sql.ToString(), Tipo_Banco.Generico)
    '    sql.Clear()

    '    If cliente Is Nothing Then
    '        Return False
    '    End If

    '    ' Obter o endereço do cliente

    '    sql.AppendFormat("SELECT * ")
    '    sql.AppendFormat("FROM enderecos_clientes ")
    '    sql.AppendFormat("WHERE codigo_cliente = '" & conta.codigo_cliente & "'")

    '    endereco = _crud.ExibirUnico(Of EBLLEnderecoCliente)(sql.ToString(), Tipo_Banco.Generico)

    '    If endereco Is Nothing Then
    '        Return False
    '    End If

    '    Return True

    'End Function

    Private Sub CmdImprimir_Click(sender As Object, e As EventArgs) Handles CmdImprimir.Click

        Try

            Cursor = Cursors.WaitCursor
            Dim obj As Object = _dadosConta.Imprimir("codigo_cliente")

            If TypeOf obj Is String Then
                EMensagem.Msg(obj.ToString, EMensagemBase.tipo_mensagem.AVISO)
            Else
                Dim form_impressao As New FrmImprimir(obj)
                form_impressao.Show()
            End If

        Catch ex As Exception
            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        Finally
            Cursor = Cursors.Default
        End Try

    End Sub

End Class
