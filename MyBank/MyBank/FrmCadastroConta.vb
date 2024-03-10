Public Class FrmCadastroConta

    Private _geraDados As New LogicaContaBancaria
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

        End Try

        Return True

    End Function

    Private Sub CmdCadastrarConta_Click(sender As Object, e As EventArgs) Handles CmdCadastrarConta.Click

        Try

            If Consiste() = False Then
                Exit Sub
            End If

            Dim cliente As ContaBancaria = CarregarCliente()

            cliente.NumeroConta = _geraDados.NumeroContaBancaria.ToString
            LblNumeroConta.Text = cliente.NumeroConta

            Dim _listaClientes As New List(Of ContaBancaria)
            _listaClientes.Add(cliente)

            For Each conta As ContaBancaria In _listaClientes
                CmbNumeroConta.Items.Add(conta.NumeroConta.ToString())
                CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1
            Next

            LblNumeroConta.Enabled = True
            CmdSacar.Enabled = True
            CmdDepositar.Enabled = True
            CmdCadastrarConta.Text = If(CmbNumeroConta.Items.Count = 0, "&Gravar conta", "&Editar conta")

            EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " & LblNumeroConta.Text, EMensagemBase.tipo_mensagem.INFORMACAO)

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        End Try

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

            LimparCampos()
            CmbNumeroConta.Focus()
            CmdDepositar.Enabled = False
            CmdSacar.Enabled = False
            Dim caminhoDaImagemPadrao As String = "C:\Users\Edison\Pictures\perfil-de-usuario_128_128.png"

            PicFoto.Image = Image.FromFile(caminhoDaImagemPadrao)

            LblNumeroConta.Text = "Não Cadastrada"
            CmdCadastrarConta.Text = "&Gravar conta"

        Catch ex As Exception

            Dim num_erro As Integer = GravarErro(ex, Err.Number, My.Application.Info.AssemblyName)
            EMensagemErro.Msg(ex, MontaMensagemErro(num_erro))

        Finally

            Cursor = Cursors.Default

        End Try

    End Sub

    Private Sub LimparCampos()

        Dim limpar As New Metodos
        limpar.Limpar(Me.Controls, CmbNumeroConta)

    End Sub

    Private Function CarregarCliente() As ContaBancaria

        Dim cliente = New ContaBancaria

        'Variaves dados pessoais
        'cliente.NumeroConta = _dadosConta.NumeroContaBancaria
        cliente.CpfCnpj = TxtCpf.Text
        cliente.Proprietario = TxtNome.Text
        cliente.Email = TxtEmail.Text
        cliente.Telefone = TxtTelefone.Text
        cliente.Celular = TxtCelular.Text
        cliente.Foto = PicFoto.ImageLocation

        'Variaveis Endereço
        cliente.Cep = TxtCep.Text
        cliente.Endereco = TxtEndereco.Text
        cliente.Numero = TxtNumero.Text
        cliente.Complemento = TxtComplemento.Text
        cliente.Referencia = TxtReferencia.Text
        cliente.Bairro = TxtBairro.Text
        cliente.Cidade = TxtCidade.Text
        cliente.Estado = CmbEstado.Text

        'Variaveis dados da conta bancária
        cliente.TipoConta = CmbTipoConta.Text
        cliente.TipoCliente = CmbTipoCliente.Text
        cliente.Agencia = TxtAgencia.Text

        Return cliente

    End Function

    Private Sub CmbNumeroConta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbNumeroConta.SelectedIndexChanged

    End Sub
End Class
