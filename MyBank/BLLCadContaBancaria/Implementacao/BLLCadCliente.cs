using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EcleticaBox;
using Globais;
using static Globais.Conexao;
using static Globais.TrataErros;

namespace BLLCadContaBancaria
{
    public class BLLCadCliente : IBLLCadCliente
    {
        private readonly ICrudGenerico _crud = new CrudGenerico();

        EBLLCliente IBLLCadCliente.CarregarCliente(ulong codigoCliente)
        {
            try
            {
                StringBuilder sql = new StringBuilder();

                sql.Append("SELECT * ");
                sql.Append("FROM clientes ");
                sql.AppendFormat("WHERE codigo_cliente = '{0}'", codigoCliente);

                EBLLCliente cliente = _crud.ExibirUnico<EBLLCliente>(sql.ToString(), Tipo_Banco.Generico);

                return cliente;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return null;
            }
        }

        void IBLLCadCliente.ExcluirCliente(ref EBLLContaBancaria conta, ref EBLLCliente cliente)
        {
            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();

            condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente);

            if (!_crud.Deletar("clientes", Tipo_Banco.Generico, condicoes))
            {
                throw new InvalidOperationException("Não foi possível excluir o cadastro: clientes. Confira os registros antes de repetir a operação.");
            }

            condicoes.Clear();
        }

        bool IBLLCadCliente.InserirDadosCliente(EBLLCliente cliente)
        {
            try
            {
                string tabela = "clientes";
                Dictionary<string, object> entradas = new Dictionary<string, object>
                {
                    { "codigo_cliente", cliente.codigo_cliente },
                    { "cpf_cnpj", cliente.cpf_cnpj },
                    { "nome", cliente.nome },
                    { "email", cliente.email },
                    { "telefone", cliente.telefone },
                    { "celular", cliente.celular },
                    { "foto", cliente.foto },
                    { "tipo_cliente", cliente.tipo_cliente },
                    { "categoria", cliente.categoria }
                };

                if (!Convert.ToBoolean(_crud.Inserir(ref entradas, ref tabela, Tipo_Banco.Generico))) return false;

                return true;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return false;
            }
        }

        // Atualiza apenas os campos cadastrais; saldo não pertence a este método.
        void IBLLCadCliente.AtualizarCadastro(EBLLCliente dados)
        {
            if (dados == null || dados.codigo_cliente <= 0) throw new ArgumentException("Cadastro não selecionado.");

            string tabela = "clientes";
            Dictionary<string, object> entradas = new Dictionary<string, object>
            {
                { "nome", dados.nome },
                { "email", dados.email },
                { "telefone", dados.telefone },
                { "celular", dados.celular },
                { "foto", dados.foto },
                { "tipo_cliente", dados.tipo_cliente },
                { "categoria", dados.categoria }
            };

            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();
            condicoes.AddCondicao("codigo_cliente = {0}", dados.codigo_cliente);

            if (!_crud.Atualizar(ref entradas, ref tabela, Tipo_Banco.Generico, condicoes))
            {
                throw new InvalidOperationException("Não foi possível atualizar o cadastro: clientes.");
            }
        }

        EBLLCliente IBLLCadCliente.CarregarPorCpf(string cpf)
        {
            // A validação do formulário aceita CPF/CNPJ numérico e seus separadores.
            if (string.IsNullOrWhiteSpace(cpf) || cpf.Any(c => !char.IsDigit(c) && ".-/ ".IndexOf(c) < 0))
            {
                throw new ArgumentException("CPF/CNPJ inválido.");
            }

            return _crud.ExibirUnico<EBLLCliente>("SELECT nome, cpf_cnpj FROM clientes WHERE cpf_cnpj = '" + cpf + "'", Tipo_Banco.Generico);
        }
    }
}
