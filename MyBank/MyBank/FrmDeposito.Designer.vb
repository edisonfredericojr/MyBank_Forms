<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDeposito
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        TxtVlrDeposito = New TextBox()
        LblNome = New Label()
        LblVlrSaldo = New Label()
        LblSaldo = New Label()
        GrpNome = New GroupBox()
        CmdDepositar = New Button()
        CmdSair = New Button()
        GrpNome.SuspendLayout()
        SuspendLayout()
        ' 
        ' TxtVlrDeposito
        ' 
        TxtVlrDeposito.Location = New Point(207, 51)
        TxtVlrDeposito.MaxLength = 20
        TxtVlrDeposito.Name = "TxtVlrDeposito"
        TxtVlrDeposito.Size = New Size(126, 23)
        TxtVlrDeposito.TabIndex = 0
        ' 
        ' LblNome
        ' 
        LblNome.AutoSize = True
        LblNome.Location = New Point(47, 54)
        LblNome.Name = "LblNome"
        LblNome.Size = New Size(154, 15)
        LblNome.TabIndex = 2
        LblNome.Text = "Qual valor deseja depositar?"
        LblNome.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' LblVlrSaldo
        ' 
        LblVlrSaldo.BorderStyle = BorderStyle.Fixed3D
        LblVlrSaldo.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LblVlrSaldo.ForeColor = SystemColors.ControlDarkDark
        LblVlrSaldo.Location = New Point(207, 99)
        LblVlrSaldo.Name = "LblVlrSaldo"
        LblVlrSaldo.Size = New Size(124, 22)
        LblVlrSaldo.TabIndex = 4
        LblVlrSaldo.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LblSaldo
        ' 
        LblSaldo.AutoSize = True
        LblSaldo.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LblSaldo.ForeColor = SystemColors.ControlDarkDark
        LblSaldo.Location = New Point(54, 105)
        LblSaldo.Name = "LblSaldo"
        LblSaldo.Size = New Size(147, 15)
        LblSaldo.TabIndex = 5
        LblSaldo.Text = "Saldo em conta corrente:"
        LblSaldo.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' GrpNome
        ' 
        GrpNome.Controls.Add(CmdDepositar)
        GrpNome.Controls.Add(CmdSair)
        GrpNome.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        GrpNome.ForeColor = SystemColors.ControlDarkDark
        GrpNome.Location = New Point(24, 17)
        GrpNome.Name = "GrpNome"
        GrpNome.Size = New Size(337, 180)
        GrpNome.TabIndex = 8
        GrpNome.TabStop = False
        ' 
        ' CmdDepositar
        ' 
        CmdDepositar.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        CmdDepositar.ForeColor = SystemColors.ActiveCaptionText
        CmdDepositar.Location = New Point(183, 131)
        CmdDepositar.Name = "CmdDepositar"
        CmdDepositar.Size = New Size(124, 23)
        CmdDepositar.TabIndex = 0
        CmdDepositar.Text = "Depositar"
        CmdDepositar.UseVisualStyleBackColor = True
        ' 
        ' CmdSair
        ' 
        CmdSair.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        CmdSair.ForeColor = SystemColors.ActiveCaptionText
        CmdSair.Location = New Point(23, 131)
        CmdSair.Margin = New Padding(10)
        CmdSair.Name = "CmdSair"
        CmdSair.Size = New Size(124, 23)
        CmdSair.TabIndex = 1
        CmdSair.Text = "Sair"
        CmdSair.UseVisualStyleBackColor = True
        ' 
        ' FrmDeposito
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(386, 221)
        Controls.Add(LblVlrSaldo)
        Controls.Add(LblSaldo)
        Controls.Add(TxtVlrDeposito)
        Controls.Add(LblNome)
        Controls.Add(GrpNome)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmDeposito"
        StartPosition = FormStartPosition.CenterParent
        Text = "Depósito"
        GrpNome.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TxtVlrDeposito As TextBox
    Friend WithEvents LblNome As Label
    Friend WithEvents LblVlrSaldo As Label
    Friend WithEvents LblSaldo As Label
    Friend WithEvents GrpNome As GroupBox
    Friend WithEvents CmdSair As Button
    Friend WithEvents CmdDepositar As Button
End Class
