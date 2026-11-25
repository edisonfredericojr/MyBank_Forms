using System;
using System.Collections.Generic;
using System.Globalization;
using Globais;
using static Globais.Conexao;

namespace BLLCadContaBancaria
{
    public class BLLMovimentacao : IBLLMovimentacao
    {
        private readonly ICrudGenerico _crud = new CrudGenerico();

        decimal IBLLMovimentacao.Creditar(int codigoConta, decimal valor, string observacao)
        {
            return Registrar(codigoConta, valor, observacao, EBLLMovimentacao.TipoMovimentacao.Credito);
        }

        decimal IBLLMovimentacao.Debitar(int codigoConta, decimal valor, string observacao)
        {
            return Registrar(codigoConta, valor, observacao, EBLLMovimentacao.TipoMovimentacao.Debito);
        }

        List<EBLLMovimentacao> IBLLMovimentacao.ObterExtrato(int codigoConta)
        {
            ValidarConta(codigoConta);

            string sql = "SELECT id_transacao, codigo_conta, valor, data_transacao, observacao, tipo FROM transacoes WHERE codigo_conta = " + codigoConta.ToString(CultureInfo.InvariantCulture) + " ORDER BY data_transacao, id_transacao";
            List<EBLLMovimentacao> movimentos = _crud.ExibirRegistros<EBLLMovimentacao>(sql, Tipo_Banco.Generico);

            if (movimentos == null) throw FalhaEsperada(new InvalidOperationException("Não foi possível consultar o extrato."));

            return movimentos;
        }

        private decimal Registrar(int codigoConta, decimal valor, string observacao, EBLLMovimentacao.TipoMovimentacao tipo)
        {
            ValidarConta(codigoConta);

            if (valor <= 0m || valor > 99999999.99m || decimal.Round(valor, 2) != valor)
            {
                throw FalhaEsperada(new ArgumentException("Informe um valor positivo, até 99.999.999,99, com no máximo duas casas decimais."));
            }

            observacao = observacao ?? string.Empty;
            if (observacao.Length > 200) throw FalhaEsperada(new ArgumentException("A observação deve ter no máximo 200 caracteres."));

            // O saldo usado na regra vem do banco, nunca do rótulo do formulário.
            EBLLContaBancaria conta = _crud.ExibirUnico<EBLLContaBancaria>("SELECT * FROM contas_bancarias WHERE codigo_conta = " + codigoConta.ToString(CultureInfo.InvariantCulture), Tipo_Banco.Generico);

            if (conta == null) throw FalhaEsperada(new InvalidOperationException("Conta não encontrada ou consulta indisponível."));

            if (tipo == EBLLMovimentacao.TipoMovimentacao.Debito && valor > conta.saldo)
            {
                throw FalhaEsperada(new InvalidOperationException("Saldo em conta insuficiente!"));
            }

            decimal novoSaldo = conta.saldo + (tipo == EBLLMovimentacao.TipoMovimentacao.Credito ? valor : -valor);
            if (novoSaldo > 99999999.99m) throw FalhaEsperada(new InvalidOperationException("O saldo excede o limite permitido."));

            // Padrão CRUD atual do projeto: atualização e inclusão separadas.
            // Esta etapa não garante atomicidade ou concorrência entre estas gravações.
            string tabela = "contas_bancarias";
            Dictionary<string, object> entradas = new Dictionary<string, object> { { "saldo", novoSaldo } };
            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();
            condicoes.AddCondicao("codigo_conta = {0}", codigoConta);

            if (!_crud.Atualizar(ref entradas, ref tabela, Tipo_Banco.Generico, condicoes))
            {
                throw FalhaEsperada(new InvalidOperationException("Não foi possível atualizar o saldo. Confira a conta antes de repetir a operação."));
            }

            tabela = "transacoes";
            entradas = new Dictionary<string, object>
            {
                { "codigo_conta", codigoConta },
                { "valor", valor },
                { "observacao", observacao },
                { "tipo", (byte)tipo }
            };

            // AUTO_INCREMENT e CURRENT_TIMESTAMP são preenchidos pelo MySQL.
            try
            {
                if (!Convert.ToBoolean(_crud.Inserir(ref entradas, ref tabela, Tipo_Banco.Generico)))
                {
                    throw FalhaEsperada(new InvalidOperationException("A inclusão do lançamento não foi confirmada."));
                }
            }
            catch (InvalidOperationException ex) when (ex.Data.Contains("Movimentacao.FalhaEsperada"))
            {
                throw FalhaEsperada(new InvalidOperationException("O saldo foi atualizado, mas o lançamento não foi confirmado. Confira saldo e extrato antes de repetir a operação."));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("O saldo foi atualizado, mas o lançamento não foi confirmado. Confira saldo e extrato antes de repetir a operação.", ex);
            }

            return novoSaldo;
        }

        // Marca apenas falhas deliberadas de negocio; erros do CRUD nao recebem a marca.
        private static Exception FalhaEsperada(Exception ex)
        {
            ex.Data["Movimentacao.FalhaEsperada"] = true;
            return ex;
        }

        private static void ValidarConta(int codigoConta)
        {
            if (codigoConta <= 0) throw FalhaEsperada(new ArgumentException("Selecione uma conta cadastrada."));
        }
    }
}
