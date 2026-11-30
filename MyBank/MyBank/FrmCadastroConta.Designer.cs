namespace MyBank
{
    partial class FrmCadastroConta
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastroConta));
            this.GrpContasBancarias = new System.Windows.Forms.GroupBox();
            this.GrpDadosBancarios = new System.Windows.Forms.GroupBox();
            this.TxtAgencia = new EcleticaBox.EBox();
            this.ELabel14 = new EcleticaBox.ELabel();
            this.CmbTipoCliente = new EcleticaBox.ECombo();
            this.ELabel13 = new EcleticaBox.ELabel();
            this.CmbTipoConta = new EcleticaBox.ECombo();
            this.LblNumeroConta = new EcleticaBox.ELabel();
            this.ELabel1 = new EcleticaBox.ELabel();
            this.ELabel19 = new EcleticaBox.ELabel();
            this.GrpEndereco = new System.Windows.Forms.GroupBox();
            this.CmbEstado = new EcleticaBox.ECombo();
            this.ELabel10 = new EcleticaBox.ELabel();
            this.TxtCidade = new EcleticaBox.EBox();
            this.ELabel9 = new EcleticaBox.ELabel();
            this.TxtBairro = new EcleticaBox.EBox();
            this.ELabel8 = new EcleticaBox.ELabel();
            this.TxtReferencia = new EcleticaBox.EBox();
            this.ELabel7 = new EcleticaBox.ELabel();
            this.TxtComplemento = new EcleticaBox.EBox();
            this.ELabel6 = new EcleticaBox.ELabel();
            this.TxtNumero = new EcleticaBox.EBox();
            this.ELabel4 = new EcleticaBox.ELabel();
            this.TxtCep = new EcleticaBox.EBox();
            this.TxtEndereco = new EcleticaBox.EBox();
            this.ELabel5 = new EcleticaBox.ELabel();
            this.LblLogradouro = new EcleticaBox.ELabel();
            this.GrpDadosPessoais = new System.Windows.Forms.GroupBox();
            this.TxtCelular = new EcleticaBox.EBox();
            this.ELabel12 = new EcleticaBox.ELabel();
            this.LblCpf = new EcleticaBox.ELabel();
            this.LblCNPJ = new EcleticaBox.ELabel();
            this.OptCnpj = new EcleticaBox.ERadioButton(this.components);
            this.TxtTelefone = new EcleticaBox.EBox();
            this.OptCpf = new EcleticaBox.ERadioButton(this.components);
            this.ELabel11 = new EcleticaBox.ELabel();
            this.TxtEmail = new EcleticaBox.EBox();
            this.ELabel3 = new EcleticaBox.ELabel();
            this.GrpFoto = new System.Windows.Forms.GroupBox();
            this.PicFoto = new System.Windows.Forms.PictureBox();
            this.TxtNome = new EcleticaBox.EBox();
            this.TxtCpf = new EcleticaBox.EBox();
            this.LblNome = new EcleticaBox.ELabel();
            this.LblRazaoSocial = new EcleticaBox.ELabel();
            this.CmbNumeroConta = new EcleticaBox.ECombo();
            this.ELabel2 = new EcleticaBox.ELabel();
            this.LstExtrato = new EcleticaBox.EListView();
            this.Data = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Valor = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TipoTransacao = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Saldo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.GrpExtratoBancario = new System.Windows.Forms.GroupBox();
            this.MenuBotoes = new EcleticaBox.EMenustrip();
            this.CmdNovoCadastro = new EcleticaBox.EToolStripButton();
            this.CmdCadastrarConta = new EcleticaBox.EToolStripButton();
            this.CmdExcluirCadastro = new EcleticaBox.EToolStripButton();
            this.CmdDepositar = new EcleticaBox.EToolStripButton();
            this.CmdSacar = new EcleticaBox.EToolStripButton();
            this.CmdImprimir = new EcleticaBox.EToolStripButton();
            this.CmdSair = new EcleticaBox.EToolStripButton();
            this.GrpContasBancarias.SuspendLayout();
            this.GrpDadosBancarios.SuspendLayout();
            this.GrpEndereco.SuspendLayout();
            this.GrpDadosPessoais.SuspendLayout();
            this.GrpFoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicFoto)).BeginInit();
            this.GrpExtratoBancario.SuspendLayout();
            this.MenuBotoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrpContasBancarias
            // 
            this.GrpContasBancarias.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.GrpContasBancarias.Controls.Add(this.GrpDadosBancarios);
            this.GrpContasBancarias.Controls.Add(this.GrpEndereco);
            this.GrpContasBancarias.Controls.Add(this.GrpDadosPessoais);
            this.GrpContasBancarias.Controls.Add(this.CmbNumeroConta);
            this.GrpContasBancarias.Controls.Add(this.ELabel2);
            this.GrpContasBancarias.Font = new System.Drawing.Font("Arial", 12.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpContasBancarias.ForeColor = System.Drawing.Color.SlateGray;
            this.GrpContasBancarias.Location = new System.Drawing.Point(14, 26);
            this.GrpContasBancarias.Name = "GrpContasBancarias";
            this.GrpContasBancarias.Padding = new System.Windows.Forms.Padding(5);
            this.GrpContasBancarias.Size = new System.Drawing.Size(958, 628);
            this.GrpContasBancarias.TabIndex = 1;
            this.GrpContasBancarias.TabStop = false;
            this.GrpContasBancarias.Text = "Cadastro de contas bancárias";
            // 
            // GrpDadosBancarios
            // 
            this.GrpDadosBancarios.Controls.Add(this.TxtAgencia);
            this.GrpDadosBancarios.Controls.Add(this.ELabel14);
            this.GrpDadosBancarios.Controls.Add(this.CmbTipoCliente);
            this.GrpDadosBancarios.Controls.Add(this.ELabel13);
            this.GrpDadosBancarios.Controls.Add(this.CmbTipoConta);
            this.GrpDadosBancarios.Controls.Add(this.LblNumeroConta);
            this.GrpDadosBancarios.Controls.Add(this.ELabel1);
            this.GrpDadosBancarios.Controls.Add(this.ELabel19);
            this.GrpDadosBancarios.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpDadosBancarios.ForeColor = System.Drawing.Color.SlateGray;
            this.GrpDadosBancarios.Location = new System.Drawing.Point(15, 72);
            this.GrpDadosBancarios.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.GrpDadosBancarios.Name = "GrpDadosBancarios";
            this.GrpDadosBancarios.Size = new System.Drawing.Size(928, 116);
            this.GrpDadosBancarios.TabIndex = 1;
            this.GrpDadosBancarios.TabStop = false;
            this.GrpDadosBancarios.Text = "Dados bancários";
            // 
            // TxtAgencia
            // 
            this.TxtAgencia.BackColor = System.Drawing.SystemColors.Window;
            this.TxtAgencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtAgencia.CaractereInput = EcleticaBox.EBox.TDados.Numeros;
            this.TxtAgencia.CaracteresPermitidos = null;
            this.TxtAgencia.CasasDecimais = ((byte)(2));
            this.TxtAgencia.Coluna = null;
            this.TxtAgencia.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtAgencia.ForeColor = System.Drawing.Color.Black;
            this.TxtAgencia.FormatacaoObrigatoria = true;
            this.TxtAgencia.Location = new System.Drawing.Point(636, 75);
            this.TxtAgencia.MaxLength = 4;
            this.TxtAgencia.Name = "TxtAgencia";
            this.TxtAgencia.NomeAmigavel = "Agência";
            this.TxtAgencia.Obrigatorio = false;
            this.TxtAgencia.PermitirCopiarColar = false;
            this.TxtAgencia.PermitirZerosEsquerda = true;
            this.TxtAgencia.SelecaoNoClique = false;
            this.TxtAgencia.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtAgencia.Size = new System.Drawing.Size(167, 21);
            this.TxtAgencia.TabIndex = 3;
            this.TxtAgencia.TecladoVirtual = false;
            this.TxtAgencia.TextoDica = null;
            this.TxtAgencia.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtAgencia.TransformaMaiusculos = false;
            // 
            // ELabel14
            // 
            this.ELabel14.AutoSize = true;
            this.ELabel14.BackColor = System.Drawing.Color.Transparent;
            this.ELabel14.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel14.ForeColor = System.Drawing.Color.Black;
            this.ELabel14.Location = new System.Drawing.Point(575, 77);
            this.ELabel14.Name = "ELabel14";
            this.ELabel14.NomeAmigavel = null;
            this.ELabel14.Obrigatorio = false;
            this.ELabel14.Size = new System.Drawing.Size(51, 15);
            this.ELabel14.TabIndex = 0;
            this.ELabel14.Text = "Agência";
            this.ELabel14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CmbTipoCliente
            // 
            this.CmbTipoCliente.BackColor = System.Drawing.Color.White;
            this.CmbTipoCliente.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres;
            this.CmbTipoCliente.Coluna = null;
            this.CmbTipoCliente.DisplayMember = "Value";
            this.CmbTipoCliente.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbTipoCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoCliente.ExibirBotaoRefresh = false;
            this.CmbTipoCliente.Font = new System.Drawing.Font("Arial", 9.0F);
            this.CmbTipoCliente.ForeColor = System.Drawing.Color.Black;
            this.CmbTipoCliente.FormattingEnabled = true;
            this.CmbTipoCliente.ItemHeight = 15;
            this.CmbTipoCliente.Items.AddRange(new object[] {"", "BRONZE", "PRATA", "OURO", "DIAMANTE"});
            this.CmbTipoCliente.Location = new System.Drawing.Point(636, 34);
            this.CmbTipoCliente.MaxLength = 50;
            this.CmbTipoCliente.Name = "CmbTipoCliente";
            this.CmbTipoCliente.NomeAmigavel = "Tipo de cliente";
            this.CmbTipoCliente.Obrigatorio = false;
            this.CmbTipoCliente.Size = new System.Drawing.Size(167, 21);
            this.CmbTipoCliente.TabIndex = 2;
            this.CmbTipoCliente.ValueMember = "Key";
            // 
            // ELabel13
            // 
            this.ELabel13.AutoSize = true;
            this.ELabel13.BackColor = System.Drawing.Color.Transparent;
            this.ELabel13.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel13.ForeColor = System.Drawing.Color.Black;
            this.ELabel13.Location = new System.Drawing.Point(539, 37);
            this.ELabel13.Name = "ELabel13";
            this.ELabel13.NomeAmigavel = null;
            this.ELabel13.Obrigatorio = false;
            this.ELabel13.Size = new System.Drawing.Size(87, 15);
            this.ELabel13.TabIndex = 0;
            this.ELabel13.Text = "Tipo de cliente";
            this.ELabel13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CmbTipoConta
            // 
            this.CmbTipoConta.BackColor = System.Drawing.Color.White;
            this.CmbTipoConta.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres;
            this.CmbTipoConta.Coluna = null;
            this.CmbTipoConta.DisplayMember = "Value";
            this.CmbTipoConta.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbTipoConta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTipoConta.ExibirBotaoRefresh = false;
            this.CmbTipoConta.Font = new System.Drawing.Font("Arial", 9.0F);
            this.CmbTipoConta.ForeColor = System.Drawing.Color.Black;
            this.CmbTipoConta.FormattingEnabled = true;
            this.CmbTipoConta.ItemHeight = 15;
            this.CmbTipoConta.Items.AddRange(new object[] {"", "CORRENTE", "POUPANÇA"});
            this.CmbTipoConta.Location = new System.Drawing.Point(141, 34);
            this.CmbTipoConta.MaxLength = 50;
            this.CmbTipoConta.Name = "CmbTipoConta";
            this.CmbTipoConta.NomeAmigavel = "Tipo de conta";
            this.CmbTipoConta.Obrigatorio = false;
            this.CmbTipoConta.Size = new System.Drawing.Size(163, 21);
            this.CmbTipoConta.TabIndex = 0;
            this.CmbTipoConta.ValueMember = "Key";
            // 
            // LblNumeroConta
            // 
            this.LblNumeroConta.BackColor = System.Drawing.Color.White;
            this.LblNumeroConta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblNumeroConta.Enabled = false;
            this.LblNumeroConta.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblNumeroConta.ForeColor = System.Drawing.Color.Black;
            this.LblNumeroConta.Location = new System.Drawing.Point(141, 73);
            this.LblNumeroConta.Name = "LblNumeroConta";
            this.LblNumeroConta.NomeAmigavel = null;
            this.LblNumeroConta.Obrigatorio = false;
            this.LblNumeroConta.Size = new System.Drawing.Size(163, 23);
            this.LblNumeroConta.TabIndex = 1;
            this.LblNumeroConta.Text = "Não Cadastrada";
            this.LblNumeroConta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ELabel1
            // 
            this.ELabel1.AutoSize = true;
            this.ELabel1.BackColor = System.Drawing.Color.Transparent;
            this.ELabel1.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel1.ForeColor = System.Drawing.Color.Black;
            this.ELabel1.Location = new System.Drawing.Point(61, 77);
            this.ELabel1.Name = "ELabel1";
            this.ELabel1.NomeAmigavel = null;
            this.ELabel1.Obrigatorio = false;
            this.ELabel1.Size = new System.Drawing.Size(70, 15);
            this.ELabel1.TabIndex = 0;
            this.ELabel1.Text = "Nº da conta";
            this.ELabel1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ELabel19
            // 
            this.ELabel19.AutoSize = true;
            this.ELabel19.BackColor = System.Drawing.Color.Transparent;
            this.ELabel19.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel19.ForeColor = System.Drawing.Color.Black;
            this.ELabel19.Location = new System.Drawing.Point(50, 37);
            this.ELabel19.Name = "ELabel19";
            this.ELabel19.NomeAmigavel = null;
            this.ELabel19.Obrigatorio = false;
            this.ELabel19.Size = new System.Drawing.Size(81, 15);
            this.ELabel19.TabIndex = 0;
            this.ELabel19.Text = "Tipo de conta";
            this.ELabel19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // GrpEndereco
            // 
            this.GrpEndereco.Controls.Add(this.CmbEstado);
            this.GrpEndereco.Controls.Add(this.ELabel10);
            this.GrpEndereco.Controls.Add(this.TxtCidade);
            this.GrpEndereco.Controls.Add(this.ELabel9);
            this.GrpEndereco.Controls.Add(this.TxtBairro);
            this.GrpEndereco.Controls.Add(this.ELabel8);
            this.GrpEndereco.Controls.Add(this.TxtReferencia);
            this.GrpEndereco.Controls.Add(this.ELabel7);
            this.GrpEndereco.Controls.Add(this.TxtComplemento);
            this.GrpEndereco.Controls.Add(this.ELabel6);
            this.GrpEndereco.Controls.Add(this.TxtNumero);
            this.GrpEndereco.Controls.Add(this.ELabel4);
            this.GrpEndereco.Controls.Add(this.TxtCep);
            this.GrpEndereco.Controls.Add(this.TxtEndereco);
            this.GrpEndereco.Controls.Add(this.ELabel5);
            this.GrpEndereco.Controls.Add(this.LblLogradouro);
            this.GrpEndereco.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpEndereco.ForeColor = System.Drawing.Color.SlateGray;
            this.GrpEndereco.Location = new System.Drawing.Point(15, 413);
            this.GrpEndereco.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.GrpEndereco.Name = "GrpEndereco";
            this.GrpEndereco.Size = new System.Drawing.Size(928, 198);
            this.GrpEndereco.TabIndex = 3;
            this.GrpEndereco.TabStop = false;
            this.GrpEndereco.Text = "Endereço";
            // 
            // CmbEstado
            // 
            this.CmbEstado.BackColor = System.Drawing.Color.White;
            this.CmbEstado.CaractereInput = EcleticaBox.ECombo.TDados.Caracteres;
            this.CmbEstado.Coluna = null;
            this.CmbEstado.DisplayMember = "Value";
            this.CmbEstado.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbEstado.ExibirBotaoRefresh = false;
            this.CmbEstado.Font = new System.Drawing.Font("Arial", 9.0F);
            this.CmbEstado.ForeColor = System.Drawing.Color.Black;
            this.CmbEstado.FormattingEnabled = true;
            this.CmbEstado.ItemHeight = 15;
            this.CmbEstado.Items.AddRange(new object[] {"", "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MT", "MA", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO"});
            this.CmbEstado.Location = new System.Drawing.Point(636, 162);
            this.CmbEstado.MaxLength = 2;
            this.CmbEstado.Name = "CmbEstado";
            this.CmbEstado.NomeAmigavel = "Estado";
            this.CmbEstado.Obrigatorio = true;
            this.CmbEstado.Size = new System.Drawing.Size(75, 21);
            this.CmbEstado.TabIndex = 7;
            this.CmbEstado.ValueMember = "Key";
            // 
            // ELabel10
            // 
            this.ELabel10.AutoSize = true;
            this.ELabel10.BackColor = System.Drawing.Color.Transparent;
            this.ELabel10.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel10.ForeColor = System.Drawing.Color.Black;
            this.ELabel10.Location = new System.Drawing.Point(580, 165);
            this.ELabel10.Name = "ELabel10";
            this.ELabel10.NomeAmigavel = null;
            this.ELabel10.Obrigatorio = false;
            this.ELabel10.Size = new System.Drawing.Size(46, 15);
            this.ELabel10.TabIndex = 0;
            this.ELabel10.Text = "Estado";
            this.ELabel10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtCidade
            // 
            this.TxtCidade.BackColor = System.Drawing.SystemColors.Window;
            this.TxtCidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCidade.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtCidade.CaracteresPermitidos = null;
            this.TxtCidade.CasasDecimais = ((byte)(2));
            this.TxtCidade.Coluna = null;
            this.TxtCidade.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtCidade.ForeColor = System.Drawing.Color.Black;
            this.TxtCidade.FormatacaoObrigatoria = true;
            this.TxtCidade.Location = new System.Drawing.Point(636, 119);
            this.TxtCidade.MaxLength = 50;
            this.TxtCidade.Name = "TxtCidade";
            this.TxtCidade.NomeAmigavel = "Cidade";
            this.TxtCidade.Obrigatorio = true;
            this.TxtCidade.PermitirCopiarColar = false;
            this.TxtCidade.PermitirZerosEsquerda = true;
            this.TxtCidade.SelecaoNoClique = false;
            this.TxtCidade.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtCidade.Size = new System.Drawing.Size(272, 21);
            this.TxtCidade.TabIndex = 6;
            this.TxtCidade.TecladoVirtual = false;
            this.TxtCidade.TextoDica = null;
            this.TxtCidade.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtCidade.TransformaMaiusculos = false;
            // 
            // ELabel9
            // 
            this.ELabel9.AutoSize = true;
            this.ELabel9.BackColor = System.Drawing.Color.Transparent;
            this.ELabel9.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel9.ForeColor = System.Drawing.Color.Black;
            this.ELabel9.Location = new System.Drawing.Point(579, 121);
            this.ELabel9.Name = "ELabel9";
            this.ELabel9.NomeAmigavel = null;
            this.ELabel9.Obrigatorio = false;
            this.ELabel9.Size = new System.Drawing.Size(47, 15);
            this.ELabel9.TabIndex = 0;
            this.ELabel9.Text = "Cidade";
            this.ELabel9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBairro
            // 
            this.TxtBairro.BackColor = System.Drawing.SystemColors.Window;
            this.TxtBairro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtBairro.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtBairro.CaracteresPermitidos = null;
            this.TxtBairro.CasasDecimais = ((byte)(2));
            this.TxtBairro.Coluna = null;
            this.TxtBairro.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtBairro.ForeColor = System.Drawing.Color.Black;
            this.TxtBairro.FormatacaoObrigatoria = true;
            this.TxtBairro.Location = new System.Drawing.Point(636, 75);
            this.TxtBairro.MaxLength = 50;
            this.TxtBairro.Name = "TxtBairro";
            this.TxtBairro.NomeAmigavel = "Bairro";
            this.TxtBairro.Obrigatorio = true;
            this.TxtBairro.PermitirCopiarColar = false;
            this.TxtBairro.PermitirZerosEsquerda = true;
            this.TxtBairro.SelecaoNoClique = false;
            this.TxtBairro.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtBairro.Size = new System.Drawing.Size(272, 21);
            this.TxtBairro.TabIndex = 5;
            this.TxtBairro.TecladoVirtual = false;
            this.TxtBairro.TextoDica = null;
            this.TxtBairro.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtBairro.TransformaMaiusculos = false;
            // 
            // ELabel8
            // 
            this.ELabel8.AutoSize = true;
            this.ELabel8.BackColor = System.Drawing.Color.Transparent;
            this.ELabel8.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel8.ForeColor = System.Drawing.Color.Black;
            this.ELabel8.Location = new System.Drawing.Point(586, 77);
            this.ELabel8.Name = "ELabel8";
            this.ELabel8.NomeAmigavel = null;
            this.ELabel8.Obrigatorio = false;
            this.ELabel8.Size = new System.Drawing.Size(40, 15);
            this.ELabel8.TabIndex = 0;
            this.ELabel8.Text = "Bairro";
            this.ELabel8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtReferencia
            // 
            this.TxtReferencia.BackColor = System.Drawing.SystemColors.Window;
            this.TxtReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtReferencia.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtReferencia.CaracteresPermitidos = null;
            this.TxtReferencia.CasasDecimais = ((byte)(2));
            this.TxtReferencia.Coluna = null;
            this.TxtReferencia.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtReferencia.ForeColor = System.Drawing.Color.Black;
            this.TxtReferencia.FormatacaoObrigatoria = true;
            this.TxtReferencia.Location = new System.Drawing.Point(141, 163);
            this.TxtReferencia.MaxLength = 50;
            this.TxtReferencia.Name = "TxtReferencia";
            this.TxtReferencia.NomeAmigavel = "Referência";
            this.TxtReferencia.Obrigatorio = false;
            this.TxtReferencia.PermitirCopiarColar = false;
            this.TxtReferencia.PermitirZerosEsquerda = true;
            this.TxtReferencia.SelecaoNoClique = false;
            this.TxtReferencia.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtReferencia.Size = new System.Drawing.Size(401, 21);
            this.TxtReferencia.TabIndex = 4;
            this.TxtReferencia.TecladoVirtual = false;
            this.TxtReferencia.TextoDica = null;
            this.TxtReferencia.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtReferencia.TransformaMaiusculos = false;
            // 
            // ELabel7
            // 
            this.ELabel7.AutoSize = true;
            this.ELabel7.BackColor = System.Drawing.Color.Transparent;
            this.ELabel7.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel7.ForeColor = System.Drawing.Color.Black;
            this.ELabel7.Location = new System.Drawing.Point(64, 165);
            this.ELabel7.Name = "ELabel7";
            this.ELabel7.NomeAmigavel = null;
            this.ELabel7.Obrigatorio = false;
            this.ELabel7.Size = new System.Drawing.Size(67, 15);
            this.ELabel7.TabIndex = 0;
            this.ELabel7.Text = "Referência";
            this.ELabel7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtComplemento
            // 
            this.TxtComplemento.BackColor = System.Drawing.SystemColors.Window;
            this.TxtComplemento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtComplemento.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtComplemento.CaracteresPermitidos = null;
            this.TxtComplemento.CasasDecimais = ((byte)(2));
            this.TxtComplemento.Coluna = null;
            this.TxtComplemento.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtComplemento.ForeColor = System.Drawing.Color.Black;
            this.TxtComplemento.FormatacaoObrigatoria = true;
            this.TxtComplemento.Location = new System.Drawing.Point(335, 119);
            this.TxtComplemento.MaxLength = 50;
            this.TxtComplemento.Name = "TxtComplemento";
            this.TxtComplemento.NomeAmigavel = "Complemento";
            this.TxtComplemento.Obrigatorio = false;
            this.TxtComplemento.PermitirCopiarColar = false;
            this.TxtComplemento.PermitirZerosEsquerda = true;
            this.TxtComplemento.SelecaoNoClique = false;
            this.TxtComplemento.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtComplemento.Size = new System.Drawing.Size(207, 21);
            this.TxtComplemento.TabIndex = 3;
            this.TxtComplemento.TecladoVirtual = false;
            this.TxtComplemento.TextoDica = null;
            this.TxtComplemento.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtComplemento.TransformaMaiusculos = false;
            // 
            // ELabel6
            // 
            this.ELabel6.AutoSize = true;
            this.ELabel6.BackColor = System.Drawing.Color.Transparent;
            this.ELabel6.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel6.ForeColor = System.Drawing.Color.Black;
            this.ELabel6.Location = new System.Drawing.Point(239, 121);
            this.ELabel6.Name = "ELabel6";
            this.ELabel6.NomeAmigavel = null;
            this.ELabel6.Obrigatorio = false;
            this.ELabel6.Size = new System.Drawing.Size(86, 15);
            this.ELabel6.TabIndex = 0;
            this.ELabel6.Text = "Complemento";
            this.ELabel6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtNumero
            // 
            this.TxtNumero.BackColor = System.Drawing.SystemColors.Window;
            this.TxtNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtNumero.CaractereInput = EcleticaBox.EBox.TDados.Numeros;
            this.TxtNumero.CaracteresPermitidos = null;
            this.TxtNumero.CasasDecimais = ((byte)(2));
            this.TxtNumero.Coluna = null;
            this.TxtNumero.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtNumero.ForeColor = System.Drawing.Color.Black;
            this.TxtNumero.FormatacaoObrigatoria = true;
            this.TxtNumero.Location = new System.Drawing.Point(141, 119);
            this.TxtNumero.MaxLength = 50;
            this.TxtNumero.Name = "TxtNumero";
            this.TxtNumero.NomeAmigavel = "Número";
            this.TxtNumero.Obrigatorio = true;
            this.TxtNumero.PermitirCopiarColar = false;
            this.TxtNumero.PermitirZerosEsquerda = true;
            this.TxtNumero.SelecaoNoClique = false;
            this.TxtNumero.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtNumero.Size = new System.Drawing.Size(77, 21);
            this.TxtNumero.TabIndex = 2;
            this.TxtNumero.TecladoVirtual = false;
            this.TxtNumero.TextoDica = null;
            this.TxtNumero.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtNumero.TransformaMaiusculos = false;
            // 
            // ELabel4
            // 
            this.ELabel4.AutoSize = true;
            this.ELabel4.BackColor = System.Drawing.Color.Transparent;
            this.ELabel4.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel4.ForeColor = System.Drawing.Color.Black;
            this.ELabel4.Location = new System.Drawing.Point(79, 121);
            this.ELabel4.Name = "ELabel4";
            this.ELabel4.NomeAmigavel = null;
            this.ELabel4.Obrigatorio = false;
            this.ELabel4.Size = new System.Drawing.Size(52, 15);
            this.ELabel4.TabIndex = 0;
            this.ELabel4.Text = "Número";
            this.ELabel4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtCep
            // 
            this.TxtCep.BackColor = System.Drawing.SystemColors.Window;
            this.TxtCep.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCep.CaractereInput = EcleticaBox.EBox.TDados.Cep;
            this.TxtCep.CaracteresPermitidos = null;
            this.TxtCep.CasasDecimais = ((byte)(2));
            this.TxtCep.Coluna = null;
            this.TxtCep.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtCep.ForeColor = System.Drawing.Color.Black;
            this.TxtCep.FormatacaoObrigatoria = true;
            this.TxtCep.Location = new System.Drawing.Point(141, 35);
            this.TxtCep.MaxLength = 9;
            this.TxtCep.Name = "TxtCep";
            this.TxtCep.NomeAmigavel = "CEP";
            this.TxtCep.Obrigatorio = true;
            this.TxtCep.PermitirCopiarColar = false;
            this.TxtCep.PermitirZerosEsquerda = true;
            this.TxtCep.SelecaoNoClique = false;
            this.TxtCep.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtCep.Size = new System.Drawing.Size(163, 21);
            this.TxtCep.TabIndex = 0;
            this.TxtCep.TecladoVirtual = false;
            this.TxtCep.TextoDica = null;
            this.TxtCep.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtCep.TransformaMaiusculos = false;
            // 
            // TxtEndereco
            // 
            this.TxtEndereco.BackColor = System.Drawing.SystemColors.Window;
            this.TxtEndereco.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtEndereco.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtEndereco.CaracteresPermitidos = null;
            this.TxtEndereco.CasasDecimais = ((byte)(2));
            this.TxtEndereco.Coluna = null;
            this.TxtEndereco.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtEndereco.ForeColor = System.Drawing.Color.Black;
            this.TxtEndereco.FormatacaoObrigatoria = true;
            this.TxtEndereco.Location = new System.Drawing.Point(141, 75);
            this.TxtEndereco.MaxLength = 50;
            this.TxtEndereco.Name = "TxtEndereco";
            this.TxtEndereco.NomeAmigavel = "Endereço";
            this.TxtEndereco.Obrigatorio = true;
            this.TxtEndereco.PermitirCopiarColar = false;
            this.TxtEndereco.PermitirZerosEsquerda = true;
            this.TxtEndereco.SelecaoNoClique = false;
            this.TxtEndereco.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtEndereco.Size = new System.Drawing.Size(401, 21);
            this.TxtEndereco.TabIndex = 1;
            this.TxtEndereco.TecladoVirtual = false;
            this.TxtEndereco.TextoDica = null;
            this.TxtEndereco.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtEndereco.TransformaMaiusculos = false;
            // 
            // ELabel5
            // 
            this.ELabel5.AutoSize = true;
            this.ELabel5.BackColor = System.Drawing.Color.Transparent;
            this.ELabel5.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel5.ForeColor = System.Drawing.Color.Black;
            this.ELabel5.Location = new System.Drawing.Point(99, 37);
            this.ELabel5.Name = "ELabel5";
            this.ELabel5.NomeAmigavel = null;
            this.ELabel5.Obrigatorio = false;
            this.ELabel5.Size = new System.Drawing.Size(32, 15);
            this.ELabel5.TabIndex = 0;
            this.ELabel5.Text = "CEP";
            this.ELabel5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblLogradouro
            // 
            this.LblLogradouro.AutoSize = true;
            this.LblLogradouro.BackColor = System.Drawing.Color.Transparent;
            this.LblLogradouro.Font = new System.Drawing.Font("Arial", 9.0F);
            this.LblLogradouro.ForeColor = System.Drawing.Color.Black;
            this.LblLogradouro.Location = new System.Drawing.Point(71, 77);
            this.LblLogradouro.Name = "LblLogradouro";
            this.LblLogradouro.NomeAmigavel = null;
            this.LblLogradouro.Obrigatorio = false;
            this.LblLogradouro.Size = new System.Drawing.Size(60, 15);
            this.LblLogradouro.TabIndex = 0;
            this.LblLogradouro.Text = "Endereço";
            this.LblLogradouro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // GrpDadosPessoais
            // 
            this.GrpDadosPessoais.Controls.Add(this.TxtCelular);
            this.GrpDadosPessoais.Controls.Add(this.ELabel12);
            this.GrpDadosPessoais.Controls.Add(this.LblCpf);
            this.GrpDadosPessoais.Controls.Add(this.LblCNPJ);
            this.GrpDadosPessoais.Controls.Add(this.OptCnpj);
            this.GrpDadosPessoais.Controls.Add(this.TxtTelefone);
            this.GrpDadosPessoais.Controls.Add(this.OptCpf);
            this.GrpDadosPessoais.Controls.Add(this.ELabel11);
            this.GrpDadosPessoais.Controls.Add(this.TxtEmail);
            this.GrpDadosPessoais.Controls.Add(this.ELabel3);
            this.GrpDadosPessoais.Controls.Add(this.GrpFoto);
            this.GrpDadosPessoais.Controls.Add(this.TxtNome);
            this.GrpDadosPessoais.Controls.Add(this.TxtCpf);
            this.GrpDadosPessoais.Controls.Add(this.LblNome);
            this.GrpDadosPessoais.Controls.Add(this.LblRazaoSocial);
            this.GrpDadosPessoais.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpDadosPessoais.ForeColor = System.Drawing.Color.SlateGray;
            this.GrpDadosPessoais.Location = new System.Drawing.Point(15, 198);
            this.GrpDadosPessoais.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.GrpDadosPessoais.Name = "GrpDadosPessoais";
            this.GrpDadosPessoais.Size = new System.Drawing.Size(928, 205);
            this.GrpDadosPessoais.TabIndex = 2;
            this.GrpDadosPessoais.TabStop = false;
            this.GrpDadosPessoais.Text = "Dados pessoais";
            // 
            // TxtCelular
            // 
            this.TxtCelular.BackColor = System.Drawing.SystemColors.Window;
            this.TxtCelular.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCelular.CaractereInput = EcleticaBox.EBox.TDados.NumerosUnsigned;
            this.TxtCelular.CaracteresPermitidos = null;
            this.TxtCelular.CasasDecimais = ((byte)(2));
            this.TxtCelular.Coluna = null;
            this.TxtCelular.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtCelular.ForeColor = System.Drawing.Color.Black;
            this.TxtCelular.FormatacaoObrigatoria = true;
            this.TxtCelular.Location = new System.Drawing.Point(379, 167);
            this.TxtCelular.MaxLength = 11;
            this.TxtCelular.Name = "TxtCelular";
            this.TxtCelular.NomeAmigavel = "Número de celular";
            this.TxtCelular.Obrigatorio = true;
            this.TxtCelular.PermitirCopiarColar = false;
            this.TxtCelular.PermitirZerosEsquerda = true;
            this.TxtCelular.SelecaoNoClique = false;
            this.TxtCelular.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtCelular.Size = new System.Drawing.Size(163, 21);
            this.TxtCelular.TabIndex = 5;
            this.TxtCelular.TecladoVirtual = false;
            this.TxtCelular.TextoDica = null;
            this.TxtCelular.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtCelular.TransformaMaiusculos = false;
            // 
            // ELabel12
            // 
            this.ELabel12.AutoSize = true;
            this.ELabel12.BackColor = System.Drawing.Color.Transparent;
            this.ELabel12.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel12.ForeColor = System.Drawing.Color.Black;
            this.ELabel12.Location = new System.Drawing.Point(322, 169);
            this.ELabel12.Name = "ELabel12";
            this.ELabel12.NomeAmigavel = null;
            this.ELabel12.Obrigatorio = false;
            this.ELabel12.Size = new System.Drawing.Size(47, 15);
            this.ELabel12.TabIndex = 0;
            this.ELabel12.Text = "Celular";
            this.ELabel12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblCpf
            // 
            this.LblCpf.AutoSize = true;
            this.LblCpf.BackColor = System.Drawing.Color.Transparent;
            this.LblCpf.Enabled = false;
            this.LblCpf.Font = new System.Drawing.Font("Arial", 9.0F);
            this.LblCpf.ForeColor = System.Drawing.Color.Black;
            this.LblCpf.Location = new System.Drawing.Point(332, 37);
            this.LblCpf.Name = "LblCpf";
            this.LblCpf.NomeAmigavel = null;
            this.LblCpf.Obrigatorio = false;
            this.LblCpf.Size = new System.Drawing.Size(31, 15);
            this.LblCpf.TabIndex = 0;
            this.LblCpf.Text = "CPF";
            this.LblCpf.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LblCpf.Visible = false;
            // 
            // LblCNPJ
            // 
            this.LblCNPJ.AutoSize = true;
            this.LblCNPJ.BackColor = System.Drawing.Color.Transparent;
            this.LblCNPJ.Enabled = false;
            this.LblCNPJ.Font = new System.Drawing.Font("Arial", 9.0F);
            this.LblCNPJ.ForeColor = System.Drawing.Color.Black;
            this.LblCNPJ.Location = new System.Drawing.Point(324, 37);
            this.LblCNPJ.Name = "LblCNPJ";
            this.LblCNPJ.NomeAmigavel = null;
            this.LblCNPJ.Obrigatorio = false;
            this.LblCNPJ.Size = new System.Drawing.Size(39, 15);
            this.LblCNPJ.TabIndex = 0;
            this.LblCNPJ.Text = "CNPJ";
            this.LblCNPJ.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LblCNPJ.Visible = false;
            // 
            // OptCnpj
            // 
            this.OptCnpj.AutoSize = true;
            this.OptCnpj.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptCnpj.ForeColor = System.Drawing.Color.Black;
            this.OptCnpj.ImagemCheckOff = ((System.Drawing.Image)(resources.GetObject("OptCnpj.ImagemCheckOff")));
            this.OptCnpj.ImagemCheckOn = ((System.Drawing.Image)(resources.GetObject("OptCnpj.ImagemCheckOn")));
            this.OptCnpj.Location = new System.Drawing.Point(71, 34);
            this.OptCnpj.Name = "OptCnpj";
            this.OptCnpj.Size = new System.Drawing.Size(57, 20);
            this.OptCnpj.TabIndex = 1;
            this.OptCnpj.Text = "CNPJ";
            this.OptCnpj.UseVisualStyleBackColor = true;
            // 
            this.OptCnpj.CheckedChanged += new System.EventHandler(this.OptCnpj_CheckedChanged);
            // TxtTelefone
            // 
            this.TxtTelefone.BackColor = System.Drawing.SystemColors.Window;
            this.TxtTelefone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtTelefone.CaractereInput = EcleticaBox.EBox.TDados.NumerosUnsigned;
            this.TxtTelefone.CaracteresPermitidos = null;
            this.TxtTelefone.CasasDecimais = ((byte)(2));
            this.TxtTelefone.Coluna = null;
            this.TxtTelefone.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtTelefone.ForeColor = System.Drawing.Color.Black;
            this.TxtTelefone.FormatacaoObrigatoria = true;
            this.TxtTelefone.Location = new System.Drawing.Point(141, 167);
            this.TxtTelefone.MaxLength = 10;
            this.TxtTelefone.Name = "TxtTelefone";
            this.TxtTelefone.NomeAmigavel = "Número de telefone";
            this.TxtTelefone.Obrigatorio = false;
            this.TxtTelefone.PermitirCopiarColar = false;
            this.TxtTelefone.PermitirZerosEsquerda = true;
            this.TxtTelefone.SelecaoNoClique = false;
            this.TxtTelefone.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtTelefone.Size = new System.Drawing.Size(163, 21);
            this.TxtTelefone.TabIndex = 4;
            this.TxtTelefone.TecladoVirtual = false;
            this.TxtTelefone.TextoDica = null;
            this.TxtTelefone.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtTelefone.TransformaMaiusculos = false;
            // 
            // OptCpf
            // 
            this.OptCpf.AutoSize = true;
            this.OptCpf.Checked = true;
            this.OptCpf.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OptCpf.ForeColor = System.Drawing.Color.Black;
            this.OptCpf.ImagemCheckOff = ((System.Drawing.Image)(resources.GetObject("OptCpf.ImagemCheckOff")));
            this.OptCpf.ImagemCheckOn = ((System.Drawing.Image)(resources.GetObject("OptCpf.ImagemCheckOn")));
            this.OptCpf.Location = new System.Drawing.Point(14, 34);
            this.OptCpf.Name = "OptCpf";
            this.OptCpf.Size = new System.Drawing.Size(49, 20);
            this.OptCpf.TabIndex = 0;
            this.OptCpf.TabStop = true;
            this.OptCpf.Text = "CPF";
            this.OptCpf.UseVisualStyleBackColor = true;
            // 
            this.OptCpf.CheckedChanged += new System.EventHandler(this.OptCpf_CheckedChanged);
            // ELabel11
            // 
            this.ELabel11.AutoSize = true;
            this.ELabel11.BackColor = System.Drawing.Color.Transparent;
            this.ELabel11.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel11.ForeColor = System.Drawing.Color.Black;
            this.ELabel11.Location = new System.Drawing.Point(77, 169);
            this.ELabel11.Name = "ELabel11";
            this.ELabel11.NomeAmigavel = null;
            this.ELabel11.Obrigatorio = false;
            this.ELabel11.Size = new System.Drawing.Size(54, 15);
            this.ELabel11.TabIndex = 0;
            this.ELabel11.Text = "Telefone";
            this.ELabel11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtEmail
            // 
            this.TxtEmail.BackColor = System.Drawing.SystemColors.Window;
            this.TxtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtEmail.CaractereInput = EcleticaBox.EBox.TDados.Email;
            this.TxtEmail.CaracteresPermitidos = null;
            this.TxtEmail.CasasDecimais = ((byte)(2));
            this.TxtEmail.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.TxtEmail.Coluna = null;
            this.TxtEmail.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtEmail.ForeColor = System.Drawing.Color.Black;
            this.TxtEmail.FormatacaoObrigatoria = true;
            this.TxtEmail.Location = new System.Drawing.Point(141, 127);
            this.TxtEmail.MaxLength = 50;
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.NomeAmigavel = "E-mail";
            this.TxtEmail.Obrigatorio = true;
            this.TxtEmail.PermitirCopiarColar = false;
            this.TxtEmail.PermitirZerosEsquerda = true;
            this.TxtEmail.SelecaoNoClique = false;
            this.TxtEmail.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtEmail.Size = new System.Drawing.Size(163, 21);
            this.TxtEmail.TabIndex = 3;
            this.TxtEmail.TecladoVirtual = false;
            this.TxtEmail.TextoDica = null;
            this.TxtEmail.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtEmail.TransformaMaiusculos = false;
            // 
            // ELabel3
            // 
            this.ELabel3.AutoSize = true;
            this.ELabel3.BackColor = System.Drawing.Color.Transparent;
            this.ELabel3.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel3.ForeColor = System.Drawing.Color.Black;
            this.ELabel3.Location = new System.Drawing.Point(88, 129);
            this.ELabel3.Name = "ELabel3";
            this.ELabel3.NomeAmigavel = null;
            this.ELabel3.Obrigatorio = false;
            this.ELabel3.Size = new System.Drawing.Size(43, 15);
            this.ELabel3.TabIndex = 0;
            this.ELabel3.Text = "E-mail";
            this.ELabel3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // GrpFoto
            // 
            this.GrpFoto.Controls.Add(this.PicFoto);
            this.GrpFoto.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Bold);
            this.GrpFoto.ForeColor = System.Drawing.Color.SlateGray;
            this.GrpFoto.Location = new System.Drawing.Point(636, 0);
            this.GrpFoto.Name = "GrpFoto";
            this.GrpFoto.Size = new System.Drawing.Size(168, 205);
            this.GrpFoto.TabIndex = 6;
            this.GrpFoto.TabStop = false;
            this.GrpFoto.Text = "Foto";
            // 
            // PicFoto
            // 
            this.PicFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PicFoto.Image = global::MyBank.Properties.Resources.perfil_de_usuario_128_128;
            this.PicFoto.Location = new System.Drawing.Point(20, 20);
            this.PicFoto.Name = "PicFoto";
            this.PicFoto.Size = new System.Drawing.Size(130, 172);
            this.PicFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.PicFoto.TabIndex = 0;
            this.PicFoto.TabStop = false;
            // 
            this.PicFoto.Click += new System.EventHandler(this.PicFoto_Click);
            // TxtNome
            // 
            this.TxtNome.BackColor = System.Drawing.SystemColors.Window;
            this.TxtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtNome.CaractereInput = EcleticaBox.EBox.TDados.Caracteres;
            this.TxtNome.CaracteresPermitidos = null;
            this.TxtNome.CasasDecimais = ((byte)(2));
            this.TxtNome.Coluna = null;
            this.TxtNome.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtNome.ForeColor = System.Drawing.Color.Black;
            this.TxtNome.FormatacaoObrigatoria = true;
            this.TxtNome.Location = new System.Drawing.Point(141, 83);
            this.TxtNome.MaxLength = 50;
            this.TxtNome.Name = "TxtNome";
            this.TxtNome.NomeAmigavel = "Nome / Razão Social";
            this.TxtNome.Obrigatorio = true;
            this.TxtNome.PermitirCopiarColar = false;
            this.TxtNome.PermitirZerosEsquerda = true;
            this.TxtNome.SelecaoNoClique = false;
            this.TxtNome.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtNome.Size = new System.Drawing.Size(401, 21);
            this.TxtNome.TabIndex = 2;
            this.TxtNome.TecladoVirtual = false;
            this.TxtNome.TextoDica = null;
            this.TxtNome.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtNome.TransformaMaiusculos = false;
            // 
            this.TxtNome.Enter += new System.EventHandler(this.TxtNome_Enter);
            // TxtCpf
            // 
            this.TxtCpf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtCpf.CaractereInput = EcleticaBox.EBox.TDados.Cpf;
            this.TxtCpf.CaracteresPermitidos = null;
            this.TxtCpf.CasasDecimais = ((byte)(2));
            this.TxtCpf.Coluna = null;
            this.TxtCpf.Font = new System.Drawing.Font("Arial", 9.0F);
            this.TxtCpf.ForeColor = System.Drawing.Color.Black;
            this.TxtCpf.FormatacaoObrigatoria = true;
            this.TxtCpf.Location = new System.Drawing.Point(141, 35);
            this.TxtCpf.MaxLength = 18;
            this.TxtCpf.Name = "TxtCpf";
            this.TxtCpf.NomeAmigavel = "CPF / CNPJ";
            this.TxtCpf.Obrigatorio = true;
            this.TxtCpf.PermitirCopiarColar = false;
            this.TxtCpf.PermitirZerosEsquerda = true;
            this.TxtCpf.SelecaoNoClique = false;
            this.TxtCpf.SelecaoNoCliqueApenasValorZerado = false;
            this.TxtCpf.Size = new System.Drawing.Size(163, 21);
            this.TxtCpf.TabIndex = 1;
            this.TxtCpf.TecladoVirtual = false;
            this.TxtCpf.TextoDica = null;
            this.TxtCpf.TipoTecladoVirtual = EcleticaBox.EBox.TTeclado.Numerico;
            this.TxtCpf.TransformaMaiusculos = false;
            // 
            // LblNome
            // 
            this.LblNome.AutoSize = true;
            this.LblNome.BackColor = System.Drawing.Color.Transparent;
            this.LblNome.Font = new System.Drawing.Font("Arial", 9.0F);
            this.LblNome.ForeColor = System.Drawing.Color.Black;
            this.LblNome.Location = new System.Drawing.Point(90, 85);
            this.LblNome.Name = "LblNome";
            this.LblNome.NomeAmigavel = null;
            this.LblNome.Obrigatorio = false;
            this.LblNome.Size = new System.Drawing.Size(41, 15);
            this.LblNome.TabIndex = 0;
            this.LblNome.Text = "Nome";
            this.LblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LblRazaoSocial
            // 
            this.LblRazaoSocial.AutoSize = true;
            this.LblRazaoSocial.BackColor = System.Drawing.Color.Transparent;
            this.LblRazaoSocial.Font = new System.Drawing.Font("Arial", 9.0F);
            this.LblRazaoSocial.ForeColor = System.Drawing.Color.Black;
            this.LblRazaoSocial.Location = new System.Drawing.Point(53, 85);
            this.LblRazaoSocial.Name = "LblRazaoSocial";
            this.LblRazaoSocial.NomeAmigavel = null;
            this.LblRazaoSocial.Obrigatorio = false;
            this.LblRazaoSocial.Size = new System.Drawing.Size(78, 15);
            this.LblRazaoSocial.TabIndex = 0;
            this.LblRazaoSocial.Text = "Razão social";
            this.LblRazaoSocial.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LblRazaoSocial.Visible = false;
            // 
            // CmbNumeroConta
            // 
            this.CmbNumeroConta.BackColor = System.Drawing.Color.White;
            this.CmbNumeroConta.CaractereInput = EcleticaBox.ECombo.TDados.Numeros;
            this.CmbNumeroConta.Coluna = null;
            this.CmbNumeroConta.DisplayMember = "Value";
            this.CmbNumeroConta.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.CmbNumeroConta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbNumeroConta.ExibirBotaoRefresh = true;
            this.CmbNumeroConta.Font = new System.Drawing.Font("Arial", 9.0F);
            this.CmbNumeroConta.ForeColor = System.Drawing.Color.Black;
            this.CmbNumeroConta.FormattingEnabled = true;
            this.CmbNumeroConta.ItemHeight = 15;
            this.CmbNumeroConta.Location = new System.Drawing.Point(156, 36);
            this.CmbNumeroConta.MaxLength = 9;
            this.CmbNumeroConta.Name = "CmbNumeroConta";
            this.CmbNumeroConta.NomeAmigavel = "Número da conta bancária";
            this.CmbNumeroConta.Obrigatorio = false;
            this.CmbNumeroConta.Size = new System.Drawing.Size(163, 21);
            this.CmbNumeroConta.TabIndex = 0;
            this.CmbNumeroConta.ValueMember = "Key";
            // 
            this.CmbNumeroConta.SelectedIndexChanged += new System.EventHandler(this.CmbNumeroConta_SelectedIndexChanged);
            // ELabel2
            // 
            this.ELabel2.AutoSize = true;
            this.ELabel2.BackColor = System.Drawing.Color.Transparent;
            this.ELabel2.Font = new System.Drawing.Font("Arial", 9.0F);
            this.ELabel2.ForeColor = System.Drawing.Color.Black;
            this.ELabel2.Location = new System.Drawing.Point(55, 39);
            this.ELabel2.Name = "ELabel2";
            this.ELabel2.NomeAmigavel = null;
            this.ELabel2.Obrigatorio = false;
            this.ELabel2.Size = new System.Drawing.Size(91, 15);
            this.ELabel2.TabIndex = 0;
            this.ELabel2.Text = "Conta bancária";
            this.ELabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LstExtrato
            // 
            this.LstExtrato.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.LstExtrato.BackColor = System.Drawing.Color.White;
            this.LstExtrato.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {this.Data, this.Valor, this.TipoTransacao, this.Saldo});
            this.LstExtrato.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.LstExtrato.EspacamentoLinha = ((byte)(0));
            this.LstExtrato.EspacamentoScrollbar = ((byte)(20));
            this.LstExtrato.Font = new System.Drawing.Font("Arial", 9.0F);
            this.LstExtrato.ForeColor = System.Drawing.Color.DimGray;
            this.LstExtrato.FullRowSelect = true;
            this.LstExtrato.HideSelection = false;
            this.LstExtrato.Location = new System.Drawing.Point(14, 39);
            this.LstExtrato.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.LstExtrato.Name = "LstExtrato";
            this.LstExtrato.NomeAmigavel = null;
            this.LstExtrato.Obrigatorio = false;
            this.LstExtrato.OwnerDraw = true;
            this.LstExtrato.Size = new System.Drawing.Size(328, 566);
            this.LstExtrato.TabIndex = 0;
            this.LstExtrato.TabStop = false;
            this.LstExtrato.UseCompatibleStateImageBehavior = false;
            this.LstExtrato.View = System.Windows.Forms.View.Details;
            this.LstExtrato.Zebrada = true;
            // 
            // Data
            // 
            this.Data.Tag = 22.56D;
            this.Data.Text = "Data";
            this.Data.Width = 74;
            // 
            // Valor
            // 
            this.Valor.Tag = 23.48D;
            this.Valor.Text = "Valor";
            this.Valor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Valor.Width = 77;
            // 
            // TipoTransacao
            // 
            this.TipoTransacao.Tag = 31.4D;
            this.TipoTransacao.Text = "TipoTransacao";
            this.TipoTransacao.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.TipoTransacao.Width = 103;
            // 
            // Saldo
            // 
            this.Saldo.Tag = 17.99D;
            this.Saldo.Text = "Observação";
            this.Saldo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.Saldo.Width = 59;
            // 
            // GrpExtratoBancario
            // 
            this.GrpExtratoBancario.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.GrpExtratoBancario.Controls.Add(this.LstExtrato);
            this.GrpExtratoBancario.Font = new System.Drawing.Font("Arial", 12.0F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GrpExtratoBancario.ForeColor = System.Drawing.Color.SlateGray;
            this.GrpExtratoBancario.Location = new System.Drawing.Point(982, 26);
            this.GrpExtratoBancario.Name = "GrpExtratoBancario";
            this.GrpExtratoBancario.Padding = new System.Windows.Forms.Padding(5);
            this.GrpExtratoBancario.Size = new System.Drawing.Size(356, 628);
            this.GrpExtratoBancario.TabIndex = 0;
            this.GrpExtratoBancario.TabStop = false;
            this.GrpExtratoBancario.Text = "Extrato bancário";
            // 
            // MenuBotoes
            // 
            this.MenuBotoes.AutoSize = false;
            this.MenuBotoes.CanOverflow = false;
            this.MenuBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.MenuBotoes.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.MenuBotoes.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {this.CmdNovoCadastro, this.CmdCadastrarConta, this.CmdExcluirCadastro, this.CmdDepositar, this.CmdSacar, this.CmdImprimir, this.CmdSair});
            this.MenuBotoes.ItensCentralizados = true;
            this.MenuBotoes.Location = new System.Drawing.Point(0, 672);
            this.MenuBotoes.Name = "MenuBotoes";
            this.MenuBotoes.Padding = new System.Windows.Forms.Padding(382, 0, 1, 0);
            this.MenuBotoes.Size = new System.Drawing.Size(1350, 57);
            this.MenuBotoes.Stretch = true;
            this.MenuBotoes.TabIndex = 2;
            this.MenuBotoes.TabStop = true;
            this.MenuBotoes.Text = "EMenustrip1";
            // 
            // CmdNovoCadastro
            // 
            this.CmdNovoCadastro.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdNovoCadastro.ForeColor = System.Drawing.Color.Black;
            this.CmdNovoCadastro.Image = ((System.Drawing.Image)(resources.GetObject("CmdNovoCadastro.Image")));
            this.CmdNovoCadastro.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdNovoCadastro.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdNovoCadastro.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdNovoCadastro.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdNovoCadastro.Name = "CmdNovoCadastro";
            this.CmdNovoCadastro.Size = new System.Drawing.Size(82, 57);
            this.CmdNovoCadastro.Text = "&Novo cadastro";
            this.CmdNovoCadastro.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdNovoCadastro.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdNovoCadastro.ToolTipText = "Inicia novo cadastro de conta bancária";
            // 
            this.CmdNovoCadastro.Click += new System.EventHandler(this.CmdNovoCadastro_Click);
            // CmdCadastrarConta
            // 
            this.CmdCadastrarConta.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdCadastrarConta.ForeColor = System.Drawing.Color.Black;
            this.CmdCadastrarConta.Image = ((System.Drawing.Image)(resources.GetObject("CmdCadastrarConta.Image")));
            this.CmdCadastrarConta.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdCadastrarConta.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdCadastrarConta.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdCadastrarConta.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdCadastrarConta.Name = "CmdCadastrarConta";
            this.CmdCadastrarConta.Size = new System.Drawing.Size(75, 57);
            this.CmdCadastrarConta.Text = "&Gravar conta";
            this.CmdCadastrarConta.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdCadastrarConta.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdCadastrarConta.ToolTipText = "Grava as informações da conta bancária";
            // 
            this.CmdCadastrarConta.Click += new System.EventHandler(this.CmdCadastrarConta_Click);
            // CmdExcluirCadastro
            // 
            this.CmdExcluirCadastro.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdExcluirCadastro.ForeColor = System.Drawing.Color.Black;
            this.CmdExcluirCadastro.Image = ((System.Drawing.Image)(resources.GetObject("CmdExcluirCadastro.Image")));
            this.CmdExcluirCadastro.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdExcluirCadastro.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdExcluirCadastro.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdExcluirCadastro.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdExcluirCadastro.Name = "CmdExcluirCadastro";
            this.CmdExcluirCadastro.Size = new System.Drawing.Size(83, 57);
            this.CmdExcluirCadastro.Text = "&Excluir registro";
            this.CmdExcluirCadastro.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdExcluirCadastro.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdExcluirCadastro.ToolTipText = "Exclui um registro de conta bancária";
            // 
            this.CmdExcluirCadastro.Click += new System.EventHandler(this.CmdExcluirCadastro_Click);
            // CmdDepositar
            // 
            this.CmdDepositar.Enabled = false;
            this.CmdDepositar.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdDepositar.ForeColor = System.Drawing.Color.Black;
            this.CmdDepositar.Image = ((System.Drawing.Image)(resources.GetObject("CmdDepositar.Image")));
            this.CmdDepositar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdDepositar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdDepositar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdDepositar.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdDepositar.Name = "CmdDepositar";
            this.CmdDepositar.Size = new System.Drawing.Size(57, 57);
            this.CmdDepositar.Text = "&Depositar";
            this.CmdDepositar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdDepositar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdDepositar.ToolTipText = "Realiza operação de depósito";
            // 
            this.CmdDepositar.Click += new System.EventHandler(this.CmdDepositar_Click);
            // CmdSacar
            // 
            this.CmdSacar.AutoSize = false;
            this.CmdSacar.Enabled = false;
            this.CmdSacar.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdSacar.ForeColor = System.Drawing.Color.Black;
            this.CmdSacar.Image = ((System.Drawing.Image)(resources.GetObject("CmdSacar.Image")));
            this.CmdSacar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdSacar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdSacar.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdSacar.Margin = new System.Windows.Forms.Padding(3);
            this.CmdSacar.Name = "CmdSacar";
            this.CmdSacar.Size = new System.Drawing.Size(70, 60);
            this.CmdSacar.Text = "&Sacar";
            this.CmdSacar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdSacar.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdSacar.ToolTipText = "Realiza operação de saque";
            // 
            this.CmdSacar.Click += new System.EventHandler(this.CmdSacar_Click);
            // CmdImprimir
            // 
            this.CmdImprimir.Enabled = false;
            this.CmdImprimir.Font = new System.Drawing.Font("Arial", 8.0F);
            this.CmdImprimir.ForeColor = System.Drawing.Color.Black;
            this.CmdImprimir.Image = ((System.Drawing.Image)(resources.GetObject("CmdImprimir.Image")));
            this.CmdImprimir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CmdImprimir.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.CmdImprimir.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.CmdImprimir.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.CmdImprimir.Name = "CmdImprimir";
            this.CmdImprimir.Size = new System.Drawing.Size(93, 57);
            this.CmdImprimir.Text = "&Imprimir registros";
            this.CmdImprimir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdImprimir.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.CmdImprimir.TipoBotao = EcleticaBox.EToolStripButton.TBotao.Imprimir;
            this.CmdImprimir.ToolTipText = "Exibe na tela o relatorio para poder ser impresso.";
            // 
            this.CmdImprimir.Click += new System.EventHandler(this.CmdImprimir_Click);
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
            this.CmdSair.Size = new System.Drawing.Size(85, 57);
            this.CmdSair.Text = "&Sair do sistema";
            this.CmdSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.CmdSair.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            // 
            this.CmdSair.Click += new System.EventHandler(this.CmdSair_Click);
            // FrmCadastroConta
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.ControlBox = false;
            this.Controls.Add(this.MenuBotoes);
            this.Controls.Add(this.GrpContasBancarias);
            this.Controls.Add(this.GrpExtratoBancario);
            this.Font = new System.Drawing.Font("Arial", 9.0F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.MinimizeBox = false;
            this.Name = "FrmCadastroConta";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Conta bancária";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.FrmCadastroConta_KeyPress);
            this.Load += new System.EventHandler(this.FrmCadastroConta_Load);
            this.GrpContasBancarias.ResumeLayout(false);
            this.GrpContasBancarias.PerformLayout();
            this.GrpDadosBancarios.ResumeLayout(false);
            this.GrpDadosBancarios.PerformLayout();
            this.GrpEndereco.ResumeLayout(false);
            this.GrpEndereco.PerformLayout();
            this.GrpDadosPessoais.ResumeLayout(false);
            this.GrpDadosPessoais.PerformLayout();
            this.GrpFoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicFoto)).EndInit();
            this.GrpExtratoBancario.ResumeLayout(false);
            this.MenuBotoes.ResumeLayout(false);
            this.MenuBotoes.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        internal System.Windows.Forms.GroupBox GrpContasBancarias;
        internal EcleticaBox.ELabel LblNome;
        internal EcleticaBox.ELabel LblCpf;
        internal EcleticaBox.EBox TxtNome;
        internal EcleticaBox.EBox TxtCpf;
        internal System.Windows.Forms.GroupBox GrpFoto;
        internal EcleticaBox.ERadioButton OptCnpj;
        internal EcleticaBox.ERadioButton OptCpf;
        internal EcleticaBox.EListView LstExtrato;
        internal System.Windows.Forms.ColumnHeader Data;
        internal System.Windows.Forms.ColumnHeader Valor;
        internal System.Windows.Forms.ColumnHeader TipoTransacao;
        internal System.Windows.Forms.ColumnHeader Saldo;
        internal System.Windows.Forms.GroupBox GrpDadosPessoais;
        internal EcleticaBox.ELabel LblNumeroConta;
        internal EcleticaBox.ELabel ELabel1;
        internal EcleticaBox.ECombo CmbNumeroConta;
        internal EcleticaBox.ELabel ELabel2;
        internal EcleticaBox.ELabel LblRazaoSocial;
        internal EcleticaBox.ELabel LblCNPJ;
        internal System.Windows.Forms.GroupBox GrpEndereco;
        internal EcleticaBox.ELabel ELabel5;
        internal EcleticaBox.ELabel LblLogradouro;
        internal EcleticaBox.EBox TxtNumero;
        internal EcleticaBox.ELabel ELabel4;
        internal EcleticaBox.EBox TxtCep;
        internal EcleticaBox.EBox TxtEmail;
        internal EcleticaBox.ELabel ELabel3;
        internal EcleticaBox.EBox TxtReferencia;
        internal EcleticaBox.ELabel ELabel7;
        internal EcleticaBox.EBox TxtComplemento;
        internal EcleticaBox.ELabel ELabel6;
        internal EcleticaBox.EBox TxtEndereco;
        internal EcleticaBox.ELabel ELabel10;
        internal EcleticaBox.EBox TxtCidade;
        internal EcleticaBox.ELabel ELabel9;
        internal EcleticaBox.EBox TxtBairro;
        internal EcleticaBox.ELabel ELabel8;
        internal EcleticaBox.ECombo CmbEstado;
        internal EcleticaBox.EBox TxtTelefone;
        internal EcleticaBox.ELabel ELabel11;
        internal EcleticaBox.EBox TxtCelular;
        internal EcleticaBox.ELabel ELabel12;
        internal System.Windows.Forms.PictureBox PicFoto;
        internal System.Windows.Forms.GroupBox GrpDadosBancarios;
        internal EcleticaBox.ELabel ELabel19;
        internal EcleticaBox.ECombo CmbTipoConta;
        internal EcleticaBox.ECombo CmbTipoCliente;
        internal EcleticaBox.ELabel ELabel13;
        internal System.Windows.Forms.GroupBox GrpExtratoBancario;
        internal EcleticaBox.EBox TxtAgencia;
        internal EcleticaBox.ELabel ELabel14;
        internal EcleticaBox.EToolStripButton CmdExcluirCadastro;
        internal EcleticaBox.EToolStripButton CmdDepositar;
        internal EcleticaBox.EToolStripButton CmdSacar;
        internal EcleticaBox.EToolStripButton CmdImprimir;
        internal EcleticaBox.EToolStripButton CmdSair;
        internal EcleticaBox.EMenustrip MenuBotoes;
        internal EcleticaBox.EToolStripButton CmdNovoCadastro;
        internal EcleticaBox.EToolStripButton CmdCadastrarConta;
    }
}
