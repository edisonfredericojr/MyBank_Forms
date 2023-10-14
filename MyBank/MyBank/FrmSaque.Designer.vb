<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSaque
    Inherits EcleticaBox.EForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSaque))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LblVlrSaldo = New EcleticaBox.ELabel()
        Me.TxtVlrSaque = New EcleticaBox.EBox()
        Me.ELabel2 = New EcleticaBox.ELabel()
        Me.ELabel3 = New EcleticaBox.ELabel()
        Me.CmdSacar = New EcleticaBox.EToolStripButton()
        Me.CmdSair = New EcleticaBox.EToolStripButton()
        Me.MenuBotoes = New EcleticaBox.EMenustrip()
        Me.GroupBox1.SuspendLayout()
        Me.MenuBotoes.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LblVlrSaldo)
        Me.GroupBox1.Controls.Add(Me.TxtVlrSaque)
        Me.GroupBox1.Controls.Add(Me.ELabel2)
        Me.GroupBox1.Controls.Add(Me.ELabel3)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.SlateGray
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(396, 201)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Transação de saque"
        '
        'LblVlrSaldo
        '
        Me.LblVlrSaldo.BackColor = System.Drawing.Color.White
        Me.LblVlrSaldo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblVlrSaldo.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVlrSaldo.ForeColor = System.Drawing.Color.Black
        Me.LblVlrSaldo.Location = New System.Drawing.Point(117, 137)
        Me.LblVlrSaldo.Name = "LblVlrSaldo"
        Me.LblVlrSaldo.NomeAmigavel = Nothing
        Me.LblVlrSaldo.Obrigatorio = False
        Me.LblVlrSaldo.Size = New System.Drawing.Size(162, 23)
        Me.LblVlrSaldo.TabIndex = 12
        Me.LblVlrSaldo.Text = "0,00"
        Me.LblVlrSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtVlrSaque
        '
        Me.TxtVlrSaque.BackColor = System.Drawing.SystemColors.Window
        Me.TxtVlrSaque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtVlrSaque.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtVlrSaque.CaracteresPermitidos = Nothing
        Me.TxtVlrSaque.CasasDecimais = CType(2, Byte)
        Me.TxtVlrSaque.Coluna = Nothing
        Me.TxtVlrSaque.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtVlrSaque.ForeColor = System.Drawing.Color.Black
        Me.TxtVlrSaque.FormatacaoObrigatoria = True
        Me.TxtVlrSaque.Location = New System.Drawing.Point(117, 68)
        Me.TxtVlrSaque.MaxLength = 50
        Me.TxtVlrSaque.Name = "TxtVlrSaque"
        Me.TxtVlrSaque.NomeAmigavel = Nothing
        Me.TxtVlrSaque.Obrigatorio = False
        Me.TxtVlrSaque.PermitirCopiarColar = False
        Me.TxtVlrSaque.PermitirZerosEsquerda = True
        Me.TxtVlrSaque.SelecaoNoClique = False
        Me.TxtVlrSaque.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtVlrSaque.Size = New System.Drawing.Size(162, 21)
        Me.TxtVlrSaque.TabIndex = 6
        Me.TxtVlrSaque.TecladoVirtual = False
        Me.TxtVlrSaque.TextoDica = Nothing
        Me.TxtVlrSaque.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtVlrSaque.TransformaMaiusculos = False
        '
        'ELabel2
        '
        Me.ELabel2.AutoSize = True
        Me.ELabel2.BackColor = System.Drawing.Color.Transparent
        Me.ELabel2.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel2.ForeColor = System.Drawing.Color.Black
        Me.ELabel2.Location = New System.Drawing.Point(114, 111)
        Me.ELabel2.Name = "ELabel2"
        Me.ELabel2.NomeAmigavel = Nothing
        Me.ELabel2.Obrigatorio = False
        Me.ELabel2.Size = New System.Drawing.Size(144, 15)
        Me.ELabel2.TabIndex = 11
        Me.ELabel2.Text = "Saldo em conta corrente:"
        '
        'ELabel3
        '
        Me.ELabel3.AutoSize = True
        Me.ELabel3.BackColor = System.Drawing.Color.Transparent
        Me.ELabel3.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel3.ForeColor = System.Drawing.Color.Black
        Me.ELabel3.Location = New System.Drawing.Point(114, 40)
        Me.ELabel3.Name = "ELabel3"
        Me.ELabel3.NomeAmigavel = Nothing
        Me.ELabel3.Obrigatorio = False
        Me.ELabel3.Size = New System.Drawing.Size(144, 15)
        Me.ELabel3.TabIndex = 7
        Me.ELabel3.Text = "Qual valor deseja sacar?"
        '
        'CmdSacar
        '
        Me.CmdSacar.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdSacar.ForeColor = System.Drawing.Color.Black
        Me.CmdSacar.Image = CType(resources.GetObject("CmdSacar.Image"), System.Drawing.Image)
        Me.CmdSacar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdSacar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdSacar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdSacar.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdSacar.Name = "CmdSacar"
        Me.CmdSacar.Size = New System.Drawing.Size(83, 60)
        Me.CmdSacar.Text = "Realizar &saque"
        Me.CmdSacar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdSacar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdSacar.ToolTipText = "Cadastre uma conta bancária"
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
        Me.CmdSair.Size = New System.Drawing.Size(39, 60)
        Me.CmdSair.Text = "&Voltar"
        Me.CmdSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdSair.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdSair.ToolTipText = "Voltar"
        '
        'MenuBotoes
        '
        Me.MenuBotoes.AutoSize = False
        Me.MenuBotoes.CanOverflow = False
        Me.MenuBotoes.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.MenuBotoes.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CmdSacar, Me.CmdSair})
        Me.MenuBotoes.ItensCentralizados = True
        Me.MenuBotoes.Location = New System.Drawing.Point(0, 211)
        Me.MenuBotoes.Name = "MenuBotoes"
        Me.MenuBotoes.Padding = New System.Windows.Forms.Padding(126, 0, 1, 0)
        Me.MenuBotoes.Size = New System.Drawing.Size(416, 60)
        Me.MenuBotoes.Stretch = True
        Me.MenuBotoes.TabIndex = 11
        Me.MenuBotoes.TabStop = True
        Me.MenuBotoes.Text = "EMenustrip1"
        '
        'FrmSaque
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(420, 271)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.MenuBotoes)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "FrmSaque"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Saque"
        Me.TipoFormulario = EcleticaBox.EForm.TipoForm.FORMULARIO_POPUP
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.MenuBotoes.ResumeLayout(False)
        Me.MenuBotoes.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents LblVlrSaldo As ELabel
    Friend WithEvents TxtVlrSaque As EBox
    Friend WithEvents ELabel2 As ELabel
    Friend WithEvents ELabel3 As ELabel
    Friend WithEvents CmdSacar As EToolStripButton
    Friend WithEvents CmdSair As EToolStripButton
    Friend WithEvents MenuBotoes As EMenustrip
End Class
