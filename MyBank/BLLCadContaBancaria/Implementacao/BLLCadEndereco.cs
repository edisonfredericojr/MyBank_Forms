using System;
using System.Collections.Generic;
using System.Text;
using EcleticaBox;
using Globais;
using static Globais.Conexao;
using static Globais.TrataErros;

namespace BLLCadContaBancaria
{
    public class BLLCadEndereco : IBLLCadEndereco
    {
        private readonly ICrudGenerico _crud = new CrudGenerico();

        EBLLEnderecoCliente IBLLCadEndereco.CarregarEnderecoCliente(ulong codigoCliente)
        {
            try
            {
                StringBuilder sql = new StringBuilder();

                sql.Append("SELECT * ");
                sql.Append("FROM enderecos_clientes ");
                sql.AppendFormat("WHERE codigo_cliente = '{0}'", codigoCliente);

                EBLLEnderecoCliente endereco = _crud.ExibirUnico<EBLLEnderecoCliente>(sql.ToString(), Tipo_Banco.Generico);

                return endereco;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return null;
            }
        }

        void IBLLCadEndereco.ExcluirEndereco(ref EBLLContaBancaria conta, ref EBLLEnderecoCliente endereco)
        {
            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();

            condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente);

            if (!_crud.Deletar("enderecos_clientes", Tipo_Banco.Generico, condicoes))
            {
                throw new InvalidOperationException("Não foi possível excluir o cadastro: enderecos_clientes. Confira os registros antes de repetir a operação.");
            }

            condicoes.Clear();
        }

        bool IBLLCadEndereco.InserirDadosEndereco(EBLLEnderecoCliente endereco)
        {
            try
            {
                string tabela = "enderecos_clientes";
                Dictionary<string, object> entradas = new Dictionary<string, object>
                {
                    { "codigo_endereco", endereco.codigo_endereco },
                    { "codigo_cliente", endereco.codigo_cliente },
                    { "cep", endereco.cep },
                    { "endereco", endereco.endereco },
                    { "numero", endereco.numero },
                    { "complemento", endereco.complemento },
                    { "referencia", endereco.referencia },
                    { "bairro", endereco.bairro },
                    { "cidade", endereco.cidade },
                    { "estado", endereco.estado }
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
        void IBLLCadEndereco.AtualizarCadastro(EBLLEnderecoCliente dados)
        {
            if (dados == null || dados.codigo_cliente <= 0) throw new ArgumentException("Cadastro não selecionado.");

            string tabela = "enderecos_clientes";
            Dictionary<string, object> entradas = new Dictionary<string, object>
            {
                { "cep", dados.cep },
                { "endereco", dados.endereco },
                { "numero", dados.numero },
                { "complemento", dados.complemento },
                { "referencia", dados.referencia },
                { "bairro", dados.bairro },
                { "cidade", dados.cidade },
                { "estado", dados.estado }
            };

            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();
            condicoes.AddCondicao("codigo_cliente = {0}", dados.codigo_cliente);

            if (!_crud.Atualizar(ref entradas, ref tabela, Tipo_Banco.Generico, condicoes))
            {
                throw new InvalidOperationException("Não foi possível atualizar o cadastro: enderecos_clientes.");
            }
        }
    }
}
