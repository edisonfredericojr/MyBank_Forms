Imports System.IO
Imports System.Text

Imports Globais

Public Class FrmCadastroConta

    Private _listaContas As New List(Of Contas)
    Private _listaClientes As New List(Of Clientes)
    Private _listaEnderecos As New List(Of EnderecosClientes)
    Private _geraDados As New LogicaContaBancaria
    Private _codigoReferencia As String
    Dim _crud As ICrudGenerico = New CrudGenerico
    Dim _tpBanco As Tipo_Banco

    Private Function Consiste() As Boolean

        Try

            'CRUD - CREATE, READ, UPDATE, DELETE

            'CRUD também é o nome da classe no sistema usada para INTERAGIR com o banco de dados através dos comandos SQL,DML,DDL
            'SQL = Structured Query Lang **
            'DML = Data Manipulation Lang
            'DDL = Database Definition Lang

            'A class CRUD faz papel também de ORM

            'DESIGN PATTERN - ORM - Object Relational Mapping            

            'Passar variavel TipoSistema no param tipo banco pra pegar dinamicamente master ou loja de acordo cm qual sistema está rodando no momento
            'ExecutaConsulta retorna OU DataTable OU DataRow OU um valor (tipo primitivo)

            'No load configurar o a conexão do banco genérico

            'DadosConexaoGenerica.host = "localhost"
            'DadosConexaoGenerica.usuario = "ecletica"

            'Dim dt As DataTable = _crud.ExecutaConsulta("SELECT * FROM teste", Tipo_Banco.Generico)

            'If dt.Rows.Count = 0 Then
            '    'não encontrou registro
            'End If

            'For Each reg As DataRow In dt.Rows
            '    LstExtrato.Items.Add(reg.Item("num_ticket"))
            'Next

            'For Each dr As DataRow In dt.Rows
            '    LstExtrato.Items.Add(dr.Item("num_ticket"))
            'Next

            ''Param unico_registro retorna o DataRow com aquel unico registro
            'Dim row As DataRow = _crud.ExecutaConsulta("SELECT * FROM teste WHERE cod = 1", TipoSistema, False, True)

            'If row Is Nothing Then
            '    'não encontrou registro
            'End If

            'Dim nome As String = row.Item("nome")

            ''Param escalar serve pra cxonsultas que retornam uym valro só, ex SUM, MAX, COUNT
            'Dim total As Decimal = _crud.ExecutaConsulta("select SUM(vlr_total) AS total FROM pagamentos", Tipo_Banco.Generico, True)
            ''====================================================================

            '_crud.ExecutaComando("UPDATE tabela ....", TipoSistema)
            '_crud.ExecutaComando("DELETE FROM tabela ....", TipoSistema)
            '_crud.ExecutaComando("INSERT INTO tabela ....", TipoSistema)

            ''====================================================================

            ''Validações dos componentes

            Dim metodos As New Metodos
            Dim valida_campos As String = metodos.Valida_Controles(Me.Controls)

            If valida_campos <> "" Then

                EMensagem.Msg("Os seguintes campos não foram preenchidos: " & vbNewLine & valida_campos, EMensagem.tipo_mensagem.AVISO)
                Return False

            End If

            'Validações dados pessoais

            Dim validacao As New ValidacoesCadastrais()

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

        Try

            If Consiste() = False Then
                Exit Sub
            End If

            _codigoReferencia = _geraDados.GerarCodigoCliente()

            Dim cliente As Clientes = CarregarDadosCliente(_codigoReferencia)
            Dim conta As Contas = CarregarDadosConta(_codigoReferencia)
            Dim endereco As EnderecosClientes = CarregarDadosEndereco(_codigoReferencia)

            If CmdCadastrarConta.Text = "&Gravar conta" Then

                If ValidarCadastroContaBancaria(cliente.CpfCnpj) Then

                    EMensagem.Msg("CPF/CNPJ já cadstrado!" & vbCrLf & vbCrLf &
                                  "Cliente:" & cliente.Nome & vbCrLf & vbCrLf &
                                  "CPF/CNPJ:" & cliente.CpfCnpj & vbCrLf & vbCrLf &
                                  "Insira um novo CPF/CNPJ para continuar com o cadastro da nova conta bancária!", EMensagem.tipo_mensagem.AVISO, "Campo CPF")
                    TxtCpf.Focus()

                    Exit Sub

                End If

                'Dim sql As String
                'sql = "INSERT INTO tabela SET "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "
                'sql &= "campo = '" & contaBancaria.Telefone & "', "

                'Dim sb As New Text.StringBuilder
                'sb.Append("")

                conta.NumeroConta = _geraDados.NumeroContaBancaria.ToString

                _listaContas.Add(conta)
                CmbNumeroConta.Items.Clear()

                InserirConta()

                For Each contab As Contas In _listaContas

                    CmbNumeroConta.Items.Add(conta.NumeroConta.ToString())

                Next

                LblNumeroConta.Text = conta.NumeroConta
                CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1
                LblNumeroConta.Enabled = True
                CmdSacar.Enabled = True
                CmdDepositar.Enabled = True
                CmdCadastrarConta.Text = If(CmbNumeroConta.Items.Count = 0, "&Gravar conta", "&Editar conta")

                If OptCnpj.Checked = True Then

                    OptCpf.Enabled = False

                Else

                    OptCnpj.Enabled = False

                End If

                'OptCpf.Visible = False
                'OptCnpj.Visible = False

                EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " & LblNumeroConta.Text, EMensagem.tipo_mensagem.INFORMACAO)

                Cursor = Cursors.WaitCursor
                Threading.Thread.Sleep(1000)

            Else

                If CmdCadastrarConta.Text = "&Editar conta" Then
                    ' Desabilita o campo CPF para edição
                    TxtCpf.Enabled = False

                    ' Atualiza os dados da conta existente
                    EditarContaBancaria(cliente, endereco, conta)

                End If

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

            Dim frmSaque As New FrmSaque(_geraDados)
            Dim modal As New EModal(frmSaque)

            modal.ShowModal()

            CarregarTransacoes()

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub CmdDepositar_Click(sender As Object, e As EventArgs) Handles CmdDepositar.Click

        Try

            'If _dadosConta Is Nothing Then
            '    MsgBox("Cadstre primeiro seu tchongo")
            '    TxtNome.Focus()
            '    Exit Sub
            'End If

            Dim frmDeposito As New FrmDeposito(_geraDados)
            Dim modal As New EModal(frmDeposito)
            '_frm.Show()     'form normal - permite multi telas
            '_frm.ShowDialog()   'form modal
            'Dim objModal As New EModal(_frm)
            'objModal.ShowModal()

            'frmDeposito.ShowDialog()
            modal.ShowModal()

            CarregarTransacoes()

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub TxtNome_Enter(sender As Object, e As EventArgs) Handles TxtNome.Enter

        TxtNome.SelectionStart = TxtNome.Text.Length ' Coloca o cursor no final do texto

    End Sub

    Public Sub CarregarTransacoes()

        'Try

        'LstExtrato.Items.Clear()

        'LstExtrato.Items.Add("")

        'Dim saldoAtual As Decimal = 0

        'For Each transacao In _dadosConta.ListaTransacoes

        '    Dim item As New ListViewItem()

        '    item.Text = transacao.Data.ToString("dd/MM/yyyy HH:mm:ss")

        '    If transacao.Tipo = "Debito" Then

        '        saldoAtual -= transacao.Valor

        '        item.SubItems.Add(transacao.Valor.ToString("- 0.00"))
        '        item.SubItems.Add(transacao.Tipo)
        '        item.SubItems.Add(saldoAtual.ToString("0.00"))
        '        '1,55354
        '        '0.0
        '        '1,6

        '        '1 - um
        '        '250 - duzneots e cinquenta
        '        '1000000 - um milhão
        '        '#,##0.000 - format
        '        '1.000.000,00
        '        '0.50 - cinquenta centavos
        '        '1,6
        '        '0.00000
        '        '1,60000

        '        item.BackColor = Color.LightPink
        '        item.ForeColor = Color.Red

        '    ElseIf transacao.Tipo = "Credito" Then

        '        saldoAtual += transacao.Valor

        '        item.SubItems.Add(transacao.Valor.ToString("+ 0.00"))
        '        item.SubItems.Add(transacao.Tipo)

        '        item.SubItems.Add(saldoAtual.ToString("0.00"))

        '        item.BackColor = SystemColors.GradientActiveCaption
        '        item.ForeColor = Color.Blue

        '    Else

        '        ' Restaure as cores padrão para outros tipos de transações
        '        item.BackColor = SystemColors.Window
        '        item.ForeColor = SystemColors.ControlText

        '    End If

        '    LstExtrato.Items.Add(item)
        '    LstExtrato.Items.Add("")

        'Next

        'Dim posicaoLabelSaldo As String = ("Lançamentos: " & _dadosConta.ListaTransacoes.Count())

        'LstExtrato.Items.Add(posicaoLabelSaldo)
        'LstExtrato.Items.Add("")
        'LstExtrato.Items.Add("Saldo do dia: " & _dadosConta.Saldo.ToString("0.00"))

        'Catch ex As Exception

        '    Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
        '    EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        'End Try

    End Sub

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

            CadastrarNovaContaBancaria()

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

    Private Function CarregarDadosCliente(codigo As String) As Clientes

        Try

            Dim cliente = New Clientes

            'Variaves dados pessoais

            cliente.CodigoCliente = codigo
            cliente.CpfCnpj = TxtCpf.Text
            cliente.Nome = TxtNome.Text
            cliente.Email = TxtEmail.Text
            cliente.Telefone = TxtTelefone.Text
            cliente.Celular = TxtCelular.Text
            cliente.Foto = PicFoto.ImageLocation
            cliente.TipoCliente = CmbTipoCliente.Text

            Return cliente

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Function CarregarDadosEndereco(codigo As String) As EnderecosClientes

        Try

            Dim endereco = New EnderecosClientes

            ''Variaveis Endereço
            endereco.CodigoEndereco = codigo
            endereco.Cep = TxtCep.Text
            endereco.Endereco = TxtEndereco.Text
            endereco.Numero = TxtNumero.Text
            endereco.Complemento = TxtComplemento.Text
            endereco.Referencia = TxtReferencia.Text
            endereco.Bairro = TxtBairro.Text
            endereco.Cidade = TxtCidade.Text
            endereco.Estado = CmbEstado.Text

            Return endereco

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Function CarregarDadosConta(codigo As String) As Contas

        Try

            Dim conta = New Contas

            'Variaveis dados da conta bancária
            '_geraDados = New LogicaContaBancaria
            'conta.NumeroConta = _geraDados.NumeroContaBancaria.ToString

            conta.CodigoConta = codigo
            conta.TipoConta = CmbTipoConta.Text
            'conta.TipoCliente = CmbTipoCliente.Text
            conta.Agencia = TxtAgencia.Text

            'Dim cliente = New Clientes
            'Dim enderecos = New EnderecosClientes

            ''Variaves dados pessoais
            ''cliente.NumeroConta = _dadosConta.NumeroContaBancaria
            'cliente.CpfCnpj = TxtCpf.Text
            'cliente.Nome = TxtNome.Text
            'cliente.Email = TxtEmail.Text
            'cliente.Telefone = TxtTelefone.Text
            'cliente.Celular = TxtCelular.Text

            'cliente.Foto = PicFoto.ImageLocation

            'If PicFoto.Tag IsNot Nothing Then

            '    conta.Foto = PicFoto.Tag.ToString()

            'Else

            'conta.Foto = "D:\Projetos_DEV\Documentação\Imagens\perfil-de-usuario_128_128.png"

            'Dim caminhoFotoPadrao As Image = My.Resources.perfil_de_usuario_128_128
            '' Definir a imagem padrão no controle de imagem
            'PicFoto.Image = caminhoFotoPadrao

            'End If

            ''Variaveis Endereço
            'enderecos.Cep = TxtCep.Text
            'enderecos.Endereco = TxtEndereco.Text
            'enderecos.Numero = TxtNumero.Text
            'enderecos.Complemento = TxtComplemento.Text
            'enderecos.Referencia = TxtReferencia.Text
            'enderecos.Bairro = TxtBairro.Text
            'enderecos.Cidade = TxtCidade.Text
            'enderecos.Estado = CmbEstado.Text

            Return conta

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Sub CmbNumeroConta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNumeroConta.SelectedIndexChanged

        Try
            ' Verifica se há um número de conta selecionado
            If CmbNumeroConta.SelectedItem IsNot Nothing Then
                ' Obtém o número de conta selecionado
                Dim conta_selecionada As String = CmbNumeroConta.SelectedItem.ToString()

                ' Consulta a conta correspondente
                Dim sql_conta As New StringBuilder

                sql_conta.AppendFormat("SELECT * FROM contas_bancarias WHERE numero = " & conta_selecionada)
                Dim dt_conta As DataTable = _crud.ExecutaConsulta(sql_conta.ToString(), Tipo_Banco.Generico)

                ' Verifica se a conta foi encontrada
                If dt_conta.Rows.Count > 0 Then

                    ' Cria objetos para armazenar os dados da conta, cliente e endereço
                    Dim conta As New Contas
                    Dim cliente As New Clientes
                    Dim endereco_cliente As New EnderecosClientes

                    ' Carrega as informações da conta
                    conta.CodigoConta = dt_conta.Rows(0)("codigo_conta").ToString()
                    cliente.CodigoCliente = dt_conta.Rows(0)("codigo_cliente").ToString()
                    conta.NumeroConta = dt_conta.Rows(0)("numero").ToString()
                    conta.TipoConta = dt_conta.Rows(0)("tipo").ToString()
                    conta.Agencia = dt_conta.Rows(0)("agencia").ToString()
                    conta.Saldo = Convert.ToDecimal(dt_conta.Rows(0)("saldo"))

                    ' Carrega os campos do formulário com os dados da conta
                    CmdCadastrarConta.Text = "&Editar conta"
                    LblNumeroConta.Text = CmbNumeroConta.SelectedItem.ToString()
                    LblNumeroConta.Enabled = True
                    CmdSacar.Enabled = True
                    CmdDepositar.Enabled = True
                    CmbTipoConta.Text = conta.TipoConta
                    TxtAgencia.Text = conta.Agencia

                    ' Consulta o cliente correspondente
                    Dim sql_cliente As New StringBuilder()

                    sql_cliente.AppendFormat("SELECT * FROM clientes WHERE codigo_cliente = " & cliente.CodigoCliente)
                    Dim dt_cliente As DataTable = _crud.ExecutaConsulta(sql_cliente.ToString(), Tipo_Banco.Generico)

                    ' Verifica se o cliente foi encontrado
                    If dt_cliente.Rows.Count > 0 Then

                        ' Carrega as informações do cliente
                        cliente.CodigoCliente = dt_cliente.Rows(0)("codigo_cliente").ToString()
                        cliente.CpfCnpj = dt_cliente.Rows(0)("cpf_cnpj").ToString()
                        cliente.Nome = dt_cliente.Rows(0)("nome").ToString()
                        cliente.Email = dt_cliente.Rows(0)("email").ToString()
                        cliente.Telefone = dt_cliente.Rows(0)("telefone").ToString()
                        cliente.Celular = dt_cliente.Rows(0)("celular").ToString()
                        cliente.Foto = dt_cliente.Rows(0)("foto").ToString()
                        cliente.TipoCliente = dt_cliente.Rows(0)("tipo_cliente").ToString()

                        ' Atualiza os campos do formulário com os dados do cliente
                        TxtCpf.Text = cliente.CpfCnpj
                        TxtNome.Text = cliente.Nome
                        TxtEmail.Text = cliente.Email
                        TxtTelefone.Text = cliente.Telefone
                        TxtCelular.Text = cliente.Celular
                        PicFoto.ImageLocation = cliente.Foto
                        CmbTipoCliente.Text = cliente.TipoCliente

                        ' Consulta o endereço correspondente
                        Dim sql_endereco As New StringBuilder()

                        sql_endereco.AppendFormat("SELECT * FROM enderecos_clientes WHERE codigo_cliente = '{0}'", cliente.CodigoCliente)
                        Dim dt_endereco As DataTable = _crud.ExecutaConsulta(sql_endereco.ToString(), Tipo_Banco.Generico)

                        ' Verifica se o endereço foi encontrado
                        If dt_endereco.Rows.Count > 0 Then

                            ' Carrega as informações do endereço
                            endereco_cliente.CodigoEndereco = dt_endereco.Rows(0)("codigo_endereco").ToString()
                            endereco_cliente.Cep = dt_endereco.Rows(0)("cep").ToString()
                            endereco_cliente.Endereco = dt_endereco.Rows(0)("endereco").ToString()
                            endereco_cliente.Numero = dt_endereco.Rows(0)("numero").ToString()
                            endereco_cliente.Complemento = dt_endereco.Rows(0)("complemento").ToString()
                            endereco_cliente.Referencia = dt_endereco.Rows(0)("referencia").ToString()
                            endereco_cliente.Bairro = dt_endereco.Rows(0)("bairro").ToString()
                            endereco_cliente.Cidade = dt_endereco.Rows(0)("cidade").ToString()
                            endereco_cliente.Estado = dt_endereco.Rows(0)("estado").ToString()

                            ' Atualiza os campos do formulário com os dados do endereço
                            TxtCep.Text = endereco_cliente.Cep
                            TxtEndereco.Text = endereco_cliente.Endereco
                            TxtNumero.Text = endereco_cliente.Numero
                            TxtComplemento.Text = endereco_cliente.Complemento
                            TxtReferencia.Text = endereco_cliente.Referencia
                            TxtBairro.Text = endereco_cliente.Bairro
                            TxtCidade.Text = endereco_cliente.Cidade
                            CmbEstado.Text = endereco_cliente.Estado

                        End If

                    End If

                End If

            End If

        Catch ex As Exception
            ' Trate a exceção adequadamente, se necessário
            Throw
        End Try

    End Sub

    Private Function ValidarCadastroContaBancaria(cpf As String) As Boolean

        Try

            Dim sql As New StringBuilder()
            sql.AppendFormat("SELECT COUNT(*) AS Total FROM contabancaria.clientes WHERE cpf_cnpj = '{0}'", cpf)

            ' Executa a consulta e obtém o DataTable
            Dim dt As DataTable = _crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico)

            If dt.Rows.Count > 0 Then
                ' Converte o resultado da contagem para inteiro
                Dim resultado As Integer = Convert.ToInt32(dt.Rows(0)("Total"))
                Return resultado > 0 ' Retorna True se o CPF já existe
            End If

            Return False ' Retorna False se não houver registros

        Catch ex As Exception
            Throw New Exception("Erro ao validar CPF: " & ex.Message)
        End Try

    End Function

    'Private Function ValidarCadastroContaBancaria(cpf As String) As Boolean

    '    'For Each conta As Contas In _listaContas

    '    '    If conta.CpfCnpj = cpf Then

    '    '        Return True ' CPF já existe

    '    '    End If

    '    'Next

    '    For Each conta As Contas In _listaContas
    '        ' Encontre o cliente correspondente à conta
    '        Dim clienteExistente As Clientes = _listaClientes.FirstOrDefault(Function(cli) cli.CodigoCliente = conta.CodigoConta)
    '        If clienteExistente IsNot Nothing AndAlso clienteExistente.CpfCnpj = cpf Then
    '            Return True ' CPF já existe
    '        End If
    '    Next

    '    Return False ' CPF não existe

    '    'Private Function ValidarCadastroContaBancaria(cpf As String) As Boolean
    '    '' Verifica se o CPF já existe na lista de contas
    '    'Return _listaContas.Any(Function(conta) conta.CpfCnpj = cpf)
    'End Function

    Private Sub CadastrarNovaContaBancaria()

        Try

            LimparCampos()
            CmbNumeroConta.Focus()
            LblNumeroConta.Enabled = False
            TxtCpf.Enabled = True
            OptCpf.Enabled = True
            OptCnpj.Enabled = True
            CmdDepositar.Enabled = False
            CmdSacar.Enabled = False
            PicFoto.ImageLocation = ""
            'Definir a imagem padrão no controle de imagem
            Dim caminhoFotoPadrao As Image = My.Resources.perfil_de_usuario_128_128
            PicFoto.Image = caminhoFotoPadrao
            LblNumeroConta.Text = "Não Cadastrada"
            CmdCadastrarConta.Text = "&Gravar conta"

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub CmdExcluirCadastro_Click(sender As Object, e As EventArgs) Handles CmdExcluirCadastro.Click

        Try

            Dim conta As New Contas
            Dim cliente As New Clientes
            Dim endereco As New EnderecosClientes

            ' Verificar se há um item selecionado na ComboBox
            If CmbNumeroConta.SelectedItem IsNot Nothing Then

                ' Recuperar o valor do item selecionado na ComboBox
                Dim conta_selecionada As String = CmbNumeroConta.SelectedItem.ToString()

                ' Obter o código do cliente associado à conta
                Dim sql_conta As New StringBuilder()

                sql_conta.Append("SELECT codigo_cliente FROM contas_bancarias ")
                sql_conta.Append("WHERE numero = '" & conta_selecionada & "'")

                Dim dt_conta As DataTable = _crud.ExecutaConsulta(sql_conta.ToString(), Tipo_Banco.Generico)

                ' Verifica se a conta foi encontrada
                If dt_conta.Rows.Count > 0 Then

                    Dim codigoCliente As String = dt_conta.Rows(0)("codigo_cliente").ToString()

                    ' Verifica se o cliente existe antes de atualizar
                    Dim sql_cliente As New StringBuilder()

                    sql_cliente.Append("SELECT codigo_cliente FROM clientes ")
                    sql_cliente.Append("WHERE codigo_cliente = '" & codigoCliente & "'")

                    Dim dt_cliente As DataTable = _crud.ExecutaConsulta(sql_cliente.ToString(), Tipo_Banco.Generico)

                    ' Obter o código do endereço do cliente
                    Dim sql_endereco As New StringBuilder()

                    sql_endereco.Append("SELECT codigo_endereco FROM enderecos_clientes ")
                    sql_endereco.Append("WHERE codigo_cliente = '" & codigoCliente & "'")

                    Dim dt_endereco As DataTable = _crud.ExecutaConsulta(sql_endereco.ToString(), Tipo_Banco.Generico)

                    ' Verifica se o endereço foi encontrado
                    If dt_endereco.Rows.Count > 0 Then

                        ' Verifica se o cliente encontrado corresponde ao cliente passado
                        If dt_cliente.Rows.Count > 0 AndAlso dt_conta.Rows(0)("codigo_cliente").ToString() = cliente.CodigoCliente AndAlso
                                                             dt_endereco.Rows(0)("codigo_cliente").ToString() = cliente.CodigoCliente Then

                            Dim resposta As EMensagem.botao_clicado = EMensagem.Msg("Tem certeza que deseja excluir a conta bancária?", EMensagem.tipo_mensagem.PERGUNTA)

                            If resposta = EMensagem.botao_clicado.SIM Then

                                ' Se todas as validações passaram, realiza os updates
                                Dim sql_deleta_conta As New StringBuilder()

                                sql_deleta_conta.AppendLine("DELETE FROM contas_bancarias")
                                sql_deleta_conta.AppendFormat("WHERE codigo_cliente = " & codigoCliente)

                                Dim sql_deleta_cliente As New StringBuilder()

                                sql_deleta_cliente.AppendLine("DELETE FROM clientes")
                                sql_deleta_cliente.AppendFormat("WHERE codigo_cliente = '{0}'", codigoCliente)

                                Dim sql_deleta_endereco As New StringBuilder()

                                sql_deleta_endereco.AppendLine("DELETE FROM enderecos_clientes")
                                sql_deleta_endereco.AppendFormat("WHERE codigo_cliente = '{0}'", codigoCliente)

                                ' Executar as instruções de exclusão no banco de dados
                                _crud.ExecutaComando(sql_deleta_conta.ToString(), Tipo_Banco.Generico)
                                _crud.ExecutaComando(sql_deleta_cliente.ToString(), Tipo_Banco.Generico)
                                _crud.ExecutaComando(sql_deleta_endereco.ToString(), Tipo_Banco.Generico)

                                _crud.ExecutaComando(sql_deleta_endereco.ToString(), Tipo_Banco.Generico)

                                ' Remover o registro da lista local (_listaContas, _listaClientes e _listaEnderecos)
                                Dim contaSelecionada As Contas = _listaContas.FirstOrDefault(Function(con) conta.NumeroConta = conta_selecionada)

                                If contaSelecionada IsNot Nothing Then
                                    _listaContas.Remove(contaSelecionada)
                                End If

                                Dim cli_selecionado As Clientes = _listaClientes.FirstOrDefault(Function(cli) cli.CodigoCliente = codigoCliente)

                                If cli_selecionado IsNot Nothing Then
                                    _listaClientes.Remove(cli_selecionado)
                                End If

                                Dim enderecoSelecionado As EnderecosClientes = _listaEnderecos.FirstOrDefault(Function(endco) endco.CodigoEndereco = codigoCliente)

                                If enderecoSelecionado IsNot Nothing Then
                                    _listaEnderecos.Remove(enderecoSelecionado)
                                End If

                                ' Limpar a ComboBox
                                CmbNumeroConta.Items.Clear()

                                ' Recarregar os itens na ComboBox com a lista atualizada
                                For Each c As Contas In _listaContas
                                    CmbNumeroConta.Items.Add(conta.NumeroConta)
                                Next

                                ' Limpar os campos de exibição do registro excluído, se necessário
                                CadastrarNovaContaBancaria()

                                EMensagem.Msg("Conta bancária excluída com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)
                            End If

                        Else
                            ' Exibir uma mensagem de erro caso a conta não seja encontrada no banco de dados
                            EMensagem.Msg("Conta bancária não encontrada no banco de dados!", EMensagem.tipo_mensagem.PROBLEMA)
                        End If

                    Else
                        ' Exibir uma mensagem de erro caso nenhum item esteja selecionado na ComboBox
                        EMensagem.Msg("Selecione uma conta bancária para exclusão!", EMensagem.tipo_mensagem.AVISO)
                    End If

                End If

            End If

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub EditarContaBancaria(cliente As Clientes, endereco As EnderecosClientes, conta As Contas)

        Try

            ' Verificar se há um item selecionado na ComboBox
            If CmbNumeroConta.SelectedItem IsNot Nothing Then

                ' Recuperar o valor do item selecionado na ComboBox
                Dim conta_selecionada As String = CmbNumeroConta.SelectedItem.ToString()

                ' Obter a conta do cliente selecionado
                Dim sql_conta As New StringBuilder()

                sql_conta.Append("SELECT codigo_cliente FROM contas_bancarias ")
                sql_conta.Append("WHERE numero = '" & conta_selecionada & "'")

                Dim dt_conta As DataTable = _crud.ExecutaConsulta(sql_conta.ToString(), Tipo_Banco.Generico)

                ' Verifica se a conta foi encontrada
                If dt_conta.Rows.Count > 0 Then

                    Dim codigoCliente As String = dt_conta.Rows(0)("codigo_cliente").ToString()

                    ' Verifica se o cliente existe antes de atualizar
                    Dim sql_cliente As New StringBuilder()

                    sql_cliente.Append("SELECT codigo_cliente FROM clientes ")
                    sql_cliente.Append("WHERE codigo_cliente = '" & codigoCliente & "'")

                    Dim dt_cliente As DataTable = _crud.ExecutaConsulta(sql_cliente.ToString(), Tipo_Banco.Generico)

                    ' Obter o código do endereço do cliente
                    Dim sql_endereco As New StringBuilder()

                    sql_endereco.Append("SELECT codigo_endereco FROM enderecos_clientes ")
                    sql_endereco.Append("WHERE codigo_cliente = '" & codigoCliente & "'")

                    Dim dt_endereco As DataTable = _crud.ExecutaConsulta(sql_endereco.ToString(), Tipo_Banco.Generico)

                    ' Verifica se o endereço foi encontrado
                    If dt_endereco.Rows.Count > 0 Then

                        ' Verifica se o cliente encontrado corresponde ao cliente passado
                        If dt_cliente.Rows.Count > 0 AndAlso dt_conta.Rows(0)("codigo_cliente").ToString() = cliente.CodigoCliente AndAlso
                                                             dt_endereco.Rows(0)("codigo_cliente").ToString() = cliente.CodigoCliente Then

                            ' Se todas as validações passaram, realiza os updates
                            Dim sql_update_conta As New StringBuilder()

                            sql_update_conta.Append("UPDATE contas_bancarias SET ")
                            sql_update_conta.Append("tipo = '" & conta.TipoConta & "', ")
                            sql_update_conta.Append("agencia = '" & conta.Agencia & "' ")
                            sql_update_conta.Append("WHERE numero = '" & conta_selecionada & "'")

                            _crud.ExecutaComando(sql_update_conta.ToString(), Tipo_Banco.Generico)

                            Dim sql_update_cliente As New StringBuilder()

                            sql_update_cliente.Append("UPDATE clientes SET ")
                            sql_update_cliente.Append("nome = '" & cliente.Nome & "', ")
                            sql_update_cliente.Append("email = '" & cliente.Email & "', ")
                            sql_update_cliente.Append("telefone = '" & cliente.Telefone & "', ")
                            sql_update_cliente.Append("celular = '" & cliente.Celular & "', ")
                            sql_update_cliente.Append("foto = '" & cliente.Foto & "' ")
                            sql_update_cliente.Append("WHERE codigo_cliente = '" & codigoCliente & "'")

                            _crud.ExecutaComando(sql_update_cliente.ToString(), Tipo_Banco.Generico)

                            Dim sql_update_endereco As New StringBuilder()

                            sql_update_endereco.Append("UPDATE enderecos_clientes SET ")
                            sql_update_endereco.Append("cep = '" & endereco.Cep & "', ")
                            sql_update_endereco.Append("endereco = '" & endereco.Endereco & "', ")
                            sql_update_endereco.Append("numero = '" & endereco.Numero & "', ")
                            sql_update_endereco.Append("complemento = '" & endereco.Complemento & "', ")
                            sql_update_endereco.Append("referencia = '" & endereco.Referencia & "', ")
                            sql_update_endereco.Append("bairro = '" & endereco.Bairro & "', ")
                            sql_update_endereco.Append("cidade = '" & endereco.Cidade & "', ")
                            sql_update_endereco.Append("estado = '" & endereco.Estado & "' ")
                            sql_update_endereco.Append("WHERE codigo_endereco = '" & codigoCliente & "'")

                            _crud.ExecutaComando(sql_update_endereco.ToString(), Tipo_Banco.Generico)

                            ' Exibe mensagem de sucesso
                            EMensagem.Msg("Conta bancária editada com sucesso!", EMensagem.tipo_mensagem.INFORMACAO)

                        Else
                            EMensagem.Msg("Endereço do cliente não encontrado!", EMensagem.tipo_mensagem.AVISO)
                        End If

                    Else
                        EMensagem.Msg("Cliente não encontrado ou não registros não correspondem a conta bancária selecionada!", EMensagem.tipo_mensagem.AVISO)
                    End If

                Else
                    EMensagem.Msg("Conta bancária não encontrada!", EMensagem.tipo_mensagem.AVISO)
                End If

            End If

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub FrmCadastroConta_KeyPress(sender As Object, tecla As System.Windows.Forms.KeyPressEventArgs) Handles Me.KeyPress

        If tecla.KeyChar = Convert.ToChar(13) Then

            tecla.Handled = True
            System.Windows.Forms.SendKeys.Send("{TAB}")

        End If

    End Sub

    Public Function InserirConta()

        Try

            Dim cliente As Clientes = CarregarDadosCliente(_codigoReferencia)
            Dim endereco As EnderecosClientes = CarregarDadosEndereco(_codigoReferencia)
            Dim conta As Contas = CarregarDadosConta(_codigoReferencia)

            'conta.NumeroConta = _geraDados.NumeroContaBancaria.ToString

            Dim sql_cliente As New StringBuilder
            Dim sql_conta As New StringBuilder
            Dim sql_endereco As New StringBuilder

            'insert dados da conta do cliente
            sql_cliente.AppendFormat("INSERT INTO contabancaria.clientes (codigo_cliente, cpf_cnpj, nome, email, telefone, celular, foto, tipo_cliente, categoria) ")
            sql_cliente.AppendFormat("VALUES ('" & cliente.CodigoCliente & "' , '" & cliente.CpfCnpj & "', '" & cliente.Nome & "', '" & cliente.Email & "', ")
            sql_cliente.AppendFormat("'" & cliente.Telefone & "', '" & cliente.Celular & "', '" & cliente.Foto & "', '" & cliente.TipoCliente & "', 'categoria')")

            'insert conta bancaria do cliente
            sql_conta.AppendFormat("INSERT INTO contabancaria.contas_bancarias (codigo_cliente, codigo_conta, numero, tipo, agencia, saldo) ")
            sql_conta.AppendFormat("VALUES ('" & conta.CodigoConta & "' , '" & cliente.CodigoCliente & "', '" & _geraDados.NumeroContaBancaria.ToString() & "', '" & conta.TipoConta & "', '" & conta.Agencia & "', " & conta.Saldo & ")")

            'Insert endereço de cliente
            sql_endereco.AppendFormat("INSERT INTO contabancaria.enderecos_clientes (codigo_endereco, codigo_cliente, cep, endereco, numero, complemento, referencia, bairro, cidade, estado) ")
            sql_endereco.AppendLine("VALUES ('" & endereco.CodigoEndereco & "' , '" & cliente.CodigoCliente & "', '" & endereco.Cep & "', '" & endereco.Endereco & "', '" & endereco.Numero & "', '" & endereco.Complemento & "', ")
            sql_endereco.AppendLine("'" & endereco.Referencia & "', '" & endereco.Bairro & "', '" & endereco.Cidade & "', '" & endereco.Estado & "')")

            ' Executar os comandos SQL
            _crud.ExecutaComando(sql_cliente.ToString, Tipo_Banco.Generico)
            _crud.ExecutaComando(sql_conta.ToString, Tipo_Banco.Generico)
            _crud.ExecutaComando(sql_endereco.ToString, Tipo_Banco.Generico)

            Return True

            'Dim sql As New StringBuilder

            'sql.AppendFormat("INSERT INTO clientes (cpf_cnpj, nome, email, telefone, celular, foto, cep, endereco, numero, complemento, ")
            'sql.AppendFormat("referencia, bairro, cidade, estado, tipo_conta, tipo_cliente, agencia) ")

            'sql.AppendLine("VALUES ('" & conta.CpfCnpj & "', '" & conta.Nome & "', '" & conta.Email & "', '" & conta.Telefone & "', '" & conta.Celular & "', ")
            'sql.AppendLine("'" & conta.Foto & "', '" & conta.Cep & "', '" & conta.Endereco & "', '" & conta.Numero & "', '" & conta.Complemento & "', ")
            'sql.AppendLine("'" & conta.Referencia & "', '" & conta.Bairro & "', '" & conta.Cidade & "', '" & conta.Estado & "', '" & conta.TipoConta & "', ")
            'sql.AppendLine("'" & conta.TipoCliente & "', '" & conta.Agencia & "')")

            'sql.AppendFormat("VALUES ('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}',
            '                          '{15}', '{16}')",
            '                conta.CpfCnpj, conta.Nome, conta.Email, conta.Telefone, conta.Celular, conta.Foto, conta.Cep, conta.Endereco,
            '                conta.Numero, conta.Complemento, conta.Referencia, conta.Bairro, conta.Cidade, conta.Estado, conta.TipoConta,
            '                conta.TipoCliente, conta.Agencia)

            ' Construir os comandos SQL para inserir os dados nas tabelas
            'Dim sql_clientes As StringBuilder
            'sql_clientes.AppendFormat("INSERT INTO clientes (cpf_cnpj, nome, email, telefone, celular, foto, tipo_cliente, categoria) ")
            'sql_clientes.AppendFormat("VALUES ('" & conta.CpfCnpj & "', '" & conta.Nome & "', '" & conta.Email & "', '" & conta.Telefone & "', '" & conta.Celular & "', ")
            'sql_clientes.AppendFormat("'" & conta.Foto & "', '" & conta.TipoCliente & "', 'categoria_placeholder')") ' Substitua 'categoria_placeholder' conforme necessário

            'Dim sql_contas_bancarias As New StringBuilder
            'sql_contas_bancarias.AppendFormat("INSERT INTO contas_bancarias (numero, tipo, agencia, saldo) ")
            'sql_contas_bancarias.AppendLine("VALUES ('" & "3" & "', '" & conta.TipoConta & "', '" & conta.Agencia & conta.Saldo) ' Supondo saldo inicial 0.0

            'Dim sql_enderecos_clientes As New StringBuilder
            'sql_enderecos_clientes.AppendFormat("INSERT INTO enderecos_clientes (cep, endereco, numero, complemento, referencia, bairro, cidade, estado) ")
            'sql_enderecos_clientes.AppendLine("VALUES ('" & conta.Cep & "', '" & conta.Endereco & "', '" & conta.Numero & "', '" & conta.Complemento & "', ")
            'sql_enderecos_clientes.AppendLine("'" & conta.Referencia & "', '" & conta.Bairro & "', '" & conta.Cidade & "', '" & conta.Estado & "')")

            '' Executar os comandos SQL
            '_crud.ExecutaComando(sql_clientes.ToString, _tpBanco)
            '_crud.ExecutaComando(sql_contas_bancarias.ToString, _tpBanco)
            '_crud.ExecutaComando(sql_enderecos_clientes.ToString, _tpBanco)

            'Return _crud.ExecutaComando(sql.ToString, "")

        Catch ex As Exception
            Throw
        End Try

    End Function

    Private Sub FrmCadastroConta_Load(sender As Object, e As EventArgs) Handles Me.Load

        Try

            DadosConexaoGenerica = New eDadosConexao(Tipo_Banco.Generico)
            DadosConexaoGenerica.host = "127.0.0.1"
            DadosConexaoGenerica.nomeBanco = "contabancaria"

            CarregarContasBancarias()

        Catch ex As Exception
            Throw
        End Try

    End Sub

    Private Sub CarregarContasBancarias()

        Try

            Dim sql As String = "SELECT numero FROM contas_bancarias"
            Dim dt As DataTable = _crud.ExecutaConsulta(sql, Tipo_Banco.Generico)

            If dt.Rows.Count > 0 Then

                CmbNumeroConta.Items.Clear()

                For Each row As DataRow In dt.Rows
                    CmbNumeroConta.Items.Add(row("numero").ToString())
                Next

            End If

        Catch ex As Exception
            EMensagem.Msg("Erro ao carregar as contas bancárias: " & ex.Message, EMensagem.tipo_mensagem.PROBLEMA)
        End Try
    End Sub

End Class
