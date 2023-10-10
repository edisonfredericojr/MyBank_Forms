<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmContaBancaria
    Inherits System.Windows.Forms.Form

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
        LblNome = New Label()
        TxtNome = New TextBox()
        CmdCadastrarConta = New Button()
        CmdDepositar = New Button()
        CmdSacar = New Button()
        CmdSair = New Button()
        LblCpf = New Label()
        LblNumeroContaGerada = New Label()
        TxtCpf = New TextBox()
        GrpNome = New GroupBox()
        ChkCpfCnpj = New CheckBox()
        LblNumeroConta = New Label()
        GrpBotoes = New GroupBox()
        GrpExtrato = New GroupBox()
        LstExtrato = New ListView()
        Data = New ColumnHeader()
        Valor = New ColumnHeader()
        Tipo = New ColumnHeader()
        Saldo = New ColumnHeader()
        GrpNome.SuspendLayout()
        GrpExtrato.SuspendLayout()
        SuspendLayout()
        ' 
        ' LblNome
        ' 
        LblNome.AutoSize = True
        LblNome.Location = New Point(38, 54)
        LblNome.Name = "LblNome"
        LblNome.Size = New Size(85, 15)
        LblNome.TabIndex = 0
        LblNome.Text = "Digite o nome:"
        LblNome.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TxtNome
        ' 
        TxtNome.BorderStyle = BorderStyle.FixedSingle
        TxtNome.Location = New Point(153, 51)
        TxtNome.MaxLength = 50
        TxtNome.Name = "TxtNome"
        TxtNome.Size = New Size(152, 23)
        TxtNome.TabIndex = 0
        ' 
        ' CmdCadastrarConta
        ' 
        CmdCadastrarConta.Location = New Point(153, 252)
        CmdCadastrarConta.Name = "CmdCadastrarConta"
        CmdCadastrarConta.Size = New Size(152, 23)
        CmdCadastrarConta.TabIndex = 3
        CmdCadastrarConta.Text = "Cadastrar Conta"
        CmdCadastrarConta.UseVisualStyleBackColor = True
        ' 
        ' CmdDepositar
        ' 
        CmdDepositar.Enabled = False
        CmdDepositar.Location = New Point(154, 285)
        CmdDepositar.Name = "CmdDepositar"
        CmdDepositar.Size = New Size(152, 23)
        CmdDepositar.TabIndex = 4
        CmdDepositar.Text = "Depositar"
        CmdDepositar.UseVisualStyleBackColor = True
        ' 
        ' CmdSacar
        ' 
        CmdSacar.Enabled = False
        CmdSacar.Location = New Point(154, 318)
        CmdSacar.Name = "CmdSacar"
        CmdSacar.Size = New Size(152, 23)
        CmdSacar.TabIndex = 5
        CmdSacar.Text = "Sacar"
        CmdSacar.UseVisualStyleBackColor = True
        ' 
        ' CmdSair
        ' 
        CmdSair.Location = New Point(154, 351)
        CmdSair.Margin = New Padding(10)
        CmdSair.Name = "CmdSair"
        CmdSair.Size = New Size(152, 23)
        CmdSair.TabIndex = 6
        CmdSair.Text = "Sair"
        CmdSair.UseVisualStyleBackColor = True
        ' 
        ' LblCpf
        ' 
        LblCpf.Location = New Point(22, 102)
        LblCpf.Name = "LblCpf"
        LblCpf.Size = New Size(101, 16)
        LblCpf.TabIndex = 3
        LblCpf.Text = "Digite o CPF:"
        LblCpf.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' LblNumeroContaGerada
        ' 
        LblNumeroContaGerada.BorderStyle = BorderStyle.Fixed3D
        LblNumeroContaGerada.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LblNumeroContaGerada.ForeColor = SystemColors.ControlDarkDark
        LblNumeroContaGerada.Location = New Point(153, 148)
        LblNumeroContaGerada.Name = "LblNumeroContaGerada"
        LblNumeroContaGerada.Size = New Size(152, 22)
        LblNumeroContaGerada.TabIndex = 2
        LblNumeroContaGerada.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' TxtCpf
        ' 
        TxtCpf.BorderStyle = BorderStyle.FixedSingle
        TxtCpf.Location = New Point(153, 102)
        TxtCpf.MaxLength = 11
        TxtCpf.Name = "TxtCpf"
        TxtCpf.Size = New Size(152, 23)
        TxtCpf.TabIndex = 2
        ' 
        ' GrpNome
        ' 
        GrpNome.Controls.Add(ChkCpfCnpj)
        GrpNome.Controls.Add(LblNumeroConta)
        GrpNome.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        GrpNome.ForeColor = SystemColors.ControlDarkDark
        GrpNome.Location = New Point(16, 12)
        GrpNome.Name = "GrpNome"
        GrpNome.Size = New Size(318, 183)
        GrpNome.TabIndex = 7
        GrpNome.TabStop = False
        GrpNome.Text = "Dados cadastrais:"
        ' 
        ' ChkCpfCnpj
        ' 
        ChkCpfCnpj.AutoSize = True
        ChkCpfCnpj.Location = New Point(137, 68)
        ChkCpfCnpj.Name = "ChkCpfCnpj"
        ChkCpfCnpj.Size = New Size(109, 22)
        ChkCpfCnpj.TabIndex = 1
        ChkCpfCnpj.Text = "Pessoa jurídica"
        ChkCpfCnpj.UseCompatibleTextRendering = True
        ChkCpfCnpj.UseVisualStyleBackColor = True
        ' 
        ' LblNumeroConta
        ' 
        LblNumeroConta.AutoSize = True
        LblNumeroConta.Location = New Point(32, 140)
        LblNumeroConta.Name = "LblNumeroConta"
        LblNumeroConta.Size = New Size(74, 15)
        LblNumeroConta.TabIndex = 3
        LblNumeroConta.Text = "N° da conta:"
        LblNumeroConta.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' GrpBotoes
        ' 
        GrpBotoes.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        GrpBotoes.ForeColor = SystemColors.ControlDarkDark
        GrpBotoes.Location = New Point(16, 214)
        GrpBotoes.Name = "GrpBotoes"
        GrpBotoes.Size = New Size(318, 179)
        GrpBotoes.TabIndex = 7
        GrpBotoes.TabStop = False
        GrpBotoes.Text = "Transações:"
        ' 
        ' GrpExtrato
        ' 
        GrpExtrato.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        GrpExtrato.Controls.Add(LstExtrato)
        GrpExtrato.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        GrpExtrato.ForeColor = SystemColors.ControlDarkDark
        GrpExtrato.Location = New Point(351, 12)
        GrpExtrato.Name = "GrpExtrato"
        GrpExtrato.Size = New Size(638, 382)
        GrpExtrato.TabIndex = 7
        GrpExtrato.TabStop = False
        GrpExtrato.Text = "Extrato:"
        ' 
        ' LstExtrato
        ' 
        LstExtrato.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        LstExtrato.BorderStyle = BorderStyle.FixedSingle
        LstExtrato.Columns.AddRange(New ColumnHeader() {Data, Valor, Tipo, Saldo})
        LstExtrato.Location = New Point(18, 39)
        LstExtrato.Name = "LstExtrato"
        LstExtrato.Size = New Size(600, 324)
        LstExtrato.TabIndex = 8
        LstExtrato.TabStop = False
        LstExtrato.UseCompatibleStateImageBehavior = False
        LstExtrato.View = View.Details
        ' 
        ' Data
        ' 
        Data.Text = "Data"
        Data.Width = 150
        ' 
        ' Valor
        ' 
        Valor.Text = "Valor"
        Valor.TextAlign = HorizontalAlignment.Right
        Valor.Width = 150
        ' 
        ' Tipo
        ' 
        Tipo.Text = "Tipo de Transação"
        Tipo.Width = 150
        ' 
        ' Saldo
        ' 
        Saldo.Text = "Saldo"
        Saldo.TextAlign = HorizontalAlignment.Right
        Saldo.Width = 150
        ' 
        ' FrmContaBancaria
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1006, 413)
        Controls.Add(TxtCpf)
        Controls.Add(LblNumeroContaGerada)
        Controls.Add(LblCpf)
        Controls.Add(CmdSair)
        Controls.Add(CmdSacar)
        Controls.Add(CmdDepositar)
        Controls.Add(CmdCadastrarConta)
        Controls.Add(TxtNome)
        Controls.Add(LblNome)
        Controls.Add(GrpExtrato)
        Controls.Add(GrpBotoes)
        Controls.Add(GrpNome)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        Name = "FrmContaBancaria"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Conta bancária"
        GrpNome.ResumeLayout(False)
        GrpNome.PerformLayout()
        GrpExtrato.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblNome As Label
    Friend WithEvents TxtNome As TextBox
    Friend WithEvents CmdCadastrarConta As Button
    Friend WithEvents CmdDepositar As Button
    Friend WithEvents CmdSacar As Button
    Friend WithEvents CmdSair As Button
    Friend WithEvents LblCpf As Label
    Friend WithEvents LblNumeroContaGerada As Label
    Friend WithEvents TxtCpf As TextBox
    Friend WithEvents GrpNome As GroupBox
    Friend WithEvents GrpBotoes As GroupBox
    Friend WithEvents GrpExtrato As GroupBox
    Friend WithEvents LblNumeroConta As Label
    Friend WithEvents LstExtrato As ListView
    Friend WithEvents ChkCpfCnpj As CheckBox
    Friend WithEvents Data As ColumnHeader
    Friend WithEvents Valor As ColumnHeader
    Friend WithEvents Tipo As ColumnHeader
    Friend WithEvents Saldo As ColumnHeader
End Class
