using System;
using System.Windows.Forms;
using BLLCadContaBancaria;
using EcleticaBox;
using static Globais.TrataErros;

namespace MyBank
{
    public partial class FrmDeposito : EForm
    {
        private readonly EBLLContaBancaria _conta;
        private readonly IBLLMovimentacao _movimentacao;

        public FrmDeposito(EBLLContaBancaria conta, IBLLMovimentacao movimentacao)
        {
            InitializeComponent();

            if (conta == null || conta.codigo_conta <= 0) throw new ArgumentException("Selecione uma conta cadastrada.");
            if (movimentacao == null) throw new ArgumentNullException(nameof(movimentacao));

            _conta = conta;
            _movimentacao = movimentacao;
        }

        private void FrmDeposito_Load(object sender, EventArgs e)
        {
            BLLValidacoesForm.RemoverBotaoFechar(this);
            LblVlrSaldo.Text = _conta.saldo.ToString("0.00");
        }

        private void CmdDepositar_Click(object sender, EventArgs e)
        {
            decimal valor;

            if (!decimal.TryParse(TxtVlrDeposito.Text, out valor) || valor <= 0m)
            {
                EMensagem.Msg("É necessário informar um valor válido!", EMensagem.tipo_mensagem.AVISO);
                TxtVlrDeposito.Focus();
                return;
            }

            CmdDepositar.Enabled = false;

            try
            {
                // Só atualiza o objeto selecionado depois do retorno da BLL.
                _conta.saldo = _movimentacao.Creditar(_conta.codigo_conta, valor, "Depósito realizado");
                LblVlrSaldo.Text = _conta.saldo.ToString("0.00");
                EMensagem.Msg("Depósito realizado com sucesso!", EMensagem.tipo_mensagem.INFORMACAO);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex) when (ex.Data.Contains("Movimentacao.FalhaEsperada") && ex.InnerException == null)
            {
                EMensagem.Msg(ex.Message, EMensagem.tipo_mensagem.AVISO);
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
            finally
            {
                CmdDepositar.Enabled = true;
            }
        }

        private void CmdSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TxtVlrDeposito_KeyPress(object sender, KeyPressEventArgs e)
        {
            string texto = ((Control)sender).Text;

            // Verifique se o caractere digitado não é um número (0-9), ponto (.) ou vírgula (,) ou o backspace.
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',' && e.KeyChar != '\b')
            {
                // Caractere inválido, não permita que ele seja inserido.
                e.Handled = true;
            }

            // Se o caractere digitado for um ponto (.) substitua por uma vírgula (,) para garantir compatibilidade com números decimais.
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Verifique se já existe uma vírgula decimal no campo.
            if (e.KeyChar == ',' && texto.Contains(","))
            {
                e.Handled = true;
            }

            // Limitar o número de casas decimais após a vírgula a duas.
            if (texto.Contains(","))
            {
                int decimalSeparatorIndex = texto.LastIndexOf(",");

                if (texto.Length - decimalSeparatorIndex > 2)
                {
                    e.Handled = true;
                }
            }
        }
    }
}
