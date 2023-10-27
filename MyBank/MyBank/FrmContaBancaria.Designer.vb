<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmContaBancaria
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmContaBancaria))
        Me.GrpNome = New System.Windows.Forms.GroupBox()
        Me.LstExtrato = New EcleticaBox.EListView()
        Me.Data = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Valor = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.TipoTransacao = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Saldo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ECombo1 = New EcleticaBox.ECombo()
        Me.LblNumeroConta = New EcleticaBox.ELabel()
        Me.TxtNome = New EcleticaBox.EBox()
        Me.GrpTipoBandeira = New System.Windows.Forms.GroupBox()
        Me.OptCnpj = New EcleticaBox.ERadioButton(Me.components)
        Me.OptCpf = New EcleticaBox.ERadioButton(Me.components)
        Me.ELabel1 = New EcleticaBox.ELabel()
        Me.TxtCpf = New EcleticaBox.EBox()
        Me.ELabel2 = New EcleticaBox.ELabel()
        Me.LblNome = New EcleticaBox.ELabel()
        Me.LblCpf = New EcleticaBox.ELabel()
        Me.LblRazaoSocial = New EcleticaBox.ELabel()
        Me.LblCNPJ = New EcleticaBox.ELabel()
        Me.CmdCadastrarConta = New EcleticaBox.EToolStripButton()
        Me.CmdDepositar = New EcleticaBox.EToolStripButton()
        Me.CmdSacar = New EcleticaBox.EToolStripButton()
        Me.MenuBotoes = New EcleticaBox.EMenustrip()
        Me.EToolStripButton1 = New EcleticaBox.EToolStripButton()
        Me.CmdSair = New EcleticaBox.EToolStripButton()
        Me.GrpNome.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GrpTipoBandeira.SuspendLayout()
        Me.MenuBotoes.SuspendLayout()
        Me.SuspendLayout()
        '
        'GrpNome
        '
        Me.GrpNome.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GrpNome.Controls.Add(Me.LstExtrato)
        Me.GrpNome.Controls.Add(Me.GroupBox1)
        Me.GrpNome.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GrpNome.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpNome.Location = New System.Drawing.Point(12, 12)
        Me.GrpNome.Name = "GrpNome"
        Me.GrpNome.Padding = New System.Windows.Forms.Padding(5)
        Me.GrpNome.Size = New System.Drawing.Size(972, 637)
        Me.GrpNome.TabIndex = 0
        Me.GrpNome.TabStop = False
        Me.GrpNome.Text = "Cadastro de contas bancárias"
        '
        'LstExtrato
        '
        Me.LstExtrato.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LstExtrato.BackColor = System.Drawing.Color.White
        Me.LstExtrato.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.Data, Me.Valor, Me.TipoTransacao, Me.Saldo})
        Me.LstExtrato.EspacamentoLinha = CType(0, Byte)
        Me.LstExtrato.EspacamentoScrollbar = CType(20, Byte)
        Me.LstExtrato.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LstExtrato.ForeColor = System.Drawing.Color.DimGray
        Me.LstExtrato.FullRowSelect = True
        Me.LstExtrato.HideSelection = False
        Me.LstExtrato.Location = New System.Drawing.Point(16, 219)
        Me.LstExtrato.Margin = New System.Windows.Forms.Padding(3, 10, 3, 3)
        Me.LstExtrato.Name = "LstExtrato"
        Me.LstExtrato.NomeAmigavel = Nothing
        Me.LstExtrato.Obrigatorio = False
        Me.LstExtrato.OwnerDraw = True
        Me.LstExtrato.Size = New System.Drawing.Size(938, 401)
        Me.LstExtrato.TabIndex = 0
        Me.LstExtrato.UseCompatibleStateImageBehavior = False
        Me.LstExtrato.View = System.Windows.Forms.View.Details
        Me.LstExtrato.Zebrada = True
        '
        'Data
        '
        Me.Data.Tag = 16.42R
        Me.Data.Text = "Data"
        Me.Data.Width = 154
        '
        'Valor
        '
        Me.Valor.Tag = 16.31R
        Me.Valor.Text = "Valor"
        Me.Valor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Valor.Width = 153
        '
        'TipoTransacao
        '
        Me.TipoTransacao.Tag = 47.97R
        Me.TipoTransacao.Text = "TipoTransacao"
        Me.TipoTransacao.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.TipoTransacao.Width = 450
        '
        'Saldo
        '
        Me.Saldo.Tag = 15.99R
        Me.Saldo.Text = "Saldo"
        Me.Saldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Saldo.Width = 150
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.ECombo1)
        Me.GroupBox1.Controls.Add(Me.LblNumeroConta)
        Me.GroupBox1.Controls.Add(Me.TxtNome)
        Me.GroupBox1.Controls.Add(Me.GrpTipoBandeira)
        Me.GroupBox1.Controls.Add(Me.ELabel1)
        Me.GroupBox1.Controls.Add(Me.TxtCpf)
        Me.GroupBox1.Controls.Add(Me.ELabel2)
        Me.GroupBox1.Controls.Add(Me.LblNome)
        Me.GroupBox1.Controls.Add(Me.LblCpf)
        Me.GroupBox1.Controls.Add(Me.LblRazaoSocial)
        Me.GroupBox1.Controls.Add(Me.LblCNPJ)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.SlateGray
        Me.GroupBox1.Location = New System.Drawing.Point(16, 37)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(3, 3, 3, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(938, 162)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Dados cadastrais"
        '
        'ECombo1
        '
        Me.ECombo1.BackColor = System.Drawing.Color.White
        Me.ECombo1.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres
        Me.ECombo1.Coluna = Nothing
        Me.ECombo1.DisplayMember = "Value"
        Me.ECombo1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ECombo1.ExibirBotaoRefresh = False
        Me.ECombo1.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ECombo1.ForeColor = System.Drawing.Color.Black
        Me.ECombo1.FormattingEnabled = True
        Me.ECombo1.ItemHeight = 15
        Me.ECombo1.Location = New System.Drawing.Point(156, 34)
        Me.ECombo1.MaxLength = 50
        Me.ECombo1.Name = "ECombo1"
        Me.ECombo1.NomeAmigavel = Nothing
        Me.ECombo1.Obrigatorio = False
        Me.ECombo1.Size = New System.Drawing.Size(163, 21)
        Me.ECombo1.TabIndex = 0
        Me.ECombo1.ValueMember = "Key"
        '
        'LblNumeroConta
        '
        Me.LblNumeroConta.BackColor = System.Drawing.Color.White
        Me.LblNumeroConta.Enabled = False
        Me.LblNumeroConta.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNumeroConta.ForeColor = System.Drawing.Color.Black
        Me.LblNumeroConta.Location = New System.Drawing.Point(156, 117)
        Me.LblNumeroConta.Name = "LblNumeroConta"
        Me.LblNumeroConta.NomeAmigavel = Nothing
        Me.LblNumeroConta.Obrigatorio = False
        Me.LblNumeroConta.Size = New System.Drawing.Size(163, 23)
        Me.LblNumeroConta.TabIndex = 2
        Me.LblNumeroConta.Text = "Não Cadastrada"
        Me.LblNumeroConta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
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
        Me.TxtNome.Location = New System.Drawing.Point(156, 75)
        Me.TxtNome.MaxLength = 50
        Me.TxtNome.Name = "TxtNome"
        Me.TxtNome.NomeAmigavel = Nothing
        Me.TxtNome.Obrigatorio = False
        Me.TxtNome.PermitirCopiarColar = False
        Me.TxtNome.PermitirZerosEsquerda = True
        Me.TxtNome.SelecaoNoClique = False
        Me.TxtNome.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtNome.Size = New System.Drawing.Size(344, 21)
        Me.TxtNome.TabIndex = 1
        Me.TxtNome.TecladoVirtual = False
        Me.TxtNome.TextoDica = Nothing
        Me.TxtNome.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtNome.TransformaMaiusculos = False
        '
        'GrpTipoBandeira
        '
        Me.GrpTipoBandeira.Controls.Add(Me.OptCnpj)
        Me.GrpTipoBandeira.Controls.Add(Me.OptCpf)
        Me.GrpTipoBandeira.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.GrpTipoBandeira.ForeColor = System.Drawing.Color.SlateGray
        Me.GrpTipoBandeira.Location = New System.Drawing.Point(616, 37)
        Me.GrpTipoBandeira.Name = "GrpTipoBandeira"
        Me.GrpTipoBandeira.Size = New System.Drawing.Size(195, 59)
        Me.GrpTipoBandeira.TabIndex = 2
        Me.GrpTipoBandeira.TabStop = False
        Me.GrpTipoBandeira.Text = "Pessoa fisíca / jurídica"
        '
        'OptCnpj
        '
        Me.OptCnpj.AutoSize = True
        Me.OptCnpj.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.OptCnpj.ForeColor = System.Drawing.Color.SlateGray
        Me.OptCnpj.ImagemCheckOff = CType(resources.GetObject("OptCnpj.ImagemCheckOff"), System.Drawing.Image)
        Me.OptCnpj.ImagemCheckOn = CType(resources.GetObject("OptCnpj.ImagemCheckOn"), System.Drawing.Image)
        Me.OptCnpj.Location = New System.Drawing.Point(115, 26)
        Me.OptCnpj.Name = "OptCnpj"
        Me.OptCnpj.Size = New System.Drawing.Size(56, 20)
        Me.OptCnpj.TabIndex = 2
        Me.OptCnpj.Text = "CNPJ"
        Me.OptCnpj.UseVisualStyleBackColor = True
        '
        'OptCpf
        '
        Me.OptCpf.AutoSize = True
        Me.OptCpf.Checked = True
        Me.OptCpf.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.OptCpf.ForeColor = System.Drawing.Color.SlateGray
        Me.OptCpf.ImagemCheckOff = CType(resources.GetObject("OptCpf.ImagemCheckOff"), System.Drawing.Image)
        Me.OptCpf.ImagemCheckOn = CType(resources.GetObject("OptCpf.ImagemCheckOn"), System.Drawing.Image)
        Me.OptCpf.Location = New System.Drawing.Point(20, 26)
        Me.OptCpf.Name = "OptCpf"
        Me.OptCpf.Size = New System.Drawing.Size(47, 20)
        Me.OptCpf.TabIndex = 1
        Me.OptCpf.TabStop = True
        Me.OptCpf.Text = "CPF"
        Me.OptCpf.UseVisualStyleBackColor = True
        '
        'ELabel1
        '
        Me.ELabel1.AutoSize = True
        Me.ELabel1.BackColor = System.Drawing.Color.Transparent
        Me.ELabel1.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel1.ForeColor = System.Drawing.Color.Black
        Me.ELabel1.Location = New System.Drawing.Point(25, 121)
        Me.ELabel1.Name = "ELabel1"
        Me.ELabel1.NomeAmigavel = Nothing
        Me.ELabel1.Obrigatorio = False
        Me.ELabel1.Size = New System.Drawing.Size(121, 15)
        Me.ELabel1.TabIndex = 2
        Me.ELabel1.Text = "Nº da conta bancária"
        Me.ELabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtCpf
        '
        Me.TxtCpf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtCpf.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtCpf.CaracteresPermitidos = Nothing
        Me.TxtCpf.CasasDecimais = CType(2, Byte)
        Me.TxtCpf.Coluna = Nothing
        Me.TxtCpf.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtCpf.ForeColor = System.Drawing.Color.Black
        Me.TxtCpf.FormatacaoObrigatoria = True
        Me.TxtCpf.Location = New System.Drawing.Point(657, 119)
        Me.TxtCpf.MaxLength = 11
        Me.TxtCpf.Name = "TxtCpf"
        Me.TxtCpf.NomeAmigavel = Nothing
        Me.TxtCpf.Obrigatorio = False
        Me.TxtCpf.PermitirCopiarColar = False
        Me.TxtCpf.PermitirZerosEsquerda = True
        Me.TxtCpf.SelecaoNoClique = False
        Me.TxtCpf.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtCpf.Size = New System.Drawing.Size(154, 21)
        Me.TxtCpf.TabIndex = 3
        Me.TxtCpf.TecladoVirtual = False
        Me.TxtCpf.TextoDica = Nothing
        Me.TxtCpf.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtCpf.TransformaMaiusculos = False
        '
        'ELabel2
        '
        Me.ELabel2.AutoSize = True
        Me.ELabel2.BackColor = System.Drawing.Color.Transparent
        Me.ELabel2.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel2.ForeColor = System.Drawing.Color.Black
        Me.ELabel2.Location = New System.Drawing.Point(55, 37)
        Me.ELabel2.Name = "ELabel2"
        Me.ELabel2.NomeAmigavel = Nothing
        Me.ELabel2.Obrigatorio = False
        Me.ELabel2.Size = New System.Drawing.Size(91, 15)
        Me.ELabel2.TabIndex = 1
        Me.ELabel2.Text = "Conta bancária"
        Me.ELabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblNome
        '
        Me.LblNome.AutoSize = True
        Me.LblNome.BackColor = System.Drawing.Color.Transparent
        Me.LblNome.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblNome.ForeColor = System.Drawing.Color.Black
        Me.LblNome.Location = New System.Drawing.Point(105, 77)
        Me.LblNome.Name = "LblNome"
        Me.LblNome.NomeAmigavel = Nothing
        Me.LblNome.Obrigatorio = False
        Me.LblNome.Size = New System.Drawing.Size(41, 15)
        Me.LblNome.TabIndex = 1
        Me.LblNome.Text = "Nome"
        Me.LblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblCpf
        '
        Me.LblCpf.AutoSize = True
        Me.LblCpf.BackColor = System.Drawing.Color.Transparent
        Me.LblCpf.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblCpf.ForeColor = System.Drawing.Color.Black
        Me.LblCpf.Location = New System.Drawing.Point(621, 121)
        Me.LblCpf.Name = "LblCpf"
        Me.LblCpf.NomeAmigavel = Nothing
        Me.LblCpf.Obrigatorio = False
        Me.LblCpf.Size = New System.Drawing.Size(31, 15)
        Me.LblCpf.TabIndex = 4
        Me.LblCpf.Text = "CPF"
        Me.LblCpf.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblRazaoSocial
        '
        Me.LblRazaoSocial.AutoSize = True
        Me.LblRazaoSocial.BackColor = System.Drawing.Color.Transparent
        Me.LblRazaoSocial.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblRazaoSocial.ForeColor = System.Drawing.Color.Black
        Me.LblRazaoSocial.Location = New System.Drawing.Point(68, 77)
        Me.LblRazaoSocial.Name = "LblRazaoSocial"
        Me.LblRazaoSocial.NomeAmigavel = Nothing
        Me.LblRazaoSocial.Obrigatorio = False
        Me.LblRazaoSocial.Size = New System.Drawing.Size(78, 15)
        Me.LblRazaoSocial.TabIndex = 1
        Me.LblRazaoSocial.Text = "Razão social"
        Me.LblRazaoSocial.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRazaoSocial.Visible = False
        '
        'LblCNPJ
        '
        Me.LblCNPJ.AutoSize = True
        Me.LblCNPJ.BackColor = System.Drawing.Color.Transparent
        Me.LblCNPJ.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.LblCNPJ.ForeColor = System.Drawing.Color.Black
        Me.LblCNPJ.Location = New System.Drawing.Point(613, 121)
        Me.LblCNPJ.Name = "LblCNPJ"
        Me.LblCNPJ.NomeAmigavel = Nothing
        Me.LblCNPJ.Obrigatorio = False
        Me.LblCNPJ.Size = New System.Drawing.Size(39, 15)
        Me.LblCNPJ.TabIndex = 4
        Me.LblCNPJ.Text = "CNPJ"
        Me.LblCNPJ.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblCNPJ.Visible = False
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
        Me.CmdCadastrarConta.Size = New System.Drawing.Size(89, 60)
        Me.CmdCadastrarConta.Text = "&Cadastrar conta"
        Me.CmdCadastrarConta.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdCadastrarConta.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdCadastrarConta.ToolTipText = "Cadastre uma conta bancária"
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
        Me.CmdDepositar.Size = New System.Drawing.Size(57, 60)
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
        'MenuBotoes
        '
        Me.MenuBotoes.AutoSize = False
        Me.MenuBotoes.CanOverflow = False
        Me.MenuBotoes.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.MenuBotoes.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CmdCadastrarConta, Me.CmdDepositar, Me.CmdSacar, Me.EToolStripButton1, Me.CmdSair})
        Me.MenuBotoes.ItensCentralizados = True
        Me.MenuBotoes.Location = New System.Drawing.Point(0, 666)
        Me.MenuBotoes.Name = "MenuBotoes"
        Me.MenuBotoes.Padding = New System.Windows.Forms.Padding(270, 0, 1, 0)
        Me.MenuBotoes.Size = New System.Drawing.Size(996, 60)
        Me.MenuBotoes.Stretch = True
        Me.MenuBotoes.TabIndex = 4
        Me.MenuBotoes.TabStop = True
        Me.MenuBotoes.Text = "EMenustrip1"
        '
        'EToolStripButton1
        '
        Me.EToolStripButton1.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.EToolStripButton1.ForeColor = System.Drawing.Color.Black
        Me.EToolStripButton1.Image = CType(resources.GetObject("EToolStripButton1.Image"), System.Drawing.Image)
        Me.EToolStripButton1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.EToolStripButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.EToolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.EToolStripButton1.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.EToolStripButton1.Name = "EToolStripButton1"
        Me.EToolStripButton1.Size = New System.Drawing.Size(93, 60)
        Me.EToolStripButton1.Text = "&Imprimir registros"
        Me.EToolStripButton1.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.EToolStripButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.EToolStripButton1.TipoBotao = EcleticaBox.EToolStripButton.TBotao.Imprimir
        Me.EToolStripButton1.ToolTipText = "Exibe na tela o relatorio para poder ser impresso."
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
        Me.CmdSair.Size = New System.Drawing.Size(85, 60)
        Me.CmdSair.Text = "&Sair do sistema"
        Me.CmdSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdSair.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        '
        'FrmContaBancaria
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(996, 726)
        Me.Controls.Add(Me.MenuBotoes)
        Me.Controls.Add(Me.GrpNome)
        Me.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.KeyPreview = True
        Me.Name = "FrmContaBancaria"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Conta bancária"
        Me.GrpNome.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GrpTipoBandeira.ResumeLayout(False)
        Me.GrpTipoBandeira.PerformLayout()
        Me.MenuBotoes.ResumeLayout(False)
        Me.MenuBotoes.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GrpNome As GroupBox
    Friend WithEvents LblNome As ELabel
    Friend WithEvents LblCpf As ELabel
    Friend WithEvents TxtNome As EBox
    Friend WithEvents TxtCpf As EBox
    Friend WithEvents GrpTipoBandeira As GroupBox
    Friend WithEvents OptCnpj As ERadioButton
    Friend WithEvents OptCpf As ERadioButton
    Friend WithEvents LstExtrato As EListView
    Friend WithEvents Data As ColumnHeader
    Friend WithEvents Valor As ColumnHeader
    Friend WithEvents TipoTransacao As ColumnHeader
    Friend WithEvents Saldo As ColumnHeader
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CmdCadastrarConta As EToolStripButton
    Friend WithEvents CmdDepositar As EToolStripButton
    Friend WithEvents CmdSacar As EToolStripButton
    Friend WithEvents MenuBotoes As EMenustrip
    Friend WithEvents LblNumeroConta As ELabel
    Friend WithEvents ELabel1 As ELabel
    Friend WithEvents ECombo1 As ECombo
    Friend WithEvents ELabel2 As ELabel
    Friend WithEvents LblRazaoSocial As ELabel
    Friend WithEvents LblCNPJ As ELabel
    Friend WithEvents EToolStripButton1 As EToolStripButton
    Friend WithEvents CmdSair As EToolStripButton
End Class
