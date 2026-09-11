<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCadastroConta
    Inherits EcleticaBox.EForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCadastroConta))
        Me.GrpContasBancarias = New System.Windows.Forms.GroupBox()
        Me.GrpDadosBancarios = New System.Windows.Forms.GroupBox()
        Me.TxtAgencia = New EcleticaBox.EBox()
        Me.ELabel14 = New EcleticaBox.ELabel()
        Me.CmbTipoCliente = New EcleticaBox.ECombo()
        Me.ELabel13 = New EcleticaBox.ELabel()
        Me.CmbTipoConta = New EcleticaBox.ECombo()
        Me.LblNumeroConta = New EcleticaBox.ELabel()
        Me.ELabel1 = New EcleticaBox.ELabel()
        Me.ELabel19 = New EcleticaBox.ELabel()
        Me.GrpEndereco = New System.Windows.Forms.GroupBox()
        Me.CmbEstado = New EcleticaBox.ECombo()
        Me.ELabel10 = New EcleticaBox.ELabel()
        Me.TxtCidade = New EcleticaBox.EBox()
        Me.ELabel9 = New EcleticaBox.ELabel()
        Me.TxtBairro = New EcleticaBox.EBox()
        Me.ELabel8 = New EcleticaBox.ELabel()
        Me.TxtReferencia = New EcleticaBox.EBox()
        Me.ELabel7 = New EcleticaBox.ELabel()
        Me.TxtComplemento = New EcleticaBox.EBox()
        Me.ELabel6 = New EcleticaBox.ELabel()
        Me.TxtNumero = New EcleticaBox.EBox()
        Me.ELabel4 = New EcleticaBox.ELabel()
        Me.TxtCep = New EcleticaBox.EBox()
        Me.TxtEndereco = New EcleticaBox.EBox()
        Me.ELabel5 = New EcleticaBox.ELabel()
        Me.LblLogradouro = New EcleticaBox.ELabel()
        Me.GrpDadosPessoais = New System.Windows.Forms.GroupBox()
        Me.TxtCelular = New EcleticaBox.EBox()
        Me.ELabel12 = New EcleticaBox.ELabel()
        Me.LblCpf = New EcleticaBox.ELabel()
        Me.LblCNPJ = New EcleticaBox.ELabel()
        Me.OptCnpj = New EcleticaBox.ERadioButton(Me.components)
        Me.TxtTelefone = New EcleticaBox.EBox()
        Me.OptCpf = New EcleticaBox.ERadioButton(Me.components)
        Me.ELabel11 = New EcleticaBox.ELabel()
        Me.TxtEmail = New EcleticaBox.EBox()
        Me.ELabel3 = New EcleticaBox.ELabel()
        Me.GrpFoto = New System.Windows.Forms.GroupBox()
        Me.PicFoto = New System.Windows.Forms.PictureBox()
        Me.TxtNome = New EcleticaBox.EBox()
        Me.TxtCpf = New EcleticaBox.EBox()
        Me.LblNome = New EcleticaBox.ELabel()
        Me.LblRazaoSocial = New EcleticaBox.ELabel()
        Me.CmbNumeroConta = New EcleticaBox.ECombo()
        Me.ELabel2 = New EcleticaBox.ELabel()
        Me.LstExtrato = New EcleticaBox.EListView()
        Me.Data = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Valor = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TipoTransacao = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Saldo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.GrpExtratoBancario = New System.Windows.Forms.GroupBox()
        Me.MenuBotoes = New EcleticaBox.EMenustrip()
        Me.CmdNovoCadastro = New EcleticaBox.EToolStripButton()
        Me.CmdCadastrarConta = New EcleticaBox.EToolStripButton()
        Me.CmdExcluirCadastro = New EcleticaBox.EToolStripButton()
        Me.CmdDepositar = New EcleticaBox.EToolStripButton()
        Me.CmdSacar = New EcleticaBox.EToolStripButton()
        Me.CmdImprimir = New EcleticaBox.EToolStripButton()
        Me.CmdSair = New EcleticaBox.EToolStripButton()
        Me.GrpContasBancarias.SuspendLayout()
        Me.GrpDadosBancarios.SuspendLayout()
        Me.GrpEndereco.SuspendLayout()
        Me.GrpDadosPessoais.SuspendLayout()
        Me.GrpFoto.SuspendLayout()
        CType(Me.PicFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrpExtratoBancario.SuspendLayout()
        Me.MenuBotoes.SuspendLayout()
        Me.SuspendLayout()
        '
        'GrpContasBancarias
        '
        Me.GrpContasBancarias.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.GrpContasBancarias.Controls.Add(Me.GrpDadosBancarios)
        Me.GrpContasBancarias.Controls.Add(Me.GrpEndereco)
        Me.GrpContasBancarias.Controls.Add(Me.GrpDadosPessoais)
        Me.GrpContasBancarias.Controls.Add(Me.CmbNumeroConta)
        Me.GrpContasBancarias.Controls.Add(Me.ELabel2)
        Me.GrpContasBancarias.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrpContasBancarias.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpContasBancarias.Location = New System.Drawing.Point(14, 26)
        Me.GrpContasBancarias.Name = "GrpContasBancarias"
        Me.GrpContasBancarias.Padding = New System.Windows.Forms.Padding(5)
        Me.GrpContasBancarias.Size = New System.Drawing.Size(958, 628)
        Me.GrpContasBancarias.TabIndex = 1
        Me.GrpContasBancarias.TabStop = False
        Me.GrpContasBancarias.Text = "Cadastro de contas bancárias"
        '
        'GrpDadosBancarios
        '
        Me.GrpDadosBancarios.Controls.Add(Me.TxtAgencia)
        Me.GrpDadosBancarios.Controls.Add(Me.ELabel14)
        Me.GrpDadosBancarios.Controls.Add(Me.CmbTipoCliente)
        Me.GrpDadosBancarios.Controls.Add(Me.ELabel13)
        Me.GrpDadosBancarios.Controls.Add(Me.CmbTipoConta)
        Me.GrpDadosBancarios.Controls.Add(Me.LblNumeroConta)
        Me.GrpDadosBancarios.Controls.Add(Me.ELabel1)
        Me.GrpDadosBancarios.Controls.Add(Me.ELabel19)
        Me.GrpDadosBancarios.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrpDadosBancarios.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpDadosBancarios.Location = New System.Drawing.Point(15, 72)
        Me.GrpDadosBancarios.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.GrpDadosBancarios.Name = "GrpDadosBancarios"
        Me.GrpDadosBancarios.Size = New System.Drawing.Size(928, 116)
        Me.GrpDadosBancarios.TabIndex = 1
        Me.GrpDadosBancarios.TabStop = False
        Me.GrpDadosBancarios.Text = "Dados bancários"
        '
        'TxtAgencia
        '
        Me.TxtAgencia.BackColor = System.Drawing.SystemColors.Window
        Me.TxtAgencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtAgencia.CaractereInput = EcleticaBox.EBox.TDados.Numeros
        Me.TxtAgencia.CaracteresPermitidos = Nothing
        Me.TxtAgencia.CasasDecimais = CType(2, Byte)
        Me.TxtAgencia.Coluna = Nothing
        Me.TxtAgencia.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtAgencia.ForeColor = System.Drawing.Color.Black
        Me.TxtAgencia.FormatacaoObrigatoria = True
        Me.TxtAgencia.Location = New System.Drawing.Point(636, 75)
        Me.TxtAgencia.MaxLength = 4
        Me.TxtAgencia.Name = "TxtAgencia"
        Me.TxtAgencia.NomeAmigavel = "Agência"
        Me.TxtAgencia.Obrigatorio = False
        Me.TxtAgencia.PermitirCopiarColar = False
        Me.TxtAgencia.PermitirZerosEsquerda = True
        Me.TxtAgencia.SelecaoNoClique = False
        Me.TxtAgencia.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtAgencia.Size = New System.Drawing.Size(167, 21)
        Me.TxtAgencia.TabIndex = 3
        Me.TxtAgencia.TecladoVirtual = False
        Me.TxtAgencia.TextoDica = Nothing
        Me.TxtAgencia.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtAgencia.TransformaMaiusculos = False
        '
        'ELabel14
        '
        Me.ELabel14.AutoSize = True
        Me.ELabel14.BackColor = System.Drawing.Color.Transparent
        Me.ELabel14.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel14.ForeColor = System.Drawing.Color.Black
        Me.ELabel14.Location = New System.Drawing.Point(575, 77)
        Me.ELabel14.Name = "ELabel14"
        Me.ELabel14.NomeAmigavel = Nothing
        Me.ELabel14.Obrigatorio = False
        Me.ELabel14.Size = New System.Drawing.Size(51, 15)
        Me.ELabel14.TabIndex = 0
        Me.ELabel14.Text = "Agência"
        Me.ELabel14.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'CmbTipoCliente
        '
        Me.CmbTipoCliente.BackColor = System.Drawing.Color.White
        Me.CmbTipoCliente.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres
        Me.CmbTipoCliente.Coluna = Nothing
        Me.CmbTipoCliente.DisplayMember = "Value"
        Me.CmbTipoCliente.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CmbTipoCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoCliente.ExibirBotaoRefresh = False
        Me.CmbTipoCliente.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.CmbTipoCliente.ForeColor = System.Drawing.Color.Black
        Me.CmbTipoCliente.FormattingEnabled = True
        Me.CmbTipoCliente.ItemHeight = 15
        Me.CmbTipoCliente.Items.AddRange(New Object() {"", "BRONZE", "PRATA", "OURO", "DIAMANTE"})
        Me.CmbTipoCliente.Location = New System.Drawing.Point(636, 34)
        Me.CmbTipoCliente.MaxLength = 50
        Me.CmbTipoCliente.Name = "CmbTipoCliente"
        Me.CmbTipoCliente.NomeAmigavel = "Tipo de cliente"
        Me.CmbTipoCliente.Obrigatorio = False
        Me.CmbTipoCliente.Size = New System.Drawing.Size(167, 21)
        Me.CmbTipoCliente.TabIndex = 2
        Me.CmbTipoCliente.ValueMember = "Key"
        '
        'ELabel13
        '
        Me.ELabel13.AutoSize = True
        Me.ELabel13.BackColor = System.Drawing.Color.Transparent
        Me.ELabel13.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel13.ForeColor = System.Drawing.Color.Black
        Me.ELabel13.Location = New System.Drawing.Point(539, 37)
        Me.ELabel13.Name = "ELabel13"
        Me.ELabel13.NomeAmigavel = Nothing
        Me.ELabel13.Obrigatorio = False
        Me.ELabel13.Size = New System.Drawing.Size(87, 15)
        Me.ELabel13.TabIndex = 0
        Me.ELabel13.Text = "Tipo de cliente"
        Me.ELabel13.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'CmbTipoConta
        '
        Me.CmbTipoConta.BackColor = System.Drawing.Color.White
        Me.CmbTipoConta.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres
        Me.CmbTipoConta.Coluna = Nothing
        Me.CmbTipoConta.DisplayMember = "Value"
        Me.CmbTipoConta.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CmbTipoConta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoConta.ExibirBotaoRefresh = False
        Me.CmbTipoConta.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.CmbTipoConta.ForeColor = System.Drawing.Color.Black
        Me.CmbTipoConta.FormattingEnabled = True
        Me.CmbTipoConta.ItemHeight = 15
        Me.CmbTipoConta.Items.AddRange(New Object() {"", "CORRENTE", "POUPANÇA"})
        Me.CmbTipoConta.Location = New System.Drawing.Point(141, 34)
        Me.CmbTipoConta.MaxLength = 50
        Me.CmbTipoConta.Name = "CmbTipoConta"
        Me.CmbTipoConta.NomeAmigavel = "Tipo de conta"
        Me.CmbTipoConta.Obrigatorio = False
        Me.CmbTipoConta.Size = New System.Drawing.Size(163, 21)
        Me.CmbTipoConta.TabIndex = 0
        Me.CmbTipoConta.ValueMember = "Key"
        '
        'LblNumeroConta
        '
        Me.LblNumeroConta.BackColor = System.Drawing.Color.White
        Me.LblNumeroConta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LblNumeroConta.Enabled = False
        Me.LblNumeroConta.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNumeroConta.ForeColor = System.Drawing.Color.Black
        Me.LblNumeroConta.Location = New System.Drawing.Point(141, 73)
        Me.LblNumeroConta.Name = "LblNumeroConta"
        Me.LblNumeroConta.NomeAmigavel = Nothing
        Me.LblNumeroConta.Obrigatorio = False
        Me.LblNumeroConta.Size = New System.Drawing.Size(163, 23)
        Me.LblNumeroConta.TabIndex = 1
        Me.LblNumeroConta.Text = "Não Cadastrada"
        Me.LblNumeroConta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ELabel1
        '
        Me.ELabel1.AutoSize = True
        Me.ELabel1.BackColor = System.Drawing.Color.Transparent
        Me.ELabel1.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel1.ForeColor = System.Drawing.Color.Black
        Me.ELabel1.Location = New System.Drawing.Point(61, 77)
        Me.ELabel1.Name = "ELabel1"
        Me.ELabel1.NomeAmigavel = Nothing
        Me.ELabel1.Obrigatorio = False
        Me.ELabel1.Size = New System.Drawing.Size(70, 15)
        Me.ELabel1.TabIndex = 0
        Me.ELabel1.Text = "Nº da conta"
        Me.ELabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'ELabel19
        '
        Me.ELabel19.AutoSize = True
        Me.ELabel19.BackColor = System.Drawing.Color.Transparent
        Me.ELabel19.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel19.ForeColor = System.Drawing.Color.Black
        Me.ELabel19.Location = New System.Drawing.Point(50, 37)
        Me.ELabel19.Name = "ELabel19"
        Me.ELabel19.NomeAmigavel = Nothing
        Me.ELabel19.Obrigatorio = False
        Me.ELabel19.Size = New System.Drawing.Size(81, 15)
        Me.ELabel19.TabIndex = 0
        Me.ELabel19.Text = "Tipo de conta"
        Me.ELabel19.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GrpEndereco
        '
        Me.GrpEndereco.Controls.Add(Me.CmbEstado)
        Me.GrpEndereco.Controls.Add(Me.ELabel10)
        Me.GrpEndereco.Controls.Add(Me.TxtCidade)
        Me.GrpEndereco.Controls.Add(Me.ELabel9)
        Me.GrpEndereco.Controls.Add(Me.TxtBairro)
        Me.GrpEndereco.Controls.Add(Me.ELabel8)
        Me.GrpEndereco.Controls.Add(Me.TxtReferencia)
        Me.GrpEndereco.Controls.Add(Me.ELabel7)
        Me.GrpEndereco.Controls.Add(Me.TxtComplemento)
        Me.GrpEndereco.Controls.Add(Me.ELabel6)
        Me.GrpEndereco.Controls.Add(Me.TxtNumero)
        Me.GrpEndereco.Controls.Add(Me.ELabel4)
        Me.GrpEndereco.Controls.Add(Me.TxtCep)
        Me.GrpEndereco.Controls.Add(Me.TxtEndereco)
        Me.GrpEndereco.Controls.Add(Me.ELabel5)
        Me.GrpEndereco.Controls.Add(Me.LblLogradouro)
        Me.GrpEndereco.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrpEndereco.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpEndereco.Location = New System.Drawing.Point(15, 413)
        Me.GrpEndereco.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.GrpEndereco.Name = "GrpEndereco"
        Me.GrpEndereco.Size = New System.Drawing.Size(928, 198)
        Me.GrpEndereco.TabIndex = 3
        Me.GrpEndereco.TabStop = False
        Me.GrpEndereco.Text = "Endereço"
        '
        'CmbEstado
        '
        Me.CmbEstado.BackColor = System.Drawing.Color.White
        Me.CmbEstado.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres
        Me.CmbEstado.Coluna = Nothing
        Me.CmbEstado.DisplayMember = "Value"
        Me.CmbEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbEstado.ExibirBotaoRefresh = False
        Me.CmbEstado.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.CmbEstado.ForeColor = System.Drawing.Color.Black
        Me.CmbEstado.FormattingEnabled = True
        Me.CmbEstado.ItemHeight = 15
        Me.CmbEstado.Items.AddRange(New Object() {"", "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MT", "MA", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"})
        Me.CmbEstado.Location = New System.Drawing.Point(636, 162)
        Me.CmbEstado.MaxLength = 2
        Me.CmbEstado.Name = "CmbEstado"
        Me.CmbEstado.NomeAmigavel = "Estado"
        Me.CmbEstado.Obrigatorio = True
        Me.CmbEstado.Size = New System.Drawing.Size(75, 21)
        Me.CmbEstado.TabIndex = 7
        Me.CmbEstado.ValueMember = "Key"
        '
        'ELabel10
        '
        Me.ELabel10.AutoSize = True
        Me.ELabel10.BackColor = System.Drawing.Color.Transparent
        Me.ELabel10.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel10.ForeColor = System.Drawing.Color.Black
        Me.ELabel10.Location = New System.Drawing.Point(580, 165)
        Me.ELabel10.Name = "ELabel10"
        Me.ELabel10.NomeAmigavel = Nothing
        Me.ELabel10.Obrigatorio = False
        Me.ELabel10.Size = New System.Drawing.Size(46, 15)
        Me.ELabel10.TabIndex = 0
        Me.ELabel10.Text = "Estado"
        Me.ELabel10.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtCidade
        '
        Me.TxtCidade.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtCidade.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtCidade.CaracteresPermitidos = Nothing
        Me.TxtCidade.CasasDecimais = CType(2, Byte)
        Me.TxtCidade.Coluna = Nothing
        Me.TxtCidade.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtCidade.ForeColor = System.Drawing.Color.Black
        Me.TxtCidade.FormatacaoObrigatoria = True
        Me.TxtCidade.Location = New System.Drawing.Point(636, 119)
        Me.TxtCidade.MaxLength = 50
        Me.TxtCidade.Name = "TxtCidade"
        Me.TxtCidade.NomeAmigavel = "Cidade"
        Me.TxtCidade.Obrigatorio = True
        Me.TxtCidade.PermitirCopiarColar = False
        Me.TxtCidade.PermitirZerosEsquerda = True
        Me.TxtCidade.SelecaoNoClique = False
        Me.TxtCidade.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtCidade.Size = New System.Drawing.Size(272, 21)
        Me.TxtCidade.TabIndex = 6
        Me.TxtCidade.TecladoVirtual = False
        Me.TxtCidade.TextoDica = Nothing
        Me.TxtCidade.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtCidade.TransformaMaiusculos = False
        '
        'ELabel9
        '
        Me.ELabel9.AutoSize = True
        Me.ELabel9.BackColor = System.Drawing.Color.Transparent
        Me.ELabel9.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel9.ForeColor = System.Drawing.Color.Black
        Me.ELabel9.Location = New System.Drawing.Point(579, 121)
        Me.ELabel9.Name = "ELabel9"
        Me.ELabel9.NomeAmigavel = Nothing
        Me.ELabel9.Obrigatorio = False
        Me.ELabel9.Size = New System.Drawing.Size(47, 15)
        Me.ELabel9.TabIndex = 0
        Me.ELabel9.Text = "Cidade"
        Me.ELabel9.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtBairro
        '
        Me.TxtBairro.BackColor = System.Drawing.SystemColors.Window
        Me.TxtBairro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtBairro.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtBairro.CaracteresPermitidos = Nothing
        Me.TxtBairro.CasasDecimais = CType(2, Byte)
        Me.TxtBairro.Coluna = Nothing
        Me.TxtBairro.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtBairro.ForeColor = System.Drawing.Color.Black
        Me.TxtBairro.FormatacaoObrigatoria = True
        Me.TxtBairro.Location = New System.Drawing.Point(636, 75)
        Me.TxtBairro.MaxLength = 50
        Me.TxtBairro.Name = "TxtBairro"
        Me.TxtBairro.NomeAmigavel = "Bairro"
        Me.TxtBairro.Obrigatorio = True
        Me.TxtBairro.PermitirCopiarColar = False
        Me.TxtBairro.PermitirZerosEsquerda = True
        Me.TxtBairro.SelecaoNoClique = False
        Me.TxtBairro.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtBairro.Size = New System.Drawing.Size(272, 21)
        Me.TxtBairro.TabIndex = 5
        Me.TxtBairro.TecladoVirtual = False
        Me.TxtBairro.TextoDica = Nothing
        Me.TxtBairro.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtBairro.TransformaMaiusculos = False
        '
        'ELabel8
        '
        Me.ELabel8.AutoSize = True
        Me.ELabel8.BackColor = System.Drawing.Color.Transparent
        Me.ELabel8.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel8.ForeColor = System.Drawing.Color.Black
        Me.ELabel8.Location = New System.Drawing.Point(586, 77)
        Me.ELabel8.Name = "ELabel8"
        Me.ELabel8.NomeAmigavel = Nothing
        Me.ELabel8.Obrigatorio = False
        Me.ELabel8.Size = New System.Drawing.Size(40, 15)
        Me.ELabel8.TabIndex = 0
        Me.ELabel8.Text = "Bairro"
        Me.ELabel8.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtReferencia
        '
        Me.TxtReferencia.BackColor = System.Drawing.SystemColors.Window
        Me.TxtReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtReferencia.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtReferencia.CaracteresPermitidos = Nothing
        Me.TxtReferencia.CasasDecimais = CType(2, Byte)
        Me.TxtReferencia.Coluna = Nothing
        Me.TxtReferencia.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtReferencia.ForeColor = System.Drawing.Color.Black
        Me.TxtReferencia.FormatacaoObrigatoria = True
        Me.TxtReferencia.Location = New System.Drawing.Point(141, 163)
        Me.TxtReferencia.MaxLength = 50
        Me.TxtReferencia.Name = "TxtReferencia"
        Me.TxtReferencia.NomeAmigavel = "Referência"
        Me.TxtReferencia.Obrigatorio = False
        Me.TxtReferencia.PermitirCopiarColar = False
        Me.TxtReferencia.PermitirZerosEsquerda = True
        Me.TxtReferencia.SelecaoNoClique = False
        Me.TxtReferencia.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtReferencia.Size = New System.Drawing.Size(401, 21)
        Me.TxtReferencia.TabIndex = 4
        Me.TxtReferencia.TecladoVirtual = False
        Me.TxtReferencia.TextoDica = Nothing
        Me.TxtReferencia.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtReferencia.TransformaMaiusculos = False
        '
        'ELabel7
        '
        Me.ELabel7.AutoSize = True
        Me.ELabel7.BackColor = System.Drawing.Color.Transparent
        Me.ELabel7.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel7.ForeColor = System.Drawing.Color.Black
        Me.ELabel7.Location = New System.Drawing.Point(64, 165)
        Me.ELabel7.Name = "ELabel7"
        Me.ELabel7.NomeAmigavel = Nothing
        Me.ELabel7.Obrigatorio = False
        Me.ELabel7.Size = New System.Drawing.Size(67, 15)
        Me.ELabel7.TabIndex = 0
        Me.ELabel7.Text = "Referência"
        Me.ELabel7.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtComplemento
        '
        Me.TxtComplemento.BackColor = System.Drawing.SystemColors.Window
        Me.TxtComplemento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtComplemento.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtComplemento.CaracteresPermitidos = Nothing
        Me.TxtComplemento.CasasDecimais = CType(2, Byte)
        Me.TxtComplemento.Coluna = Nothing
        Me.TxtComplemento.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtComplemento.ForeColor = System.Drawing.Color.Black
        Me.TxtComplemento.FormatacaoObrigatoria = True
        Me.TxtComplemento.Location = New System.Drawing.Point(335, 119)
        Me.TxtComplemento.MaxLength = 50
        Me.TxtComplemento.Name = "TxtComplemento"
        Me.TxtComplemento.NomeAmigavel = "Complemento"
        Me.TxtComplemento.Obrigatorio = False
        Me.TxtComplemento.PermitirCopiarColar = False
        Me.TxtComplemento.PermitirZerosEsquerda = True
        Me.TxtComplemento.SelecaoNoClique = False
        Me.TxtComplemento.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtComplemento.Size = New System.Drawing.Size(207, 21)
        Me.TxtComplemento.TabIndex = 3
        Me.TxtComplemento.TecladoVirtual = False
        Me.TxtComplemento.TextoDica = Nothing
        Me.TxtComplemento.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtComplemento.TransformaMaiusculos = False
        '
        'ELabel6
        '
        Me.ELabel6.AutoSize = True
        Me.ELabel6.BackColor = System.Drawing.Color.Transparent
        Me.ELabel6.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel6.ForeColor = System.Drawing.Color.Black
        Me.ELabel6.Location = New System.Drawing.Point(239, 121)
        Me.ELabel6.Name = "ELabel6"
        Me.ELabel6.NomeAmigavel = Nothing
        Me.ELabel6.Obrigatorio = False
        Me.ELabel6.Size = New System.Drawing.Size(86, 15)
        Me.ELabel6.TabIndex = 0
        Me.ELabel6.Text = "Complemento"
        Me.ELabel6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtNumero
        '
        Me.TxtNumero.BackColor = System.Drawing.SystemColors.Window
        Me.TxtNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtNumero.CaractereInput = EcleticaBox.EBox.TDados.Numeros
        Me.TxtNumero.CaracteresPermitidos = Nothing
        Me.TxtNumero.CasasDecimais = CType(2, Byte)
        Me.TxtNumero.Coluna = Nothing
        Me.TxtNumero.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtNumero.ForeColor = System.Drawing.Color.Black
        Me.TxtNumero.FormatacaoObrigatoria = True
        Me.TxtNumero.Location = New System.Drawing.Point(141, 119)
        Me.TxtNumero.MaxLength = 50
        Me.TxtNumero.Name = "TxtNumero"
        Me.TxtNumero.NomeAmigavel = "Número"
        Me.TxtNumero.Obrigatorio = True
        Me.TxtNumero.PermitirCopiarColar = False
        Me.TxtNumero.PermitirZerosEsquerda = True
        Me.TxtNumero.SelecaoNoClique = False
        Me.TxtNumero.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtNumero.Size = New System.Drawing.Size(77, 21)
        Me.TxtNumero.TabIndex = 2
        Me.TxtNumero.TecladoVirtual = False
        Me.TxtNumero.TextoDica = Nothing
        Me.TxtNumero.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtNumero.TransformaMaiusculos = False
        '
        'ELabel4
        '
        Me.ELabel4.AutoSize = True
        Me.ELabel4.BackColor = System.Drawing.Color.Transparent
        Me.ELabel4.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel4.ForeColor = System.Drawing.Color.Black
        Me.ELabel4.Location = New System.Drawing.Point(79, 121)
        Me.ELabel4.Name = "ELabel4"
        Me.ELabel4.NomeAmigavel = Nothing
        Me.ELabel4.Obrigatorio = False
        Me.ELabel4.Size = New System.Drawing.Size(52, 15)
        Me.ELabel4.TabIndex = 0
        Me.ELabel4.Text = "Número"
        Me.ELabel4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtCep
        '
        Me.TxtCep.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtCep.CaractereInput = EcleticaBox.EBox.TDados.Cep
        Me.TxtCep.CaracteresPermitidos = Nothing
        Me.TxtCep.CasasDecimais = CType(2, Byte)
        Me.TxtCep.Coluna = Nothing
        Me.TxtCep.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtCep.ForeColor = System.Drawing.Color.Black
        Me.TxtCep.FormatacaoObrigatoria = True
        Me.TxtCep.Location = New System.Drawing.Point(141, 35)
        Me.TxtCep.MaxLength = 9
        Me.TxtCep.Name = "TxtCep"
        Me.TxtCep.NomeAmigavel = "CEP"
        Me.TxtCep.Obrigatorio = True
        Me.TxtCep.PermitirCopiarColar = False
        Me.TxtCep.PermitirZerosEsquerda = True
        Me.TxtCep.SelecaoNoClique = False
        Me.TxtCep.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtCep.Size = New System.Drawing.Size(163, 21)
        Me.TxtCep.TabIndex = 0
        Me.TxtCep.TecladoVirtual = False
        Me.TxtCep.TextoDica = Nothing
        Me.TxtCep.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtCep.TransformaMaiusculos = False
        '
        'TxtEndereco
        '
        Me.TxtEndereco.BackColor = System.Drawing.SystemColors.Window
        Me.TxtEndereco.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtEndereco.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtEndereco.CaracteresPermitidos = Nothing
        Me.TxtEndereco.CasasDecimais = CType(2, Byte)
        Me.TxtEndereco.Coluna = Nothing
        Me.TxtEndereco.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtEndereco.ForeColor = System.Drawing.Color.Black
        Me.TxtEndereco.FormatacaoObrigatoria = True
        Me.TxtEndereco.Location = New System.Drawing.Point(141, 75)
        Me.TxtEndereco.MaxLength = 50
        Me.TxtEndereco.Name = "TxtEndereco"
        Me.TxtEndereco.NomeAmigavel = "Endereço"
        Me.TxtEndereco.Obrigatorio = True
        Me.TxtEndereco.PermitirCopiarColar = False
        Me.TxtEndereco.PermitirZerosEsquerda = True
        Me.TxtEndereco.SelecaoNoClique = False
        Me.TxtEndereco.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtEndereco.Size = New System.Drawing.Size(401, 21)
        Me.TxtEndereco.TabIndex = 1
        Me.TxtEndereco.TecladoVirtual = False
        Me.TxtEndereco.TextoDica = Nothing
        Me.TxtEndereco.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtEndereco.TransformaMaiusculos = False
        '
        'ELabel5
        '
        Me.ELabel5.AutoSize = True
        Me.ELabel5.BackColor = System.Drawing.Color.Transparent
        Me.ELabel5.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel5.ForeColor = System.Drawing.Color.Black
        Me.ELabel5.Location = New System.Drawing.Point(99, 37)
        Me.ELabel5.Name = "ELabel5"
        Me.ELabel5.NomeAmigavel = Nothing
        Me.ELabel5.Obrigatorio = False
        Me.ELabel5.Size = New System.Drawing.Size(32, 15)
        Me.ELabel5.TabIndex = 0
        Me.ELabel5.Text = "CEP"
        Me.ELabel5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblLogradouro
        '
        Me.LblLogradouro.AutoSize = True
        Me.LblLogradouro.BackColor = System.Drawing.Color.Transparent
        Me.LblLogradouro.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblLogradouro.ForeColor = System.Drawing.Color.Black
        Me.LblLogradouro.Location = New System.Drawing.Point(71, 77)
        Me.LblLogradouro.Name = "LblLogradouro"
        Me.LblLogradouro.NomeAmigavel = Nothing
        Me.LblLogradouro.Obrigatorio = False
        Me.LblLogradouro.Size = New System.Drawing.Size(60, 15)
        Me.LblLogradouro.TabIndex = 0
        Me.LblLogradouro.Text = "Endereço"
        Me.LblLogradouro.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GrpDadosPessoais
        '
        Me.GrpDadosPessoais.Controls.Add(Me.TxtCelular)
        Me.GrpDadosPessoais.Controls.Add(Me.ELabel12)
        Me.GrpDadosPessoais.Controls.Add(Me.LblCpf)
        Me.GrpDadosPessoais.Controls.Add(Me.LblCNPJ)
        Me.GrpDadosPessoais.Controls.Add(Me.OptCnpj)
        Me.GrpDadosPessoais.Controls.Add(Me.TxtTelefone)
        Me.GrpDadosPessoais.Controls.Add(Me.OptCpf)
        Me.GrpDadosPessoais.Controls.Add(Me.ELabel11)
        Me.GrpDadosPessoais.Controls.Add(Me.TxtEmail)
        Me.GrpDadosPessoais.Controls.Add(Me.ELabel3)
        Me.GrpDadosPessoais.Controls.Add(Me.GrpFoto)
        Me.GrpDadosPessoais.Controls.Add(Me.TxtNome)
        Me.GrpDadosPessoais.Controls.Add(Me.TxtCpf)
        Me.GrpDadosPessoais.Controls.Add(Me.LblNome)
        Me.GrpDadosPessoais.Controls.Add(Me.LblRazaoSocial)
        Me.GrpDadosPessoais.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrpDadosPessoais.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpDadosPessoais.Location = New System.Drawing.Point(15, 198)
        Me.GrpDadosPessoais.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.GrpDadosPessoais.Name = "GrpDadosPessoais"
        Me.GrpDadosPessoais.Size = New System.Drawing.Size(928, 205)
        Me.GrpDadosPessoais.TabIndex = 2
        Me.GrpDadosPessoais.TabStop = False
        Me.GrpDadosPessoais.Text = "Dados pessoais"
        '
        'TxtCelular
        '
        Me.TxtCelular.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCelular.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtCelular.CaractereInput = EcleticaBox.EBox.TDados.NumerosUnsigned
        Me.TxtCelular.CaracteresPermitidos = Nothing
        Me.TxtCelular.CasasDecimais = CType(2, Byte)
        Me.TxtCelular.Coluna = Nothing
        Me.TxtCelular.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtCelular.ForeColor = System.Drawing.Color.Black
        Me.TxtCelular.FormatacaoObrigatoria = True
        Me.TxtCelular.Location = New System.Drawing.Point(379, 167)
        Me.TxtCelular.MaxLength = 11
        Me.TxtCelular.Name = "TxtCelular"
        Me.TxtCelular.NomeAmigavel = "Número de celular"
        Me.TxtCelular.Obrigatorio = True
        Me.TxtCelular.PermitirCopiarColar = False
        Me.TxtCelular.PermitirZerosEsquerda = True
        Me.TxtCelular.SelecaoNoClique = False
        Me.TxtCelular.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtCelular.Size = New System.Drawing.Size(163, 21)
        Me.TxtCelular.TabIndex = 5
        Me.TxtCelular.TecladoVirtual = False
        Me.TxtCelular.TextoDica = Nothing
        Me.TxtCelular.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtCelular.TransformaMaiusculos = False
        '
        'ELabel12
        '
        Me.ELabel12.AutoSize = True
        Me.ELabel12.BackColor = System.Drawing.Color.Transparent
        Me.ELabel12.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel12.ForeColor = System.Drawing.Color.Black
        Me.ELabel12.Location = New System.Drawing.Point(322, 169)
        Me.ELabel12.Name = "ELabel12"
        Me.ELabel12.NomeAmigavel = Nothing
        Me.ELabel12.Obrigatorio = False
        Me.ELabel12.Size = New System.Drawing.Size(47, 15)
        Me.ELabel12.TabIndex = 0
        Me.ELabel12.Text = "Celular"
        Me.ELabel12.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblCpf
        '
        Me.LblCpf.AutoSize = True
        Me.LblCpf.BackColor = System.Drawing.Color.Transparent
        Me.LblCpf.Enabled = False
        Me.LblCpf.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblCpf.ForeColor = System.Drawing.Color.Black
        Me.LblCpf.Location = New System.Drawing.Point(332, 37)
        Me.LblCpf.Name = "LblCpf"
        Me.LblCpf.NomeAmigavel = Nothing
        Me.LblCpf.Obrigatorio = False
        Me.LblCpf.Size = New System.Drawing.Size(31, 15)
        Me.LblCpf.TabIndex = 0
        Me.LblCpf.Text = "CPF"
        Me.LblCpf.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblCpf.Visible = False
        '
        'LblCNPJ
        '
        Me.LblCNPJ.AutoSize = True
        Me.LblCNPJ.BackColor = System.Drawing.Color.Transparent
        Me.LblCNPJ.Enabled = False
        Me.LblCNPJ.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblCNPJ.ForeColor = System.Drawing.Color.Black
        Me.LblCNPJ.Location = New System.Drawing.Point(324, 37)
        Me.LblCNPJ.Name = "LblCNPJ"
        Me.LblCNPJ.NomeAmigavel = Nothing
        Me.LblCNPJ.Obrigatorio = False
        Me.LblCNPJ.Size = New System.Drawing.Size(39, 15)
        Me.LblCNPJ.TabIndex = 0
        Me.LblCNPJ.Text = "CNPJ"
        Me.LblCNPJ.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblCNPJ.Visible = False
        '
        'OptCnpj
        '
        Me.OptCnpj.AutoSize = True
        Me.OptCnpj.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OptCnpj.ForeColor = System.Drawing.Color.Black
        Me.OptCnpj.ImagemCheckOff = CType(resources.GetObject("OptCnpj.ImagemCheckOff"), System.Drawing.Image)
        Me.OptCnpj.ImagemCheckOn = CType(resources.GetObject("OptCnpj.ImagemCheckOn"), System.Drawing.Image)
        Me.OptCnpj.Location = New System.Drawing.Point(71, 34)
        Me.OptCnpj.Name = "OptCnpj"
        Me.OptCnpj.Size = New System.Drawing.Size(57, 20)
        Me.OptCnpj.TabIndex = 1
        Me.OptCnpj.Text = "CNPJ"
        Me.OptCnpj.UseVisualStyleBackColor = True
        '
        'TxtTelefone
        '
        Me.TxtTelefone.BackColor = System.Drawing.SystemColors.Window
        Me.TxtTelefone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtTelefone.CaractereInput = EcleticaBox.EBox.TDados.NumerosUnsigned
        Me.TxtTelefone.CaracteresPermitidos = Nothing
        Me.TxtTelefone.CasasDecimais = CType(2, Byte)
        Me.TxtTelefone.Coluna = Nothing
        Me.TxtTelefone.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtTelefone.ForeColor = System.Drawing.Color.Black
        Me.TxtTelefone.FormatacaoObrigatoria = True
        Me.TxtTelefone.Location = New System.Drawing.Point(141, 167)
        Me.TxtTelefone.MaxLength = 10
        Me.TxtTelefone.Name = "TxtTelefone"
        Me.TxtTelefone.NomeAmigavel = "Número de telefone"
        Me.TxtTelefone.Obrigatorio = False
        Me.TxtTelefone.PermitirCopiarColar = False
        Me.TxtTelefone.PermitirZerosEsquerda = True
        Me.TxtTelefone.SelecaoNoClique = False
        Me.TxtTelefone.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtTelefone.Size = New System.Drawing.Size(163, 21)
        Me.TxtTelefone.TabIndex = 4
        Me.TxtTelefone.TecladoVirtual = False
        Me.TxtTelefone.TextoDica = Nothing
        Me.TxtTelefone.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtTelefone.TransformaMaiusculos = False
        '
        'OptCpf
        '
        Me.OptCpf.AutoSize = True
        Me.OptCpf.Checked = True
        Me.OptCpf.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.OptCpf.ForeColor = System.Drawing.Color.Black
        Me.OptCpf.ImagemCheckOff = CType(resources.GetObject("OptCpf.ImagemCheckOff"), System.Drawing.Image)
        Me.OptCpf.ImagemCheckOn = CType(resources.GetObject("OptCpf.ImagemCheckOn"), System.Drawing.Image)
        Me.OptCpf.Location = New System.Drawing.Point(14, 34)
        Me.OptCpf.Name = "OptCpf"
        Me.OptCpf.Size = New System.Drawing.Size(49, 20)
        Me.OptCpf.TabIndex = 0
        Me.OptCpf.TabStop = True
        Me.OptCpf.Text = "CPF"
        Me.OptCpf.UseVisualStyleBackColor = True
        '
        'ELabel11
        '
        Me.ELabel11.AutoSize = True
        Me.ELabel11.BackColor = System.Drawing.Color.Transparent
        Me.ELabel11.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel11.ForeColor = System.Drawing.Color.Black
        Me.ELabel11.Location = New System.Drawing.Point(77, 169)
        Me.ELabel11.Name = "ELabel11"
        Me.ELabel11.NomeAmigavel = Nothing
        Me.ELabel11.Obrigatorio = False
        Me.ELabel11.Size = New System.Drawing.Size(54, 15)
        Me.ELabel11.TabIndex = 0
        Me.ELabel11.Text = "Telefone"
        Me.ELabel11.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtEmail
        '
        Me.TxtEmail.BackColor = System.Drawing.SystemColors.Window
        Me.TxtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtEmail.CaractereInput = EcleticaBox.EBox.TDados.Email
        Me.TxtEmail.CaracteresPermitidos = Nothing
        Me.TxtEmail.CasasDecimais = CType(2, Byte)
        Me.TxtEmail.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower
        Me.TxtEmail.Coluna = Nothing
        Me.TxtEmail.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtEmail.ForeColor = System.Drawing.Color.Black
        Me.TxtEmail.FormatacaoObrigatoria = True
        Me.TxtEmail.Location = New System.Drawing.Point(141, 127)
        Me.TxtEmail.MaxLength = 50
        Me.TxtEmail.Name = "TxtEmail"
        Me.TxtEmail.NomeAmigavel = "E-mail"
        Me.TxtEmail.Obrigatorio = True
        Me.TxtEmail.PermitirCopiarColar = False
        Me.TxtEmail.PermitirZerosEsquerda = True
        Me.TxtEmail.SelecaoNoClique = False
        Me.TxtEmail.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtEmail.Size = New System.Drawing.Size(163, 21)
        Me.TxtEmail.TabIndex = 3
        Me.TxtEmail.TecladoVirtual = False
        Me.TxtEmail.TextoDica = Nothing
        Me.TxtEmail.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtEmail.TransformaMaiusculos = False
        '
        'ELabel3
        '
        Me.ELabel3.AutoSize = True
        Me.ELabel3.BackColor = System.Drawing.Color.Transparent
        Me.ELabel3.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel3.ForeColor = System.Drawing.Color.Black
        Me.ELabel3.Location = New System.Drawing.Point(88, 129)
        Me.ELabel3.Name = "ELabel3"
        Me.ELabel3.NomeAmigavel = Nothing
        Me.ELabel3.Obrigatorio = False
        Me.ELabel3.Size = New System.Drawing.Size(43, 15)
        Me.ELabel3.TabIndex = 0
        Me.ELabel3.Text = "E-mail"
        Me.ELabel3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GrpFoto
        '
        Me.GrpFoto.Controls.Add(Me.PicFoto)
        Me.GrpFoto.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.GrpFoto.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpFoto.Location = New System.Drawing.Point(636, 0)
        Me.GrpFoto.Name = "GrpFoto"
        Me.GrpFoto.Size = New System.Drawing.Size(168, 205)
        Me.GrpFoto.TabIndex = 6
        Me.GrpFoto.TabStop = False
        Me.GrpFoto.Text = "Foto"
        '
        'PicFoto
        '
        Me.PicFoto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PicFoto.Image = Global.MyBank.My.Resources.Resources.perfil_de_usuario_128_128
        Me.PicFoto.Location = New System.Drawing.Point(20, 20)
        Me.PicFoto.Name = "PicFoto"
        Me.PicFoto.Size = New System.Drawing.Size(130, 172)
        Me.PicFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage
        Me.PicFoto.TabIndex = 0
        Me.PicFoto.TabStop = False
        '
        'TxtNome
        '
        Me.TxtNome.BackColor = System.Drawing.SystemColors.Window
        Me.TxtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtNome.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtNome.CaracteresPermitidos = Nothing
        Me.TxtNome.CasasDecimais = CType(2, Byte)
        Me.TxtNome.Coluna = Nothing
        Me.TxtNome.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtNome.ForeColor = System.Drawing.Color.Black
        Me.TxtNome.FormatacaoObrigatoria = True
        Me.TxtNome.Location = New System.Drawing.Point(141, 83)
        Me.TxtNome.MaxLength = 50
        Me.TxtNome.Name = "TxtNome"
        Me.TxtNome.NomeAmigavel = "Nome / Razão Social"
        Me.TxtNome.Obrigatorio = True
        Me.TxtNome.PermitirCopiarColar = False
        Me.TxtNome.PermitirZerosEsquerda = True
        Me.TxtNome.SelecaoNoClique = False
        Me.TxtNome.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtNome.Size = New System.Drawing.Size(401, 21)
        Me.TxtNome.TabIndex = 2
        Me.TxtNome.TecladoVirtual = False
        Me.TxtNome.TextoDica = Nothing
        Me.TxtNome.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtNome.TransformaMaiusculos = False
        '
        'TxtCpf
        '
        Me.TxtCpf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtCpf.CaractereInput = EcleticaBox.EBox.TDados.Cpf
        Me.TxtCpf.CaracteresPermitidos = Nothing
        Me.TxtCpf.CasasDecimais = CType(2, Byte)
        Me.TxtCpf.Coluna = Nothing
        Me.TxtCpf.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtCpf.ForeColor = System.Drawing.Color.Black
        Me.TxtCpf.FormatacaoObrigatoria = True
        Me.TxtCpf.Location = New System.Drawing.Point(141, 35)
        Me.TxtCpf.MaxLength = 18
        Me.TxtCpf.Name = "TxtCpf"
        Me.TxtCpf.NomeAmigavel = "CPF / CNPJ"
        Me.TxtCpf.Obrigatorio = True
        Me.TxtCpf.PermitirCopiarColar = False
        Me.TxtCpf.PermitirZerosEsquerda = True
        Me.TxtCpf.SelecaoNoClique = False
        Me.TxtCpf.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtCpf.Size = New System.Drawing.Size(163, 21)
        Me.TxtCpf.TabIndex = 1
        Me.TxtCpf.TecladoVirtual = False
        Me.TxtCpf.TextoDica = Nothing
        Me.TxtCpf.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtCpf.TransformaMaiusculos = False
        '
        'LblNome
        '
        Me.LblNome.AutoSize = True
        Me.LblNome.BackColor = System.Drawing.Color.Transparent
        Me.LblNome.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblNome.ForeColor = System.Drawing.Color.Black
        Me.LblNome.Location = New System.Drawing.Point(90, 85)
        Me.LblNome.Name = "LblNome"
        Me.LblNome.NomeAmigavel = Nothing
        Me.LblNome.Obrigatorio = False
        Me.LblNome.Size = New System.Drawing.Size(41, 15)
        Me.LblNome.TabIndex = 0
        Me.LblNome.Text = "Nome"
        Me.LblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblRazaoSocial
        '
        Me.LblRazaoSocial.AutoSize = True
        Me.LblRazaoSocial.BackColor = System.Drawing.Color.Transparent
        Me.LblRazaoSocial.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblRazaoSocial.ForeColor = System.Drawing.Color.Black
        Me.LblRazaoSocial.Location = New System.Drawing.Point(53, 85)
        Me.LblRazaoSocial.Name = "LblRazaoSocial"
        Me.LblRazaoSocial.NomeAmigavel = Nothing
        Me.LblRazaoSocial.Obrigatorio = False
        Me.LblRazaoSocial.Size = New System.Drawing.Size(78, 15)
        Me.LblRazaoSocial.TabIndex = 0
        Me.LblRazaoSocial.Text = "Razão social"
        Me.LblRazaoSocial.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRazaoSocial.Visible = False
        '
        'CmbNumeroConta
        '
        Me.CmbNumeroConta.BackColor = System.Drawing.Color.White
        Me.CmbNumeroConta.CaractereInput = EcleticaBox.ECombo.TDados.Numeros
        Me.CmbNumeroConta.Coluna = Nothing
        Me.CmbNumeroConta.DisplayMember = "Value"
        Me.CmbNumeroConta.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.CmbNumeroConta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbNumeroConta.ExibirBotaoRefresh = True
        Me.CmbNumeroConta.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.CmbNumeroConta.ForeColor = System.Drawing.Color.Black
        Me.CmbNumeroConta.FormattingEnabled = True
        Me.CmbNumeroConta.ItemHeight = 15
        Me.CmbNumeroConta.Location = New System.Drawing.Point(156, 36)
        Me.CmbNumeroConta.MaxLength = 9
        Me.CmbNumeroConta.Name = "CmbNumeroConta"
        Me.CmbNumeroConta.NomeAmigavel = "Número da conta bancária"
        Me.CmbNumeroConta.Obrigatorio = False
        Me.CmbNumeroConta.Size = New System.Drawing.Size(163, 21)
        Me.CmbNumeroConta.TabIndex = 0
        Me.CmbNumeroConta.ValueMember = "Key"
        '
        'ELabel2
        '
        Me.ELabel2.AutoSize = True
        Me.ELabel2.BackColor = System.Drawing.Color.Transparent
        Me.ELabel2.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel2.ForeColor = System.Drawing.Color.Black
        Me.ELabel2.Location = New System.Drawing.Point(55, 39)
        Me.ELabel2.Name = "ELabel2"
        Me.ELabel2.NomeAmigavel = Nothing
        Me.ELabel2.Obrigatorio = False
        Me.ELabel2.Size = New System.Drawing.Size(91, 15)
        Me.ELabel2.TabIndex = 0
        Me.ELabel2.Text = "Conta bancária"
        Me.ELabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LstExtrato
        '
        Me.LstExtrato.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LstExtrato.BackColor = System.Drawing.Color.White
        Me.LstExtrato.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.Data, Me.Valor, Me.TipoTransacao, Me.Saldo})
        Me.LstExtrato.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.LstExtrato.EspacamentoLinha = CType(0, Byte)
        Me.LstExtrato.EspacamentoScrollbar = CType(20, Byte)
        Me.LstExtrato.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LstExtrato.ForeColor = System.Drawing.Color.DimGray
        Me.LstExtrato.FullRowSelect = True
        Me.LstExtrato.HideSelection = False
        Me.LstExtrato.Location = New System.Drawing.Point(14, 39)
        Me.LstExtrato.Margin = New System.Windows.Forms.Padding(3, 10, 3, 3)
        Me.LstExtrato.Name = "LstExtrato"
        Me.LstExtrato.NomeAmigavel = Nothing
        Me.LstExtrato.Obrigatorio = False
        Me.LstExtrato.OwnerDraw = True
        Me.LstExtrato.Size = New System.Drawing.Size(328, 566)
        Me.LstExtrato.TabIndex = 0
        Me.LstExtrato.TabStop = False
        Me.LstExtrato.UseCompatibleStateImageBehavior = False
        Me.LstExtrato.View = System.Windows.Forms.View.Details
        Me.LstExtrato.Zebrada = True
        '
        'Data
        '
        Me.Data.Tag = 22.56R
        Me.Data.Text = "Data"
        Me.Data.Width = 74
        '
        'Valor
        '
        Me.Valor.Tag = 23.48R
        Me.Valor.Text = "Valor"
        Me.Valor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Valor.Width = 77
        '
        'TipoTransacao
        '
        Me.TipoTransacao.Tag = 31.4R
        Me.TipoTransacao.Text = "TipoTransacao"
        Me.TipoTransacao.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TipoTransacao.Width = 103
        '
        'Saldo
        '
        Me.Saldo.Tag = 17.99R
        Me.Saldo.Text = "Observação"
        Me.Saldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Saldo.Width = 59
        '
        'GrpExtratoBancario
        '
        Me.GrpExtratoBancario.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GrpExtratoBancario.Controls.Add(Me.LstExtrato)
        Me.GrpExtratoBancario.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrpExtratoBancario.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpExtratoBancario.Location = New System.Drawing.Point(982, 26)
        Me.GrpExtratoBancario.Name = "GrpExtratoBancario"
        Me.GrpExtratoBancario.Padding = New System.Windows.Forms.Padding(5)
        Me.GrpExtratoBancario.Size = New System.Drawing.Size(356, 628)
        Me.GrpExtratoBancario.TabIndex = 0
        Me.GrpExtratoBancario.TabStop = False
        Me.GrpExtratoBancario.Text = "Extrato bancário"
        '
        'MenuBotoes
        '
        Me.MenuBotoes.AutoSize = False
        Me.MenuBotoes.CanOverflow = False
        Me.MenuBotoes.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.MenuBotoes.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CmdNovoCadastro, Me.CmdCadastrarConta, Me.CmdExcluirCadastro, Me.CmdDepositar, Me.CmdSacar, Me.CmdImprimir, Me.CmdSair})
        Me.MenuBotoes.ItensCentralizados = True
        Me.MenuBotoes.Location = New System.Drawing.Point(0, 672)
        Me.MenuBotoes.Name = "MenuBotoes"
        Me.MenuBotoes.Padding = New System.Windows.Forms.Padding(382, 0, 1, 0)
        Me.MenuBotoes.Size = New System.Drawing.Size(1350, 57)
        Me.MenuBotoes.Stretch = True
        Me.MenuBotoes.TabIndex = 2
        Me.MenuBotoes.TabStop = True
        Me.MenuBotoes.Text = "EMenustrip1"
        '
        'CmdNovoCadastro
        '
        Me.CmdNovoCadastro.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdNovoCadastro.ForeColor = System.Drawing.Color.Black
        Me.CmdNovoCadastro.Image = CType(resources.GetObject("CmdNovoCadastro.Image"), System.Drawing.Image)
        Me.CmdNovoCadastro.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdNovoCadastro.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdNovoCadastro.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdNovoCadastro.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdNovoCadastro.Name = "CmdNovoCadastro"
        Me.CmdNovoCadastro.Size = New System.Drawing.Size(82, 57)
        Me.CmdNovoCadastro.Text = "&Novo cadastro"
        Me.CmdNovoCadastro.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdNovoCadastro.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdNovoCadastro.ToolTipText = "Inicia novo cadastro de conta bancária"
        '
        'CmdCadastrarConta
        '
        Me.CmdCadastrarConta.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdCadastrarConta.ForeColor = System.Drawing.Color.Black
        Me.CmdCadastrarConta.Image = CType(resources.GetObject("CmdCadastrarConta.Image"), System.Drawing.Image)
        Me.CmdCadastrarConta.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdCadastrarConta.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdCadastrarConta.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdCadastrarConta.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdCadastrarConta.Name = "CmdCadastrarConta"
        Me.CmdCadastrarConta.Size = New System.Drawing.Size(75, 57)
        Me.CmdCadastrarConta.Text = "&Gravar conta"
        Me.CmdCadastrarConta.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdCadastrarConta.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdCadastrarConta.ToolTipText = "Grava as informações da conta bancária"
        '
        'CmdExcluirCadastro
        '
        Me.CmdExcluirCadastro.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdExcluirCadastro.ForeColor = System.Drawing.Color.Black
        Me.CmdExcluirCadastro.Image = CType(resources.GetObject("CmdExcluirCadastro.Image"), System.Drawing.Image)
        Me.CmdExcluirCadastro.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdExcluirCadastro.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdExcluirCadastro.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdExcluirCadastro.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdExcluirCadastro.Name = "CmdExcluirCadastro"
        Me.CmdExcluirCadastro.Size = New System.Drawing.Size(83, 57)
        Me.CmdExcluirCadastro.Text = "&Excluir registro"
        Me.CmdExcluirCadastro.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdExcluirCadastro.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdExcluirCadastro.ToolTipText = "Exclui um registro de conta bancária"
        '
        'CmdDepositar
        '
        Me.CmdDepositar.Enabled = False
        Me.CmdDepositar.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdDepositar.ForeColor = System.Drawing.Color.Black
        Me.CmdDepositar.Image = CType(resources.GetObject("CmdDepositar.Image"), System.Drawing.Image)
        Me.CmdDepositar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdDepositar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdDepositar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdDepositar.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdDepositar.Name = "CmdDepositar"
        Me.CmdDepositar.Size = New System.Drawing.Size(57, 57)
        Me.CmdDepositar.Text = "&Depositar"
        Me.CmdDepositar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdDepositar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdDepositar.ToolTipText = "Realiza operação de depósito"
        '
        'CmdSacar
        '
        Me.CmdSacar.AutoSize = False
        Me.CmdSacar.Enabled = False
        Me.CmdSacar.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdSacar.ForeColor = System.Drawing.Color.Black
        Me.CmdSacar.Image = CType(resources.GetObject("CmdSacar.Image"), System.Drawing.Image)
        Me.CmdSacar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdSacar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdSacar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdSacar.Margin = New System.Windows.Forms.Padding(3)
        Me.CmdSacar.Name = "CmdSacar"
        Me.CmdSacar.Size = New System.Drawing.Size(70, 60)
        Me.CmdSacar.Text = "&Sacar"
        Me.CmdSacar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdSacar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdSacar.ToolTipText = "Realiza operação de saque"
        '
        'CmdImprimir
        '
        Me.CmdImprimir.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdImprimir.ForeColor = System.Drawing.Color.Black
        Me.CmdImprimir.Image = CType(resources.GetObject("CmdImprimir.Image"), System.Drawing.Image)
        Me.CmdImprimir.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdImprimir.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdImprimir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdImprimir.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Size = New System.Drawing.Size(93, 57)
        Me.CmdImprimir.Text = "&Imprimir registros"
        Me.CmdImprimir.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdImprimir.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdImprimir.TipoBotao = EcleticaBox.EToolStripButton.TBotao.Imprimir
        Me.CmdImprimir.ToolTipText = "Exibe na tela o relatorio para poder ser impresso."
        '
        'CmdSair
        '
        Me.CmdSair.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdSair.ForeColor = System.Drawing.Color.Black
        Me.CmdSair.Image = CType(resources.GetObject("CmdSair.Image"), System.Drawing.Image)
        Me.CmdSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdSair.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdSair.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdSair.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdSair.Name = "CmdSair"
        Me.CmdSair.Size = New System.Drawing.Size(85, 57)
        Me.CmdSair.Text = "&Sair do sistema"
        Me.CmdSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdSair.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        '
        'FrmCadastroConta
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1350, 729)
        Me.ControlBox = False
        Me.Controls.Add(Me.MenuBotoes)
        Me.Controls.Add(Me.GrpContasBancarias)
        Me.Controls.Add(Me.GrpExtratoBancario)
        Me.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.KeyPreview = True
        Me.MinimizeBox = False
        Me.Name = "FrmCadastroConta"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Conta bancária"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.GrpContasBancarias.ResumeLayout(False)
        Me.GrpContasBancarias.PerformLayout()
        Me.GrpDadosBancarios.ResumeLayout(False)
        Me.GrpDadosBancarios.PerformLayout()
        Me.GrpEndereco.ResumeLayout(False)
        Me.GrpEndereco.PerformLayout()
        Me.GrpDadosPessoais.ResumeLayout(False)
        Me.GrpDadosPessoais.PerformLayout()
        Me.GrpFoto.ResumeLayout(False)
        CType(Me.PicFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrpExtratoBancario.ResumeLayout(False)
        Me.MenuBotoes.ResumeLayout(False)
        Me.MenuBotoes.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GrpContasBancarias As GroupBox
    Friend WithEvents LblNome As ELabel
    Friend WithEvents LblCpf As ELabel
    Friend WithEvents TxtNome As EBox
    Friend WithEvents TxtCpf As EBox
    Friend WithEvents GrpFoto As GroupBox
    Friend WithEvents OptCnpj As ERadioButton
    Friend WithEvents OptCpf As ERadioButton
    Friend WithEvents LstExtrato As EListView
    Friend WithEvents Data As ColumnHeader
    Friend WithEvents Valor As ColumnHeader
    Friend WithEvents TipoTransacao As ColumnHeader
    Friend WithEvents Saldo As ColumnHeader
    Friend WithEvents GrpDadosPessoais As GroupBox
    Friend WithEvents LblNumeroConta As ELabel
    Friend WithEvents ELabel1 As ELabel
    Friend WithEvents CmbNumeroConta As ECombo
    Friend WithEvents ELabel2 As ELabel
    Friend WithEvents LblRazaoSocial As ELabel
    Friend WithEvents LblCNPJ As ELabel
    Friend WithEvents GrpEndereco As GroupBox
    Friend WithEvents ELabel5 As ELabel
    Friend WithEvents LblLogradouro As ELabel
    Friend WithEvents TxtNumero As EBox
    Friend WithEvents ELabel4 As ELabel
    Friend WithEvents TxtCep As EBox
    Friend WithEvents TxtEmail As EBox
    Friend WithEvents ELabel3 As ELabel
    Friend WithEvents TxtReferencia As EBox
    Friend WithEvents ELabel7 As ELabel
    Friend WithEvents TxtComplemento As EBox
    Friend WithEvents ELabel6 As ELabel
    Friend WithEvents TxtEndereco As EBox
    Friend WithEvents ELabel10 As ELabel
    Friend WithEvents TxtCidade As EBox
    Friend WithEvents ELabel9 As ELabel
    Friend WithEvents TxtBairro As EBox
    Friend WithEvents ELabel8 As ELabel
    Friend WithEvents CmbEstado As ECombo
    Friend WithEvents TxtTelefone As EBox
    Friend WithEvents ELabel11 As ELabel
    Friend WithEvents TxtCelular As EBox
    Friend WithEvents ELabel12 As ELabel
    Friend WithEvents PicFoto As PictureBox
    Friend WithEvents GrpDadosBancarios As GroupBox
    Friend WithEvents ELabel19 As ELabel
    Friend WithEvents CmbTipoConta As ECombo
    Friend WithEvents CmbTipoCliente As ECombo
    Friend WithEvents ELabel13 As ELabel
    Friend WithEvents GrpExtratoBancario As GroupBox
    Friend WithEvents TxtAgencia As EBox
    Friend WithEvents ELabel14 As ELabel
    Friend WithEvents CmdExcluirCadastro As EToolStripButton
    Friend WithEvents CmdDepositar As EToolStripButton
    Friend WithEvents CmdSacar As EToolStripButton
    Friend WithEvents CmdImprimir As EToolStripButton
    Friend WithEvents CmdSair As EToolStripButton
    Friend WithEvents MenuBotoes As EMenustrip
    Friend WithEvents CmdNovoCadastro As EToolStripButton
    Friend WithEvents CmdCadastrarConta As EToolStripButton
End Class
