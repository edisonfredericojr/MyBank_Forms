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
        Me.LblNome = New System.Windows.Forms.Label()
        Me.TxtNome = New System.Windows.Forms.TextBox()
        Me.CmdCadastrarConta = New System.Windows.Forms.Button()
        Me.CmdDepositar = New System.Windows.Forms.Button()
        Me.CmdSacar = New System.Windows.Forms.Button()
        Me.CmdSair = New System.Windows.Forms.Button()
        Me.LblCpf = New System.Windows.Forms.Label()
        Me.LblNumeroContaGerada = New System.Windows.Forms.Label()
        Me.TxtCpf = New System.Windows.Forms.TextBox()
        Me.GrpNome = New System.Windows.Forms.GroupBox()
        Me.ChkCpfCnpj = New System.Windows.Forms.CheckBox()
        Me.LblNumeroConta = New System.Windows.Forms.Label()
        Me.GrpBotoes = New System.Windows.Forms.GroupBox()
        Me.GrpExtrato = New System.Windows.Forms.GroupBox()
        Me.LstExtrato = New System.Windows.Forms.ListView()
        Me.Data = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Valor = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Tipo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.Saldo = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.GrpNome.SuspendLayout()
        Me.GrpExtrato.SuspendLayout()
        Me.SuspendLayout()
        '
        'LblNome
        '
        Me.LblNome.AutoSize = True
        Me.LblNome.Location = New System.Drawing.Point(38, 54)
        Me.LblNome.Name = "LblNome"
        Me.LblNome.Size = New System.Drawing.Size(85, 15)
        Me.LblNome.TabIndex = 0
        Me.LblNome.Text = "Digite o nome:"
        Me.LblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TxtNome
        '
        Me.TxtNome.Location = New System.Drawing.Point(153, 51)
        Me.TxtNome.MaxLength = 50
        Me.TxtNome.Name = "TxtNome"
        Me.TxtNome.Size = New System.Drawing.Size(152, 23)
        Me.TxtNome.TabIndex = 0
        '
        'CmdCadastrarConta
        '
        Me.CmdCadastrarConta.Location = New System.Drawing.Point(153, 252)
        Me.CmdCadastrarConta.Name = "CmdCadastrarConta"
        Me.CmdCadastrarConta.Size = New System.Drawing.Size(152, 23)
        Me.CmdCadastrarConta.TabIndex = 3
        Me.CmdCadastrarConta.Text = "Cadastrar Conta"
        Me.CmdCadastrarConta.UseVisualStyleBackColor = True
        '
        'CmdDepositar
        '
        Me.CmdDepositar.Enabled = False
        Me.CmdDepositar.Location = New System.Drawing.Point(154, 285)
        Me.CmdDepositar.Name = "CmdDepositar"
        Me.CmdDepositar.Size = New System.Drawing.Size(152, 23)
        Me.CmdDepositar.TabIndex = 4
        Me.CmdDepositar.Text = "Depositar"
        Me.CmdDepositar.UseVisualStyleBackColor = True
        '
        'CmdSacar
        '
        Me.CmdSacar.Enabled = False
        Me.CmdSacar.Location = New System.Drawing.Point(154, 318)
        Me.CmdSacar.Name = "CmdSacar"
        Me.CmdSacar.Size = New System.Drawing.Size(152, 23)
        Me.CmdSacar.TabIndex = 5
        Me.CmdSacar.Text = "Sacar"
        Me.CmdSacar.UseVisualStyleBackColor = True
        '
        'CmdSair
        '
        Me.CmdSair.Location = New System.Drawing.Point(154, 351)
        Me.CmdSair.Margin = New System.Windows.Forms.Padding(10)
        Me.CmdSair.Name = "CmdSair"
        Me.CmdSair.Size = New System.Drawing.Size(152, 23)
        Me.CmdSair.TabIndex = 6
        Me.CmdSair.Text = "Sair"
        Me.CmdSair.UseVisualStyleBackColor = True
        '
        'LblCpf
        '
        Me.LblCpf.Location = New System.Drawing.Point(22, 102)
        Me.LblCpf.Name = "LblCpf"
        Me.LblCpf.Size = New System.Drawing.Size(101, 16)
        Me.LblCpf.TabIndex = 3
        Me.LblCpf.Text = "Digite o CPF:"
        Me.LblCpf.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblNumeroContaGerada
        '
        Me.LblNumeroContaGerada.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblNumeroContaGerada.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LblNumeroContaGerada.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.LblNumeroContaGerada.Location = New System.Drawing.Point(153, 148)
        Me.LblNumeroContaGerada.Name = "LblNumeroContaGerada"
        Me.LblNumeroContaGerada.Size = New System.Drawing.Size(152, 22)
        Me.LblNumeroContaGerada.TabIndex = 2
        Me.LblNumeroContaGerada.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtCpf
        '
        Me.TxtCpf.Location = New System.Drawing.Point(153, 102)
        Me.TxtCpf.MaxLength = 11
        Me.TxtCpf.Name = "TxtCpf"
        Me.TxtCpf.Size = New System.Drawing.Size(152, 23)
        Me.TxtCpf.TabIndex = 2
        '
        'GrpNome
        '
        Me.GrpNome.Controls.Add(Me.ChkCpfCnpj)
        Me.GrpNome.Controls.Add(Me.LblNumeroConta)
        Me.GrpNome.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.GrpNome.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.GrpNome.Location = New System.Drawing.Point(16, 12)
        Me.GrpNome.Name = "GrpNome"
        Me.GrpNome.Size = New System.Drawing.Size(318, 183)
        Me.GrpNome.TabIndex = 7
        Me.GrpNome.TabStop = False
        Me.GrpNome.Text = "Dados cadastrais:"
        '
        'ChkCpfCnpj
        '
        Me.ChkCpfCnpj.AutoSize = True
        Me.ChkCpfCnpj.Location = New System.Drawing.Point(137, 68)
        Me.ChkCpfCnpj.Name = "ChkCpfCnpj"
        Me.ChkCpfCnpj.Size = New System.Drawing.Size(109, 22)
        Me.ChkCpfCnpj.TabIndex = 1
        Me.ChkCpfCnpj.Text = "Pessoa jurídica"
        Me.ChkCpfCnpj.UseCompatibleTextRendering = True
        Me.ChkCpfCnpj.UseVisualStyleBackColor = True
        '
        'LblNumeroConta
        '
        Me.LblNumeroConta.AutoSize = True
        Me.LblNumeroConta.Location = New System.Drawing.Point(32, 140)
        Me.LblNumeroConta.Name = "LblNumeroConta"
        Me.LblNumeroConta.Size = New System.Drawing.Size(74, 15)
        Me.LblNumeroConta.TabIndex = 3
        Me.LblNumeroConta.Text = "N° da conta:"
        Me.LblNumeroConta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GrpBotoes
        '
        Me.GrpBotoes.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.GrpBotoes.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.GrpBotoes.Location = New System.Drawing.Point(16, 214)
        Me.GrpBotoes.Name = "GrpBotoes"
        Me.GrpBotoes.Size = New System.Drawing.Size(318, 179)
        Me.GrpBotoes.TabIndex = 7
        Me.GrpBotoes.TabStop = False
        Me.GrpBotoes.Text = "Transações:"
        '
        'GrpExtrato
        '
        Me.GrpExtrato.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GrpExtrato.Controls.Add(Me.LstExtrato)
        Me.GrpExtrato.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.GrpExtrato.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.GrpExtrato.Location = New System.Drawing.Point(351, 12)
        Me.GrpExtrato.Name = "GrpExtrato"
        Me.GrpExtrato.Size = New System.Drawing.Size(638, 382)
        Me.GrpExtrato.TabIndex = 7
        Me.GrpExtrato.TabStop = False
        Me.GrpExtrato.Text = "Extrato:"
        '
        'LstExtrato
        '
        Me.LstExtrato.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LstExtrato.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.Data, Me.Valor, Me.Tipo, Me.Saldo})
        Me.LstExtrato.HideSelection = False
        Me.LstExtrato.Location = New System.Drawing.Point(18, 39)
        Me.LstExtrato.Name = "LstExtrato"
        Me.LstExtrato.Size = New System.Drawing.Size(602, 324)
        Me.LstExtrato.TabIndex = 8
        Me.LstExtrato.TabStop = False
        Me.LstExtrato.UseCompatibleStateImageBehavior = False
        Me.LstExtrato.View = System.Windows.Forms.View.Details
        '
        'Data
        '
        Me.Data.Text = "Data"
        Me.Data.Width = 150
        '
        'Valor
        '
        Me.Valor.Text = "Valor"
        Me.Valor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Valor.Width = 150
        '
        'Tipo
        '
        Me.Tipo.Text = "Tipo de Transação"
        Me.Tipo.Width = 150
        '
        'Saldo
        '
        Me.Saldo.Text = "Saldo"
        Me.Saldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.Saldo.Width = 150
        '
        'FrmContaBancaria
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1006, 413)
        Me.Controls.Add(Me.TxtCpf)
        Me.Controls.Add(Me.LblNumeroContaGerada)
        Me.Controls.Add(Me.LblCpf)
        Me.Controls.Add(Me.CmdSair)
        Me.Controls.Add(Me.CmdSacar)
        Me.Controls.Add(Me.CmdDepositar)
        Me.Controls.Add(Me.CmdCadastrarConta)
        Me.Controls.Add(Me.TxtNome)
        Me.Controls.Add(Me.LblNome)
        Me.Controls.Add(Me.GrpExtrato)
        Me.Controls.Add(Me.GrpBotoes)
        Me.Controls.Add(Me.GrpNome)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmContaBancaria"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Conta bancária"
        Me.GrpNome.ResumeLayout(False)
        Me.GrpNome.PerformLayout()
        Me.GrpExtrato.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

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
