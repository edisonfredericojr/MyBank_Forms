namespace MyBank
{
    partial class FrmDeposito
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDeposito));
            this.MenuBotoes = new EcleticaBox.EMenustrip();
            this.CmdDepositar = new EcleticaBox.EToolStripButton();
            this.CmdSair = new EcleticaBox.EToolStripButton();
            this.ELabel1 = new EcleticaBox.ELabel();
            this.TxtVlrDeposito = new EcleticaBox.EBox();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.LblVlrSaldo = new EcleticaBox.ELabel();
            this.ELabel2 = new EcleticaBox.ELabel();
            this.MenuBotoes.SuspendLayout();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuBotoes
            // 
            this.MenuBotoes.AutoSize = false;
            this.MenuBotoes.CanOverflow = false;
            this.MenuBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.MenuBotoes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {this.CmdDepositar, this.CmdSair});
            this.MenuBotoes.ItensCentralizados = true;
            this.MenuBotoes.Location = new System.Drawing.Point(0, 211);
            this.MenuBotoes.Name = "MenuBotoes";
            this.MenuBotoes.Padding = new System.Windows.Forms.Padding(138, 0, 1, 0);
            this.MenuBotoes.Size = new System.Drawing.Size(420, 60);
            this.MenuBotoes.Stretch = true;
            this.MenuBotoes.TabIndex = 1;
            this.MenuBotoes.TabStop = true;
            this.MenuBotoes.Text = "EMenustrip1";
            // 
            // CmdDepositar
            // 
            this.CmdDepositar.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdDepositar.ForeColor = System.Drawing.Color.Black;
            this.CmdDepositar.Image = ((System.Drawing.Image)(resources.GetObject("CmdDepositar.Image")));
            this.CmdDepositar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdDepositar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdDepositar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdDepositar.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdDepositar.Name = "CmdDepositar";
            this.CmdDepositar.Size = new System.Drawing.Size(94, 60);
            this.CmdDepositar.Text = "Realizar &deposito";
            this.CmdDepositar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdDepositar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdDepositar.ToolTipText = "Cadastre uma conta bancária";
            // 
            this.CmdDepositar.Click += new System.EventHandler(this.CmdDepositar_Click);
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
            // ELabel1
            // 
            this.ELabel1.AutoSize = true;
            this.ELabel1.BackColor = System.Drawing.Color.Transparent;
            this.ELabel1.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel1.ForeColor = System.Drawing.Color.Black;
            this.ELabel1.Location = new System.Drawing.Point(114, 40);
            this.ELabel1.Name = "ELabel1";
            this.ELabel1.NomeAmigavel = null;
            this.ELabel1.Obrigatorio = false;
            this.ELabel1.Size = new System.Drawing.Size(165, 15);
            this.ELabel1.TabIndex = 7;
            this.ELabel1.Text = "Qual valor deseja depositar?";
            // 
            // TxtVlrDeposito
            // 
            this.TxtVlrDeposito.BackColor = System.Drawing.SystemColors.Window;
            this.TxtVlrDeposito.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtVlrDeposito.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtVlrDeposito.CaracteresPermitidos = null;
            this.TxtVlrDeposito.CasasDecimais = ((byte)(2));
            this.TxtVlrDeposito.Coluna = null;
            this.TxtVlrDeposito.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtVlrDeposito.ForeColor = System.Drawing.Color.Black;
            this.TxtVlrDeposito.FormatacaoObrigatoria = true;
            this.TxtVlrDeposito.Location = new System.Drawing.Point(117, 68);
            this.TxtVlrDeposito.MaxLength = 50;
            this.TxtVlrDeposito.Name = "TxtVlrDeposito";
            this.TxtVlrDeposito.NomeAmigavel = null;
            this.TxtVlrDeposito.Obrigatorio = false;
            this.TxtVlrDeposito.PermitirCopiarColar = false;
            this.TxtVlrDeposito.PermitirZerosEsquerda = true;
            this.TxtVlrDeposito.SelecaoNoClique = false;
            this.TxtVlrDeposito.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtVlrDeposito.Size = new System.Drawing.Size(162, 21);
            this.TxtVlrDeposito.TabIndex = 0;
            this.TxtVlrDeposito.TecladoVirtual = false;
            this.TxtVlrDeposito.TextoDica = null;
            this.TxtVlrDeposito.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtVlrDeposito.TransformaMaiusculos = false;
            // 
            this.TxtVlrDeposito.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtVlrDeposito_KeyPress);
            // GroupBox1
            // 
            this.GroupBox1.Controls.Add(this.LblVlrSaldo);
            this.GroupBox1.Controls.Add(this.TxtVlrDeposito);
            this.GroupBox1.Controls.Add(this.ELabel2);
            this.GroupBox1.Controls.Add(this.ELabel1);
            this.GroupBox1.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBox1.ForeColor = System.Drawing.Color.SlateGray;
            this.GroupBox1.Location = new System.Drawing.Point(12, 12);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.Size = new System.Drawing.Size(396, 185);
            this.GroupBox1.TabIndex = 0;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "Transação de depósito";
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
            this.LblVlrSaldo.TabIndex = 1;
            this.LblVlrSaldo.Text = "0,00";
            this.LblVlrSaldo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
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
            // FrmDeposito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6.0F, 14.0F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(420, 271);
            this.Controls.Add(this.GroupBox1);
            this.Controls.Add(this.MenuBotoes);
            this.Font = new System.Drawing.Font("Arial", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "FrmDeposito";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Depósito";
            this.TipoFormulario = EcleticaBox.EForm.TipoForm.FORMULARIO_POPUP;
            this.Load += new System.EventHandler(this.FrmDeposito_Load);
            this.MenuBotoes.ResumeLayout(false);
            this.MenuBotoes.PerformLayout();
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        internal EcleticaBox.EMenustrip MenuBotoes;
        internal EcleticaBox.EToolStripButton CmdDepositar;
        internal EcleticaBox.EToolStripButton CmdSair;
        internal EcleticaBox.ELabel ELabel1;
        internal EcleticaBox.EBox TxtVlrDeposito;
        internal System.Windows.Forms.GroupBox GroupBox1;
        internal EcleticaBox.ELabel LblVlrSaldo;
        internal EcleticaBox.ELabel ELabel2;
    }
}
