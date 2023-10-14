<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDeposito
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDeposito))
        Me.MenuBotoes = New EcleticaBox.EMenustrip()
        Me.CmdDepositar = New EcleticaBox.EToolStripButton()
        Me.CmdSair = New EcleticaBox.EToolStripButton()
        Me.ELabel1 = New EcleticaBox.ELabel()
        Me.TxtVlrDeposito = New EcleticaBox.EBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LblVlrSaldo = New EcleticaBox.ELabel()
        Me.ELabel2 = New EcleticaBox.ELabel()
        Me.MenuBotoes.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuBotoes
        '
        Me.MenuBotoes.AutoSize = False
        Me.MenuBotoes.CanOverflow = False
        Me.MenuBotoes.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.MenuBotoes.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CmdDepositar, Me.CmdSair})
        Me.MenuBotoes.ItensCentralizados = True
        Me.MenuBotoes.Location = New System.Drawing.Point(0, 211)
        Me.MenuBotoes.Name = "MenuBotoes"
        Me.MenuBotoes.Padding = New System.Windows.Forms.Padding(122, 0, 1, 0)
        Me.MenuBotoes.Size = New System.Drawing.Size(420, 60)
        Me.MenuBotoes.Stretch = True
        Me.MenuBotoes.TabIndex = 9
        Me.MenuBotoes.TabStop = True
        Me.MenuBotoes.Text = "EMenustrip1"
        '
        'CmdDepositar
        '
        Me.CmdDepositar.Font = New System.Drawing.Font("Arial", 8.0!)
        Me.CmdDepositar.ForeColor = System.Drawing.Color.Black
        Me.CmdDepositar.Image = CType(resources.GetObject("CmdDepositar.Image"), System.Drawing.Image)
        Me.CmdDepositar.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.CmdDepositar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.CmdDepositar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.CmdDepositar.Margin = New System.Windows.Forms.Padding(3, 0, 3, 0)
        Me.CmdDepositar.Name = "CmdDepositar"
        Me.CmdDepositar.Size = New System.Drawing.Size(94, 60)
        Me.CmdDepositar.Text = "Realizar &deposito"
        Me.CmdDepositar.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.CmdDepositar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay
        Me.CmdDepositar.ToolTipText = "Cadastre uma conta bancária"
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
        'ELabel1
        '
        Me.ELabel1.AutoSize = True
        Me.ELabel1.BackColor = System.Drawing.Color.Transparent
        Me.ELabel1.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.ELabel1.ForeColor = System.Drawing.Color.Black
        Me.ELabel1.Location = New System.Drawing.Point(114, 40)
        Me.ELabel1.Name = "ELabel1"
        Me.ELabel1.NomeAmigavel = Nothing
        Me.ELabel1.Obrigatorio = False
        Me.ELabel1.Size = New System.Drawing.Size(165, 15)
        Me.ELabel1.TabIndex = 7
        Me.ELabel1.Text = "Qual valor deseja depositar?"
        '
        'TxtVlrDeposito
        '
        Me.TxtVlrDeposito.BackColor = System.Drawing.SystemColors.Window
        Me.TxtVlrDeposito.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtVlrDeposito.CaractereInput = EcleticaBox.EBox.TDados.Caracteres
        Me.TxtVlrDeposito.CaracteresPermitidos = Nothing
        Me.TxtVlrDeposito.CasasDecimais = CType(2, Byte)
        Me.TxtVlrDeposito.Coluna = Nothing
        Me.TxtVlrDeposito.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.TxtVlrDeposito.ForeColor = System.Drawing.Color.Black
        Me.TxtVlrDeposito.FormatacaoObrigatoria = True
        Me.TxtVlrDeposito.Location = New System.Drawing.Point(117, 68)
        Me.TxtVlrDeposito.MaxLength = 50
        Me.TxtVlrDeposito.Name = "TxtVlrDeposito"
        Me.TxtVlrDeposito.NomeAmigavel = Nothing
        Me.TxtVlrDeposito.Obrigatorio = False
        Me.TxtVlrDeposito.PermitirCopiarColar = False
        Me.TxtVlrDeposito.PermitirZerosEsquerda = True
        Me.TxtVlrDeposito.SelecaoNoClique = False
        Me.TxtVlrDeposito.SelecaoNoCliqueApenasValorZerado = False
        Me.TxtVlrDeposito.Size = New System.Drawing.Size(162, 21)
        Me.TxtVlrDeposito.TabIndex = 6
        Me.TxtVlrDeposito.TecladoVirtual = False
        Me.TxtVlrDeposito.TextoDica = Nothing
        Me.TxtVlrDeposito.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico
        Me.TxtVlrDeposito.TransformaMaiusculos = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LblVlrSaldo)
        Me.GroupBox1.Controls.Add(Me.TxtVlrDeposito)
        Me.GroupBox1.Controls.Add(Me.ELabel2)
        Me.GroupBox1.Controls.Add(Me.ELabel1)
        Me.GroupBox1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.SlateGray
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(396, 201)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Transação de depósito"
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
        'FrmDeposito
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(420, 271)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.MenuBotoes)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "FrmDeposito"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Depósito"
        Me.TipoFormulario = EcleticaBox.EForm.TipoForm.FORMULARIO_POPUP
        Me.MenuBotoes.ResumeLayout(False)
        Me.MenuBotoes.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MenuBotoes As EMenustrip
    Friend WithEvents CmdDepositar As EToolStripButton
    Friend WithEvents CmdSair As EToolStripButton
    Friend WithEvents ELabel1 As ELabel
    Friend WithEvents TxtVlrDeposito As EBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents LblVlrSaldo As ELabel
    Friend WithEvents ELabel2 As ELabel
End Class
