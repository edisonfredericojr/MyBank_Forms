<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaque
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
        LblVlrSaldo = New Label()
        LblSaldo = New Label()
        TxtVlrSaque = New TextBox()
        LblNome = New Label()
        GrpNome = New GroupBox()
        CmdSacar = New Button()
        CmdSair = New Button()
        GrpNome.SuspendLayout()
        SuspendLayout()
        ' 
        ' LblVlrSaldo
        ' 
        LblVlrSaldo.BorderStyle = BorderStyle.Fixed3D
        LblVlrSaldo.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        LblVlrSaldo.ForeColor = SystemColors.ControlDarkDark
        LblVlrSaldo.Location = New Point(207, 99)
        LblVlrSaldo.Name = "LblVlrSaldo"
        LblVlrSaldo.Size = New Size(124, 22)
        LblVlrSaldo.TabIndex = 11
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
        LblSaldo.TabIndex = 12
        LblSaldo.Text = "Saldo em conta corrente:"
        LblSaldo.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' TxtVlrSaque
        ' 
        TxtVlrSaque.Location = New Point(207, 51)
        TxtVlrSaque.MaxLength = 20
        TxtVlrSaque.Name = "TxtVlrSaque"
        TxtVlrSaque.Size = New Size(126, 23)
        TxtVlrSaque.TabIndex = 0
        ' 
        ' LblNome
        ' 
        LblNome.AutoSize = True
        LblNome.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        LblNome.ForeColor = SystemColors.ActiveCaptionText
        LblNome.Location = New Point(45, 37)
        LblNome.Name = "LblNome"
        LblNome.Size = New Size(132, 15)
        LblNome.TabIndex = 10
        LblNome.Text = "Qual valor deseja sacar?"
        LblNome.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' GrpNome
        ' 
        GrpNome.Controls.Add(CmdSacar)
        GrpNome.Controls.Add(CmdSair)
        GrpNome.Controls.Add(LblNome)
        GrpNome.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point)
        GrpNome.ForeColor = SystemColors.ControlDarkDark
        GrpNome.Location = New Point(24, 17)
        GrpNome.Name = "GrpNome"
        GrpNome.Size = New Size(337, 180)
        GrpNome.TabIndex = 13
        GrpNome.TabStop = False
        ' 
        ' CmdSacar
        ' 
        CmdSacar.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point)
        CmdSacar.ForeColor = SystemColors.ActiveCaptionText
        CmdSacar.Location = New Point(183, 131)
        CmdSacar.Name = "CmdSacar"
        CmdSacar.Size = New Size(124, 23)
        CmdSacar.TabIndex = 0
        CmdSacar.Text = "Sacar"
        CmdSacar.UseVisualStyleBackColor = True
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
        ' FrmSaque
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(386, 221)
        Controls.Add(LblVlrSaldo)
        Controls.Add(LblSaldo)
        Controls.Add(TxtVlrSaque)
        Controls.Add(GrpNome)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "FrmSaque"
        StartPosition = FormStartPosition.CenterParent
        Text = "Saque"
        GrpNome.ResumeLayout(False)
        GrpNome.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblVlrSaldo As Label
    Friend WithEvents LblSaldo As Label
    Friend WithEvents TxtVlrSaque As TextBox
    Friend WithEvents LblNome As Label
    Friend WithEvents GrpNome As GroupBox
    Friend WithEvents CmdSacar As Button
    Friend WithEvents CmdSair As Button
End Class
