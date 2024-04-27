Public Class FrmCadastroConta

    Private _geraDados As LogicaContaBancaria
    Private _listaContas As New List(Of ContaBancaria)

    Private Function Consiste() As Boolean

        Try

            'Validações dos componentes

            Dim metodos As New Metodos
            Dim valida_campos As String = metodos.Valida_Controles(Me.Controls)

            If valida_campos <> "" Then

                EMensagem.Msg("Os seguintes campos não foram preenchidos: " & vbNewLine & valida_campos, EMensagemBase.tipo_mensagem.AVISO)
                Return False

            End If

            'Validações dados pessoais

            Dim validacao As New ValidacoesCadastrais()

            If OptCpf.Checked = True Then

                If validacao.ValidarCpf(TxtCpf.Text) = False Then

                    EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo cpf")
                    TxtCpf.Focus()
                    Return False

                End If

            End If

            If OptCnpj.Checked = True Then

                If validacao.ValidarCnpj(TxtCpf.Text) = False Then

                    EMensagem.Msg("Digite um ""CPF / CNPJ"" válido!", EMensagemBase.tipo_mensagem.AVISO, "Campo Cnpj")
                    TxtCpf.Focus()
                    Return False

                End If

            End If

            If validacao.ValidarNome(TxtNome.Text) = False Then

                EMensagem.Msg("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", EMensagemBase.tipo_mensagem.AVISO)
                TxtNome.Focus()
                Return False

            End If

            If validacao.ValidarNumeroTelefone(TxtCelular.Text) = False Then

                EMensagem.Msg("Informe um número de celular válido com (DDD) + 09 números!", EMensagemBase.tipo_mensagem.AVISO, "Campo celular")
                TxtCelular.Focus()
                Return False

            End If

            'Validações de endereço

            If validacao.ValidarCep(TxtCep.Text) = False Then

                EMensagem.Msg("Informe um número de CEP válido com 08 digítos!", EMensagemBase.tipo_mensagem.AVISO, "Campo cep")
                TxtCep.Focus()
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

            Dim contaBancaria As ContaBancaria = CarregarContaBancaria()

            If CmdCadastrarConta.Text = "&Gravar conta" Then

                If ValidarCadastroContaBancaria(contaBancaria.CpfCnpj) Then

                    EMensagem.Msg("CPF/CNPJ já cadstrado!" & vbCrLf & vbCrLf &
                                  "Cliente:" & contaBancaria.Nome & vbCrLf & vbCrLf &
                                  "CPF/CNPJ:" & contaBancaria.CpfCnpj & vbCrLf & vbCrLf &
                                  "Insira um novo CPF/CNPJ para continuar com o cadastro da nova conta bancária!", EMensagemBase.tipo_mensagem.AVISO, "Campo CPF")
                    TxtCpf.Focus()

                    Exit Sub

                End If

                _listaContas.Add(contaBancaria)
                CmbNumeroConta.Items.Clear()

                For Each conta As ContaBancaria In _listaContas

                    _geraDados = New LogicaContaBancaria
                    contaBancaria.NumeroConta = _geraDados.NumeroContaBancaria.ToString
                    LblNumeroConta.Text = contaBancaria.NumeroConta
                    CmbNumeroConta.Items.Add(conta.NumeroConta.ToString())
                    CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1

                Next

                LblNumeroConta.Enabled = True
                CmdSacar.Enabled = True
                CmdDepositar.Enabled = True
                CmdCadastrarConta.Text = If(CmbNumeroConta.Items.Count = 0, "&Gravar conta", "&Editar conta")

                EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " & LblNumeroConta.Text, EMensagemBase.tipo_mensagem.INFORMACAO)

                Cursor = Cursors.WaitCursor
                Threading.Thread.Sleep(1000)

            Else

                If CmdCadastrarConta.Text = "&Editar conta" Then
                    ' Desabilita o campo CPF para edição
                    TxtCpf.Enabled = False
                    ' Atualiza os dados da conta existente
                    EditarContaBancaria(contaBancaria)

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

        Dim frmSaque As New FrmSaque(_geraDados)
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

        Dim frmDeposito As New FrmDeposito(_geraDados)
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

                ' Carrega a imagem selecionada no PictureBox
                PicFoto.Image = Image.FromFile(caminhoDaImagem)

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

    Private Function CarregarContaBancaria() As ContaBancaria

        Dim conta = New ContaBancaria

        'Variaves dados pessoais
        'cliente.NumeroConta = _dadosConta.NumeroContaBancaria
        conta.CpfCnpj = TxtCpf.Text
        conta.Nome = TxtNome.Text
        conta.Email = TxtEmail.Text
        conta.Telefone = TxtTelefone.Text
        conta.Celular = TxtCelular.Text
        conta.Foto = PicFoto.ImageLocation

        'Variaveis Endereço
        conta.Cep = TxtCep.Text
        conta.Endereco = TxtEndereco.Text
        conta.Numero = TxtNumero.Text
        conta.Complemento = TxtComplemento.Text
        conta.Referencia = TxtReferencia.Text
        conta.Bairro = TxtBairro.Text
        conta.Cidade = TxtCidade.Text
        conta.Estado = CmbEstado.Text

        'Variaveis dados da conta bancária
        conta.TipoConta = CmbTipoConta.Text
        conta.TipoCliente = CmbTipoCliente.Text
        conta.Agencia = TxtAgencia.Text

        Return conta

    End Function

    Private Sub CmbNumeroConta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNumeroConta.SelectedIndexChanged

        ' Verifica se há um número de conta selecionado
        If CmbNumeroConta.SelectedItem IsNot Nothing Then
            ' Obtém o número de conta selecionado
            Dim numeroContaSelecionado As String = CmbNumeroConta.SelectedItem.ToString()

            ' Localiza a conta correspondente na lista de contas
            Dim contaSelecionada As ContaBancaria = _listaContas.FirstOrDefault(Function(conta) conta.NumeroConta = numeroContaSelecionado)

            ' Verifica se a conta foi encontrada
            If contaSelecionada IsNot Nothing Then
                ' Carrega as informações da conta nos campos relevantes do formulário

                CmdCadastrarConta.Text = "&Editar conta"
                LblNumeroConta.Text = CmbNumeroConta.SelectedItem.ToString()
                LblNumeroConta.Enabled = True
                CmdSacar.Enabled = True
                CmdDepositar.Enabled = True

                CmbTipoConta.Text = contaSelecionada.TipoConta
                CmbTipoCliente.Text = contaSelecionada.TipoCliente
                TxtAgencia.Text = contaSelecionada.Agencia
                TxtCpf.Text = contaSelecionada.CpfCnpj
                TxtCpf.Enabled = False
                TxtNome.Text = contaSelecionada.Nome
                TxtEmail.Text = contaSelecionada.Email
                TxtTelefone.Text = contaSelecionada.Telefone
                TxtCelular.Text = contaSelecionada.Celular
                PicFoto.Text = contaSelecionada.Foto
                TxtCep.Text = contaSelecionada.Cep
                TxtEndereco.Text = contaSelecionada.Endereco
                TxtNumero.Text = contaSelecionada.Numero
                TxtComplemento.Text = contaSelecionada.Complemento
                TxtReferencia.Text = contaSelecionada.Referencia
                TxtBairro.Text = contaSelecionada.Bairro
                TxtCidade.Text = contaSelecionada.Cidade
                CmbEstado.Text = contaSelecionada.Estado

            End If

        End If

    End Sub

    Private Function ValidarCadastroContaBancaria(cpf As String) As Boolean

        For Each conta As ContaBancaria In _listaContas

            If conta.CpfCnpj = cpf Then

                Return True ' CPF já existe

            End If

        Next

        Return False ' CPF não existe

    End Function

    Private Sub CadastrarNovaContaBancaria()

        LimparCampos()
        CmbNumeroConta.Focus()
        LblNumeroConta.Enabled = False
        TxtCpf.Enabled = True
        CmdDepositar.Enabled = False
        CmdSacar.Enabled = False
        'Dim caminhoDaImagemPadrao As String = "C:\Users\Edison\Pictures\perfil-de-usuario_128_128.png"
        'PicFoto.Image = Image.FromFile(caminhoDaImagemPadrao)

        Dim caminhoFotoPadrao As Image = My.Resources.perfil_de_usuario_128_128
        ' Definir a imagem padrão no controle de imagem
        PicFoto.Image = caminhoFotoPadrao

        LblNumeroConta.Text = "Não Cadastrada"
        CmdCadastrarConta.Text = "&Gravar conta"

    End Sub

    Private Sub CmdExcluirCadastro_Click(sender As Object, e As EventArgs) Handles CmdExcluirCadastro.Click

        ' Verificar se há um item selecionado na ComboBox
        If CmbNumeroConta.SelectedItem IsNot Nothing Then
            ' Recuperar o valor do item selecionado na ComboBox
            Dim numeroContaSelecionado As String = CmbNumeroConta.SelectedItem.ToString()
            ' Encontrar o registro correspondente na lista pelo número da conta
            Dim contaSelecionada As ContaBancaria = _listaContas.FirstOrDefault(Function(conta) conta.NumeroConta = numeroContaSelecionado)
            ' Remover o registro da lista, se encontrado
            If contaSelecionada IsNot Nothing Then
                _listaContas.Remove(contaSelecionada)
                ' Limpar a ComboBox
                CmbNumeroConta.Items.Clear()
                ' Recarregar os itens na ComboBox com a lista atualizada
                For Each conta As ContaBancaria In _listaContas
                    CmbNumeroConta.Items.Add(conta.NumeroConta)
                Next
                ' Limpar os campos de exibição do registro excluído, se necessário

                CadastrarNovaContaBancaria()

            End If

        Else
            ' Exibir uma mensagem de erro caso nenhum item esteja selecionado na ComboBox
            EMensagem.Msg("Selecione uma conta bancária para exclusão!", EMensagemBase.tipo_mensagem.AVISO)
        End If

    End Sub

    Private Sub EditarContaBancaria(cliente As ContaBancaria)

        If CmbNumeroConta.SelectedItem IsNot Nothing Then
            ' Obtém o número de conta selecionado
            Dim numeroContaSelecionado As String = CmbNumeroConta.SelectedItem.ToString()
            ' Encontra o cliente correspondente na lista pelo número da conta
            Dim contaExistente As ContaBancaria = _listaContas.FirstOrDefault(Function(conta) conta.NumeroConta = numeroContaSelecionado)
            ' Se encontrou a conta na lista
            If contaExistente IsNot Nothing Then
                ' Atualiza os dados do cliente na lista
                contaExistente.Nome = cliente.Nome
                contaExistente.Email = cliente.Email
                contaExistente.Telefone = cliente.Telefone
                contaExistente.Celular = cliente.Celular
                contaExistente.Foto = cliente.Foto
                contaExistente.Cep = cliente.Cep
                contaExistente.Endereco = cliente.Endereco
                contaExistente.Numero = cliente.Numero
                contaExistente.Complemento = cliente.Complemento
                contaExistente.Referencia = cliente.Referencia
                contaExistente.Bairro = cliente.Bairro
                contaExistente.Cidade = cliente.Cidade
                contaExistente.Estado = cliente.Estado
                contaExistente.TipoConta = cliente.TipoConta
                contaExistente.TipoCliente = cliente.TipoCliente
                contaExistente.Agencia = cliente.Agencia

                ' Exibe mensagem de sucesso
                EMensagem.Msg("Conta bancária editada com sucesso!", EMensagemBase.tipo_mensagem.INFORMACAO)
            End If

        End If

    End Sub

End Class
