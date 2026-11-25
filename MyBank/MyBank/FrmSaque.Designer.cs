namespace MyBank
{
    partial class FrmSaque
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSaque));
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.LblVlrSaldo = new EcleticaBox.ELabel();
            this.TxtVlrSaque = new EcleticaBox.EBox();
            this.ELabel2 = new EcleticaBox.ELabel();
            this.ELabel3 = new EcleticaBox.ELabel();
            this.CmdSacar = new EcleticaBox.EToolStripButton();
            this.CmdSair = new EcleticaBox.EToolStripButton();
            this.MenuBotoes = new EcleticaBox.EMenustrip();
            this.GroupBox1.SuspendLayout();
            this.MenuBotoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.LblVlrSaldo);
            this.GroupBox1.Controls.Add(this.TxtVlrSaque);
            this.GroupBox1.Controls.Add(this.ELabel2);
            this.GroupBox1.Controls.Add(this.ELabel3);
            this.GroupBox1.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBox1.ForeColor = System.Drawing.Color.SlateGray;
            this.GroupBox1.Location = new System.Drawing.Point(12, 12);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(396, 185);
            this.GroupBox1.TabIndex = 0;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "Transação de saque";
            // 
            // LblVlrSaldo
            // 
            this.LblVlrSaldo.BackColor = System.Drawing.Color.White;
            this.LblVlrSaldo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LblVlrSaldo.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblVlrSaldo.ForeColor = System.Drawing.Color.Black;
            this.LblVlrSaldo.Location = new System.Drawing.Point(117, 137);
            this.LblVlrSaldo.Name = "LblVlrSaldo";
            this.LblVlrSaldo.NomeAmigavel = null;
            this.LblVlrSaldo.Obrigatorio = false;
            this.LblVlrSaldo.Size = new System.Drawing.Size(162, 23);
            this.LblVlrSaldo.TabIndex = 12;
            this.LblVlrSaldo.Text = "0,00";
            this.LblVlrSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TxtVlrSaque
            // 
            this.TxtVlrSaque.BackColor = System.Drawing.SystemColors.Window;
            this.TxtVlrSaque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtVlrSaque.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtVlrSaque.CaracteresPermitidos = null;
            this.TxtVlrSaque.CasasDecimais = ((byte)(2));
            this.TxtVlrSaque.Coluna = null;
            this.TxtVlrSaque.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtVlrSaque.ForeColor = System.Drawing.Color.Black;
            this.TxtVlrSaque.FormatacaoObrigatoria = true;
            this.TxtVlrSaque.Location = new System.Drawing.Point(117, 68);
            this.TxtVlrSaque.MaxLength = 50;
            this.TxtVlrSaque.Name = "TxtVlrSaque";
            this.TxtVlrSaque.NomeAmigavel = null;
            this.TxtVlrSaque.Obrigatorio = false;
            this.TxtVlrSaque.PermitirCopiarColar = false;
            this.TxtVlrSaque.PermitirZerosEsquerda = true;
            this.TxtVlrSaque.SelecaoNoClique = false;
            this.TxtVlrSaque.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtVlrSaque.Size = new System.Drawing.Size(162, 21);
            this.TxtVlrSaque.TabIndex = 0;
            this.TxtVlrSaque.TecladoVirtual = false;
            this.TxtVlrSaque.TextoDica = null;
            this.TxtVlrSaque.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtVlrSaque.TransformaMaiusculos = false;
            // 
            this.TxtVlrSaque.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtVlrSaque_KeyPress);
            // ELabel2
            // 
            this.ELabel2.AutoSize = true;
            this.ELabel2.BackColor = System.Drawing.Color.Transparent;
            this.ELabel2.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel2.ForeColor = System.Drawing.Color.Black;
            this.ELabel2.Location = new System.Drawing.Point(114, 111);
            this.ELabel2.Name = "ELabel2";
            this.ELabel2.NomeAmigavel = null;
            this.ELabel2.Obrigatorio = false;
            this.ELabel2.Size = new System.Drawing.Size(144, 15);
            this.ELabel2.TabIndex = 11;
            this.ELabel2.Text = "Saldo em conta corrente:";
            // 
            // ELabel3
            // 
            this.ELabel3.AutoSize = true;
            this.ELabel3.BackColor = System.Drawing.Color.Transparent;
            this.ELabel3.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel3.ForeColor = System.Drawing.Color.Black;
            this.ELabel3.Location = new System.Drawing.Point(114, 40);
            this.ELabel3.Name = "ELabel3";
            this.ELabel3.NomeAmigavel = null;
            this.ELabel3.Obrigatorio = false;
            this.ELabel3.Size = new System.Drawing.Size(144, 15);
            this.ELabel3.TabIndex = 7;
            this.ELabel3.Text = "Qual valor deseja sacar?";
            // 
            // CmdSacar
            // 
            this.CmdSacar.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdSacar.ForeColor = System.Drawing.Color.Black;
            this.CmdSacar.Image = ((System.Drawing.Image)(resources.GetObject("CmdSacar.Image")));
            this.CmdSacar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdSacar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdSacar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdSacar.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdSacar.Name = "CmdSacar";
            this.CmdSacar.Size = new System.Drawing.Size(83, 60);
            this.CmdSacar.Text = "Realizar &saque";
            this.CmdSacar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdSacar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdSacar.ToolTipText = "Cadastre uma conta bancária";
            // 
            this.CmdSacar.Click += new System.EventHandler(this.CmdSacar_Click);
            // CmdSair
            // 
            this.CmdSair.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdSair.ForeColor = System.Drawing.Color.Black;
            this.CmdSair.Image = ((System.Drawing.Image)(resources.GetObject("CmdSair.Image")));
            this.CmdSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdSair.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdSair.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdSair.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdSair.Name = "CmdSair";
            this.CmdSair.Size = new System.Drawing.Size(39, 60);
            this.CmdSair.Text = "&Voltar";
            this.CmdSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdSair.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdSair.ToolTipText = "Voltar";
            // 
            this.CmdSair.Click += new System.EventHandler(this.CmdSair_Click);
            // MenuBotoes
            // 
            this.MenuBotoes.AutoSize = false;
            this.MenuBotoes.CanOverflow = false;
            this.MenuBotoes.Dock = System.Windows.Forms.DockStyle.None;
            this.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.MenuBotoes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {this.CmdSacar, this.CmdSair});
            this.MenuBotoes.ItensCentralizados = true;
            this.MenuBotoes.Location = new System.Drawing.Point(0, 211);
            this.MenuBotoes.Name = "MenuBotoes";
            this.MenuBotoes.Padding = new System.Windows.Forms.Padding(141, 0, 1, 0);
            this.MenuBotoes.Size = new System.Drawing.Size(416, 60);
            this.MenuBotoes.Stretch = true;
            this.MenuBotoes.TabIndex = 1;
            this.MenuBotoes.TabStop = true;
            this.MenuBotoes.Text = "EMenustrip1";
            // 
            // FrmSaque
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6.0F, 13.0F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(420, 271);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.MenuBotoes);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "FrmSaque";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Saque";
            this.TipoFormulario = EcleticaBox.EForm.TipoForm.FORMULARIO_POPUP;
            this.Load += new System.EventHandler(this.FrmSaque_Load);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.MenuBotoes.ResumeLayout(false);
            this.MenuBotoes.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        internal System.Windows.Forms.GroupBox GroupBox1;
        internal EcleticaBox.ELabel LblVlrSaldo;
        internal EcleticaBox.EBox TxtVlrSaque;
        internal EcleticaBox.ELabel ELabel2;
        internal EcleticaBox.ELabel ELabel3;
        internal EcleticaBox.EToolStripButton CmdSacar;
        internal EcleticaBox.EToolStripButton CmdSair;
        internal EcleticaBox.EMenustrip MenuBotoes;
    }
}
