using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using BLLCadContaBancaria;
using CrystalDecisions.CrystalReports.Engine;
using EcleticaBox;
using Impressao;
using static Globais.Conexao;
using static Globais.TrataErros;

namespace MyBank
{
    public partial class FrmCadastroConta : EForm
    {
        private IBLLMovimentacao _movimentacao;
        private EBLLCliente _cliente = new EBLLCliente();
        private EBLLContaBancaria _conta = new EBLLContaBancaria();
        private EBLLEnderecoCliente _enderecoCliente = new EBLLEnderecoCliente();
        private IBLLCadContasBancarias _dadosConta;
        private IBLLCadCliente _dadosCliente;
        private IBLLCadEndereco _dadosEndereco;
        private uint _codigoReferencia;
        // O acesso ao CRUD fica nas implementações BLL.

        public FrmCadastroConta()
        {
            // This call is required by the designer.
            InitializeComponent();

            // Add any initialization after the InitializeComponent() call.
        }

        public FrmCadastroConta(IBLLCadContasBancarias conta, IBLLCadCliente cliente, IBLLCadEndereco endereco)
        {
            InitializeComponent();
            _dadosConta = conta;
            _dadosCliente = cliente;
            _dadosEndereco = endereco;
        }

        private bool Consiste()
        {
            try
            {
                // Validações dos componentes

                // SAT -
                // EfetuarVenda, Status, CancelarVenda

                // IOperacoesSAT - EfetuarVenda, Status, CancelarVenda

                Metodos metodos = new Metodos();
                string valida_campos = metodos.Valida_Controles(Controls);

                if (valida_campos != "")
                {
                    EMensagem.Msg("Os seguintes campos não foram preenchidos: \r\n" + valida_campos, EMensagem.tipo_mensagem.AVISO);
                    return false;
                }

                // Validações dados pessoais

                BLLValidacoesCadastrais validacao = new BLLValidacoesCadastrais();

                if (OptCpf.Checked == true)
                {
                    if (validacao.ValidarCpf(TxtCpf.Text) == false)
                    {
                        EMensagem.Msg("Digite um \"CPF / CNPJ\" válido!", EMensagem.tipo_mensagem.AVISO, "Campo cpf");
                        TxtCpf.Focus();
                        return false;
                    }
                }

                if (OptCnpj.Checked == true)
                {
                    if (validacao.ValidarCnpj(TxtCpf.Text) == false)
                    {
                        EMensagem.Msg("Digite um \"CPF / CNPJ\" válido!", EMensagem.tipo_mensagem.AVISO, "Campo Cnpj");
                        TxtCpf.Focus();
                        return false;
                    }
                }

                if (validacao.ValidarNome(TxtNome.Text) == false)
                {
                    EMensagem.Msg("O nome deve conter pelo menos 03 caracteres e não pode consistir apenas de espaços!", EMensagem.tipo_mensagem.AVISO);
                    TxtNome.Focus();
                    return false;
                }

                if (validacao.ValidarNumeroTelefone(TxtCelular.Text) == false)
                {
                    EMensagem.Msg("Informe um número de celular válido com (DDD) + 09 números!", EMensagem.tipo_mensagem.AVISO, "Campo celular");
                    TxtCelular.Focus();
                    return false;
                }

                // Validações de endereço

                if (validacao.ValidarCep(TxtCep.Text) == false)
                {
                    EMensagem.Msg("Informe um número de CEP válido com 08 digítos!", EMensagem.tipo_mensagem.AVISO, "Campo cep");
                    TxtCep.Focus();
                    return false;
                }

                if (validacao.ValidarNumeroResidencial(TxtNumero.Text) == false)
                {
                    EMensagem.Msg("Informe um número de residência válido!", EMensagem.tipo_mensagem.AVISO, "Campo numero");
                    TxtNumero.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return false;
            }

            return true;
        }

        private void CmdCadastrarConta_Click(object sender, EventArgs e)
        {
            if (Consiste() == false)
            {
                return;
            }

            try
            {
                if (CmdCadastrarConta.Text == "&Gravar conta")
                {
                    _codigoReferencia = Convert.ToUInt32(_dadosConta.GerarCodigoCliente());
                    _cliente = CarregarDadosCliente(_codigoReferencia);
                    _conta = CarregarDadosConta(_codigoReferencia);
                    _enderecoCliente = CarregarDadosEndereco(_codigoReferencia);
                    _conta.codigo_conta = Convert.ToInt32(_dadosConta.GerarCodigoConta());
                    _enderecoCliente.codigo_endereco = Convert.ToUInt32(_dadosConta.GerarCodigoEndereco());
                    _conta.numero = _dadosConta.GerarNumeroContaBancaria();

                    string nomeCliente = null;
                    string cpfCliente = null;

                    if (ValidarCadastroContaBancaria(_cliente.cpf_cnpj, ref nomeCliente, ref cpfCliente))
                    {
                        EMensagem.Msg("CPF/CNPJ já cadastrado!\r\n\r\nCliente: " + nomeCliente + "\r\n\r\nCPF/CNPJ: " + cpfCliente + "\r\n\r\nInsira um novo CPF/CNPJ para continuar com o cadastro da nova conta bancária!", EMensagem.tipo_mensagem.AVISO, "Campo CPF");

                        TxtCpf.Focus();

                        return;
                    }

                    CadastrarContaBancaria();

                    CarregarComboContasBancarias();

                    if (CmbNumeroConta.Items.Contains(_conta.numero.ToString()))
                    {
                        CmbNumeroConta.SelectedItem = _conta.numero.ToString();
                    }
                    else
                    {
                        CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1;
                    }

                    LblNumeroConta.Text = _conta.numero;
                    LblNumeroConta.Enabled = true;
                    CmdSacar.Enabled = true;
                    CmdDepositar.Enabled = true;
                    CmdCadastrarConta.Text = (CmbNumeroConta.Items.Count == 0 ? "&Gravar conta" : "&Editar conta");
                    TxtCpf.Enabled = false;

                    if (OptCnpj.Checked == true)
                    {
                        OptCpf.Enabled = false;
                    }
                    else
                    {
                        OptCnpj.Enabled = false;
                    }

                    EMensagem.Msg("Conta bancária cadastrada com sucesso, número: " + LblNumeroConta.Text, EMensagem.tipo_mensagem.INFORMACAO);

                    Cursor = Cursors.WaitCursor;
                    Thread.Sleep(1000);
                }
                else
                {
                    // Atualiza os dados da conta existente

                    if (CmbNumeroConta.SelectedItem == null)
                    {
                        EMensagem.Msg("Selecione uma conta para editar.", EMensagem.tipo_mensagem.AVISO);
                        return;
                    }
                    string numeroConta = CmbNumeroConta.SelectedItem.ToString();
                    ulong codigoReferencia = ObterClientePorNumeroConta(numeroConta);

                    _cliente = CarregarDadosCliente(codigoReferencia);
                    var contaSelecionada = _dadosConta.CarregarNumeroConta(numeroConta);
                    if (contaSelecionada == null) throw new InvalidOperationException("Conta não encontrada.");
                    _conta = CarregarDadosConta(codigoReferencia);
                    _conta.codigo_conta = contaSelecionada.codigo_conta;
                    _conta.saldo = contaSelecionada.saldo;
                    _enderecoCliente = CarregarDadosEndereco(codigoReferencia);
                    _conta.numero = numeroConta;

                    if (CmbNumeroConta.SelectedItem == null)
                    {
                        EMensagem.Msg("Selecione uma conta bancária para editar informações!", EMensagem.tipo_mensagem.AVISO);
                        return;
                    }

                    EditarContaBancaria();

                    CarregarComboContasBancarias();

                    if (CmbNumeroConta.Items.Contains(_conta.numero.ToString()))
                    {
                        CmbNumeroConta.SelectedItem = _conta.numero.ToString();
                    }
                    else
                    {
                        CmbNumeroConta.SelectedIndex = CmbNumeroConta.Items.Count - 1;
                    }

                    LblNumeroConta.Text = _conta.numero;
                    LblNumeroConta.Enabled = true;
                    CmdSacar.Enabled = true;
                    CmdDepositar.Enabled = true;
                    TxtCpf.Enabled = false;

                    if (OptCnpj.Checked == true)
                    {
                        OptCpf.Enabled = false;
                    }
                    else
                    {
                        OptCnpj.Enabled = false;
                    }

                    EMensagem.Msg("Conta bancária editada com sucesso!", EMensagem.tipo_mensagem.INFORMACAO);

                    Cursor = Cursors.WaitCursor;
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }

            Cursor = Cursors.Default;
        }

        private void CmdSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CmdSacar_Click(object sender, EventArgs e)
        {
            try
            {
                if (CmbNumeroConta.SelectedItem == null || _conta == null || _conta.codigo_conta <= 0)
                {
                    EMensagem.Msg("Selecione uma conta cadastrada.", EMensagem.tipo_mensagem.AVISO);
                    return;
                }
                _conta = _dadosConta.CarregarNumeroConta(CmbNumeroConta.SelectedItem.ToString());
                Form frmSaque = new FrmSaque(_conta, _movimentacao);
                EModal modal = new EModal(ref frmSaque);
                modal.ShowModal();

                CarregarTransacoes();
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void CmdDepositar_Click(object sender, EventArgs e)
        {
            try
            {
                if (CmbNumeroConta.SelectedItem == null || _conta == null || _conta.codigo_conta <= 0)
                {
                    EMensagem.Msg("Selecione uma conta cadastrada.", EMensagem.tipo_mensagem.AVISO);
                    return;
                }
                _conta = _dadosConta.CarregarNumeroConta(CmbNumeroConta.SelectedItem.ToString());
                Form frmDeposito = new FrmDeposito(_conta, _movimentacao);
                EModal modal = new EModal(ref frmDeposito);
                modal.ShowModal();

                CarregarTransacoes();
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void TxtNome_Enter(object sender, EventArgs e)
        {
            TxtNome.SelectionStart = TxtNome.Text.Length; // Coloca o cursor no final do texto
        }

        public void CarregarTransacoes()
        {
            try
            {
                LstExtrato.Items.Clear();
                if (_conta == null || _conta.codigo_conta <= 0 || CmbNumeroConta.SelectedItem == null) return;
                _conta = _dadosConta.CarregarNumeroConta(CmbNumeroConta.SelectedItem.ToString());
                if (_conta == null) throw new InvalidOperationException("Não foi possível atualizar a conta selecionada.");
                var movimentos = _movimentacao.ObterExtrato(_conta.codigo_conta);
                foreach (var transacao in movimentos)
                {
                    var debito = transacao.tipo == (byte)EBLLMovimentacao.TipoMovimentacao.Debito;
                    ListViewItem item = new ListViewItem(transacao.data_transacao.ToString("dd/MM/yyyy HH:mm:ss"));
                    item.SubItems.Add((debito ? "- " : "+ ") + transacao.valor.ToString("0.00"));
                    item.SubItems.Add((debito ? "Débito" : "Crédito"));
                    // A tabela não armazena saldo histórico: não inventar um saldo inicial zero.
                    item.SubItems.Add(transacao.observacao);
                    item.ToolTipText = transacao.observacao;
                    item.ForeColor = (debito ? Color.Red : Color.Blue);
                    LstExtrato.Items.Add(item);
                }
                LstExtrato.Items.Add("Lançamentos: " + movimentos.Count.ToString());
                LstExtrato.Items.Add("Saldo atual: " + _conta.saldo.ToString("0.00"));
            }
            catch (Exception ex)
            {
                EMensagem.Msg(ex.Message, EMensagem.tipo_mensagem.PROBLEMA);
            }
        }

        private void OptCpf_CheckedChanged(object sender, EventArgs e)
        {
            if (OptCpf.Checked == true)
            {
                LblNome.Visible = true;
                LblRazaoSocial.Visible = false;
                TxtCpf.Text = string.Empty;
                TxtCpf.Focus();
            }
        }

        private void OptCnpj_CheckedChanged(object sender, EventArgs e)
        {
            if (OptCnpj.Checked == true)
            {
                LblRazaoSocial.Visible = true;
                LblNome.Visible = false;
                TxtCpf.Text = string.Empty;
                TxtCpf.Focus();
            }
        }

        private void PicFoto_Click(object sender, EventArgs e)
        {
            try
            {
                // Cria uma instância do OpenFileDialog
                OpenFileDialog foto_perfil = new OpenFileDialog();

                // Configurações do OpenFileDialog
                foto_perfil.Title = "Selecione uma imagem";
                foto_perfil.Filter = "Arquivos de imagem|*.jpg;*.jpeg;*.png;*.bmp";
                foto_perfil.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                foto_perfil.Multiselect = false;

                // Exibe o diálogo de seleção de arquivo
                if (foto_perfil.ShowDialog() == DialogResult.OK)
                {
                    // Obtém o caminho do arquivo selecionado
                    string caminhoDaImagem = foto_perfil.FileName;

                    // Carrega a imagem selecionada no PictureBox
                    PicFoto.ImageLocation = caminhoDaImagem;
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void CmdNovoCadastro_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                IniciarNovoCadastro();
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void LimparCampos()
        {
            Metodos campos = new Metodos();
            campos.Limpar(Controls, CmbNumeroConta);
        }

        private EBLLCliente CarregarDadosCliente(ulong codigo)
        {
            try
            {
                var cliente = new EBLLCliente();

                // Variaves dados pessoais

                cliente.codigo_cliente = Convert.ToUInt32(codigo);
                cliente.cpf_cnpj = TxtCpf.Text;
                cliente.nome = TxtNome.Text;
                cliente.email = TxtEmail.Text;
                cliente.telefone = TxtTelefone.Text;
                cliente.celular = TxtCelular.Text;
                cliente.foto = PicFoto.ImageLocation;
                cliente.tipo_cliente = CmbTipoCliente.Text;

                return cliente;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return null;
            }
        }

        private EBLLEnderecoCliente CarregarDadosEndereco(ulong codigo)
        {
            try
            {
                var endereco = new EBLLEnderecoCliente();

                // Variaveis Endereço
                endereco.codigo_cliente = Convert.ToUInt32(codigo);
                endereco.cep = TxtCep.Text;
                endereco.endereco = TxtEndereco.Text;
                endereco.numero = TxtNumero.Text;
                endereco.complemento = TxtComplemento.Text;
                endereco.referencia = TxtReferencia.Text;
                endereco.bairro = TxtBairro.Text;
                endereco.cidade = TxtCidade.Text;
                endereco.estado = CmbEstado.Text;

                return endereco;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return null;
            }
        }

        private EBLLContaBancaria CarregarDadosConta(ulong codigo)
        {
            try
            {
                var conta = new EBLLContaBancaria();

                conta.codigo_cliente = Convert.ToUInt32(codigo);
                conta.tipo = CmbTipoConta.Text;
                conta.agencia = TxtAgencia.Text;

                return conta;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return null;
            }
        }

        private void CmbNumeroConta_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                _conta = null;
                CmdSacar.Enabled = false;
                CmdDepositar.Enabled = false;
                LstExtrato.Items.Clear();
                if (CmbNumeroConta.SelectedItem == null) return;

                EBLLContaBancaria conta = new EBLLContaBancaria();
                EBLLCliente cliente = new EBLLCliente();
                EBLLEnderecoCliente endereco = new EBLLEnderecoCliente();

                if (CarregarContaBancaria(ref conta, ref cliente, ref endereco))
                {
                    CmdCadastrarConta.Text = "&Editar conta";
                    LblNumeroConta.Enabled = true;
                    TxtCpf.Enabled = false;
                    CmdSacar.Enabled = true;
                    CmdDepositar.Enabled = true;

                    if (OptCnpj.Checked)
                    {
                        OptCpf.Enabled = false;
                    }
                    else
                    {
                        OptCnpj.Enabled = false;
                    }

                    _conta = conta;
                    _cliente = cliente;
                    _enderecoCliente = endereco;
                    PreencherCamposConta(conta);
                    CarregarTransacoes();

                    PreencherCamposCliente(cliente);

                    PreencherCamposEndereco(endereco);
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void PreencherCamposConta(EBLLContaBancaria conta)
        {
            CmbTipoConta.Text = conta.tipo;
            TxtAgencia.Text = conta.agencia;
            LblNumeroConta.Text = conta.numero;
        }

        private void PreencherCamposCliente(EBLLCliente cliente)
        {
            TxtCpf.Text = cliente.cpf_cnpj;
            TxtNome.Text = cliente.nome;
            TxtEmail.Text = cliente.email;
            TxtTelefone.Text = cliente.telefone;
            TxtCelular.Text = cliente.celular;

            if (string.IsNullOrEmpty(cliente.foto))
            {
                PicFoto.Image = Properties.Resources.perfil_de_usuario_128_128;
            }
            else
            {
                PicFoto.ImageLocation = cliente.foto;
            }

            CmbTipoCliente.Text = cliente.tipo_cliente;
        }

        private void PreencherCamposEndereco(EBLLEnderecoCliente endereco)
        {
            TxtCep.Text = endereco.cep;
            TxtEndereco.Text = endereco.endereco;
            TxtNumero.Text = endereco.numero;
            TxtComplemento.Text = endereco.complemento;
            TxtReferencia.Text = endereco.referencia;
            TxtBairro.Text = endereco.bairro;
            TxtCidade.Text = endereco.cidade;
            CmbEstado.Text = endereco.estado;
        }

        private bool ValidarCadastroContaBancaria(string cpf, ref string nomeExistente, ref string cpfExistente)
        {
            try
            {
                EBLLCliente cliente = _dadosCliente.CarregarPorCpf(cpf);

                if (cliente != null)
                {
                    nomeExistente = cliente.nome;
                    cpfExistente = cliente.cpf_cnpj;

                    return true; // CPF já existe
                }
                else
                {
                    nomeExistente = string.Empty;
                    cpfExistente = string.Empty;

                    return false; // CPF não existe
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
                throw;
            }
        }

        private void IniciarNovoCadastro()
        {
            try
            {
                CmbNumeroConta.SelectedIndex = -1;
                _conta = null;
                LstExtrato.Items.Clear();
                LimparCampos();
                CmbNumeroConta.Focus();
                LblNumeroConta.Enabled = false;
                TxtCpf.Enabled = true;
                OptCpf.Enabled = true;
                OptCnpj.Enabled = true;
                CmdDepositar.Enabled = false;
                CmdSacar.Enabled = false;
                PicFoto.ImageLocation = "";
                PicFoto.Image = Properties.Resources.perfil_de_usuario_128_128;
                LblNumeroConta.Text = "Não Cadastrada";
                CmdCadastrarConta.Text = "&Gravar conta";
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void CmdExcluirCadastro_Click(object sender, EventArgs e)
        {
            try
            {
                // Valida se há uma conta selecionada
                if (CmbNumeroConta.SelectedItem == null)
                {
                    EMensagem.Msg("Selecione uma conta bancária para exclusão!", EMensagem.tipo_mensagem.AVISO);
                    return;
                }

                EBLLContaBancaria conta = new EBLLContaBancaria();
                EBLLCliente cliente = new EBLLCliente();
                EBLLEnderecoCliente endereco = new EBLLEnderecoCliente();

                if (CarregarContaBancaria(ref conta, ref cliente, ref endereco) == true)
                {
                    // Confirma a exclusão
                    EMensagemBase.botao_clicado resposta = EMensagem.Msg("Tem certeza que deseja excluir a conta bancária?", EMensagem.tipo_mensagem.PERGUNTA);

                    if (resposta == EMensagem.botao_clicado.SIM)
                    {
                        ExcluirContaBancaria(ref conta, ref cliente, ref endereco);

                        CarregarComboContasBancarias();

                        // Limpar os campos de exibição do registro excluído
                        IniciarNovoCadastro();

                        EMensagem.Msg("Conta bancária excluída com sucesso!", EMensagem.tipo_mensagem.INFORMACAO);
                    }
                }
                else
                {
                    EMensagem.Msg("Conta bancária não encontrada no banco de dados!", EMensagem.tipo_mensagem.PROBLEMA);
                }
            }
            catch (InvalidOperationException ex) when (ex.Data.Contains("Movimentacao.FalhaEsperada") && ex.InnerException == null)
            {
                EMensagem.Msg(ex.Message, EMensagem.tipo_mensagem.AVISO);
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private ulong ObterClientePorNumeroConta(string numeroConta)
        {
            try
            {
                return _dadosConta.ObterCodigoClientePorNumeroConta(numeroConta);
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
                return 0;
            }
        }

        private void EditarContaBancaria()
        {
            _dadosConta.AtualizarCadastro(_conta);
            _dadosCliente.AtualizarCadastro(_cliente);
            _dadosEndereco.AtualizarCadastro(_enderecoCliente);
        }

        private void FrmCadastroConta_KeyPress(object sender, KeyPressEventArgs tecla)
        {
            if (tecla.KeyChar == (char)13)
            {
                tecla.Handled = true;
                SendKeys.Send("{TAB}");
            }
        }

        private void CadastrarContaBancaria()
        {
            try
            {
                if (!_dadosCliente.InserirDadosCliente(_cliente)) throw new InvalidOperationException("Falha ao gravar cliente.");

                if (!_dadosConta.InserirDadosContaBancaria(_conta)) throw new InvalidOperationException("Falha ao gravar conta. O cliente já foi gravado; confira os registros antes de repetir a operação.");

                if (!_dadosEndereco.InserirDadosEndereco(_enderecoCliente)) throw new InvalidOperationException("Falha ao gravar endereço. O cliente e a conta já foram gravados; confira os registros antes de repetir a operação.");
            }
            catch
            {
                throw;
            }
        }

        private void FrmCadastroConta_Load(object sender, EventArgs e)
        {
            try
            {
                if (_dadosConta == null)
                {
                    _dadosConta = new BLLCadContasBancarias();
                }

                if (_dadosCliente == null)
                {
                    _dadosCliente = new BLLCadCliente();
                }

                if (_dadosEndereco == null)
                {
                    _dadosEndereco = new BLLCadEndereco();
                }

                LstExtrato.ShowItemToolTips = true;
                if (_movimentacao == null) _movimentacao = new BLLMovimentacao();

                DadosConexaoGenerica = new eDadosConexao(Tipo_Banco.Generico);
                DadosConexaoGenerica.host = "127.0.0.1";
                DadosConexaoGenerica.nomeBanco = "contabancaria";

                CarregarComboContasBancarias();
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void CarregarComboContasBancarias()
        {
            try
            {
                var lst_contas = _dadosConta.ListarNumerosContas();

                var contaAnterior = _conta;
                CmbNumeroConta.Items.Clear();
                _conta = contaAnterior;

                if (lst_contas.Count > 0)
                {
                    foreach (string numero in lst_contas)
                    {
                        CmbNumeroConta.Items.Add(numero);
                    }
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
        }

        private void ExcluirContaBancaria(ref EBLLContaBancaria conta, ref EBLLCliente cliente, ref EBLLEnderecoCliente endereco)
        {
            // Falhas seguem para o chamador, que só informa sucesso quando as três exclusões terminam.
            _dadosConta.ExcluirConta(ref conta);

            _dadosCliente.ExcluirCliente(ref conta, ref cliente);

            _dadosEndereco.ExcluirEndereco(ref conta, ref endereco);
        }

        /// <summary>
        /// Carrega os dados completos de conta, cliente e endereço a partir do número da conta selecionada.
        /// Retorna True se todos os dados foram encontrados, caso contrário, False.
        /// </summary>
        /// 
        private bool CarregarContaBancaria(ref EBLLContaBancaria conta, ref EBLLCliente cliente, ref EBLLEnderecoCliente endereco)
        {
            try
            {
                if (CmbNumeroConta.SelectedItem == null)
                {
                    return false;
                }

                string conta_selecionada = CmbNumeroConta.SelectedItem.ToString();

                conta = _dadosConta.CarregarNumeroConta(conta_selecionada);
                if (conta == null) return false;

                cliente = _dadosCliente.CarregarCliente(conta.codigo_cliente);
                if (cliente == null) return false;

                endereco = _dadosEndereco.CarregarEnderecoCliente(conta.codigo_cliente);
                if (endereco == null) return false;

                return true;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return false;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void CmdImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                object obj = _dadosConta.Imprimir("codigo_cliente");

                if (obj is string)
                {
                    EMensagem.Msg(obj.ToString(), EMensagemBase.tipo_mensagem.AVISO);
                }
                else
                {
                    FrmImprimir form_impressao = new FrmImprimir((ReportDocument)obj);
                    form_impressao.Show();
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
