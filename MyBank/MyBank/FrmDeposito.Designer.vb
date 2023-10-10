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
        Me.TxtVlrDeposito = New System.Windows.Forms.TextBox()
        Me.LblNome = New System.Windows.Forms.Label()
        Me.LblVlrSaldo = New System.Windows.Forms.Label()
        Me.LblSaldo = New System.Windows.Forms.Label()
        Me.GrpNome = New System.Windows.Forms.GroupBox()
        Me.CmdDepositar = New System.Windows.Forms.Button()
        Me.CmdSair = New System.Windows.Forms.Button()
        Me.GrpNome.SuspendLayout()
        Me.SuspendLayout()
        '
        'TxtVlrDeposito
        '
        Me.TxtVlrDeposito.Location = New System.Drawing.Point(190, 44)
        Me.TxtVlrDeposito.MaxLength = 20
        Me.TxtVlrDeposito.Name = "TxtVlrDeposito"
        Me.TxtVlrDeposito.Size = New System.Drawing.Size(109, 20)
        Me.TxtVlrDeposito.TabIndex = 0
        '
        'LblNome
        '
        Me.LblNome.AutoSize = True
        Me.LblNome.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNome.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.LblNome.Location = New System.Drawing.Point(18, 31)
        Me.LblNome.Name = "LblNome"
        Me.LblNome.Size = New System.Drawing.Size(154, 15)
        Me.LblNome.TabIndex = 2
        Me.LblNome.Text = "Qual valor deseja depositar?"
        Me.LblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblVlrSaldo
        '
        Me.LblVlrSaldo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblVlrSaldo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LblVlrSaldo.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.LblVlrSaldo.Location = New System.Drawing.Point(190, 86)
        Me.LblVlrSaldo.Name = "LblVlrSaldo"
        Me.LblVlrSaldo.Size = New System.Drawing.Size(106, 19)
        Me.LblVlrSaldo.TabIndex = 4
        Me.LblVlrSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblSaldo
        '
        Me.LblSaldo.AutoSize = True
        Me.LblSaldo.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.LblSaldo.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.LblSaldo.Location = New System.Drawing.Point(25, 73)
        Me.LblSaldo.Name = "LblSaldo"
        Me.LblSaldo.Size = New System.Drawing.Size(147, 15)
        Me.LblSaldo.TabIndex = 5
        Me.LblSaldo.Text = "Saldo em conta corrente:"
        Me.LblSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'GrpNome
        '
        Me.GrpNome.Controls.Add(Me.CmdDepositar)
        Me.GrpNome.Controls.Add(Me.LblSaldo)
        Me.GrpNome.Controls.Add(Me.CmdSair)
        Me.GrpNome.Controls.Add(Me.LblNome)
        Me.GrpNome.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.GrpNome.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.GrpNome.Location = New System.Drawing.Point(12, 15)
        Me.GrpNome.Name = "GrpNome"
        Me.GrpNome.Size = New System.Drawing.Size(307, 156)
        Me.GrpNome.TabIndex = 8
        Me.GrpNome.TabStop = False
        '
        'CmdDepositar
        '
        Me.CmdDepositar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.CmdDepositar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.CmdDepositar.Location = New System.Drawing.Point(168, 111)
        Me.CmdDepositar.Name = "CmdDepositar"
        Me.CmdDepositar.Size = New System.Drawing.Size(106, 23)
        Me.CmdDepositar.TabIndex = 0
        Me.CmdDepositar.Text = "Depositar"
        Me.CmdDepositar.UseVisualStyleBackColor = True
        '
        'CmdSair
        '
        Me.CmdSair.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.CmdSair.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.CmdSair.Location = New System.Drawing.Point(38, 111)
        Me.CmdSair.Margin = New System.Windows.Forms.Padding(9)
        Me.CmdSair.Name = "CmdSair"
        Me.CmdSair.Size = New System.Drawing.Size(106, 23)
        Me.CmdSair.TabIndex = 1
        Me.CmdSair.Text = "Sair"
        Me.CmdSair.UseVisualStyleBackColor = True
        '
        'FrmDeposito
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(331, 192)
        Me.Controls.Add(Me.LblVlrSaldo)
        Me.Controls.Add(Me.TxtVlrDeposito)
        Me.Controls.Add(Me.GrpNome)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "FrmDeposito"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Depósito"
        Me.GrpNome.ResumeLayout(False)
        Me.GrpNome.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TxtVlrDeposito As TextBox
    Friend WithEvents LblNome As Label
    Friend WithEvents LblVlrSaldo As Label
    Friend WithEvents LblSaldo As Label
    Friend WithEvents GrpNome As GroupBox
    Friend WithEvents CmdSair As Button
    Friend WithEvents CmdDepositar As Button
End Class
