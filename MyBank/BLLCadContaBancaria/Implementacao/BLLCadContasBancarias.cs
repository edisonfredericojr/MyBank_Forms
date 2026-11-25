using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using BLL.Implementacao;
using EcleticaBox;
using Globais;
using static Globais.Conexao;
using static Globais.Rotinas;
using static Globais.TrataErros;

namespace BLLCadContaBancaria
{
    public class BLLCadContasBancarias : IBLLCadContasBancarias
    {
        private readonly ICrudGenerico _crud = new CrudGenerico();

        public string NumeroContaBancaria { get; set; }

        private static readonly Random _accountNumberSeed = new Random();

        List<EBLLConsultaContaDetalhada> IBLLCadContasBancarias.ObterDadosContasBancarias()
        {
            try
            {
                StringBuilder sql = new StringBuilder();

                sql.Append("SELECT ");
                sql.Append("cb.codigo_conta, cb.numero, cb.tipo, cb.agencia, cb.saldo, ");
                sql.Append("cl.codigo_cliente, cl.cpf_cnpj, cl.nome, cl.email, cl.telefone, cl.celular, cl.foto, cl.tipo_cliente, cl.categoria, ");
                sql.Append("ec.codigo_endereco, ec.cep, ec.endereco, ec.numero AS numero_endereco, ec.complemento, ec.referencia, ec.bairro, ec.cidade, ec.estado ");
                sql.Append("FROM contas_bancarias cb ");
                sql.Append("INNER JOIN clientes cl ON cb.codigo_cliente = cl.codigo_cliente ");
                sql.Append("INNER JOIN enderecos_clientes ec ON cl.codigo_cliente = ec.codigo_cliente");

                return _crud.ExibirRegistros<EBLLConsultaContaDetalhada>(sql.ToString(), Tipo_Banco.Generico);
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                throw;
            }
        }

        EBLLContaBancaria IBLLCadContasBancarias.CarregarNumeroConta(string numeroConta)
        {
            try
            {
                StringBuilder sql = new StringBuilder();

                sql.Append("SELECT * ");
                sql.Append("FROM contas_bancarias ");
                sql.AppendFormat("WHERE numero = '{0}'", numeroConta);

                EBLLContaBancaria conta = _crud.ExibirUnico<EBLLContaBancaria>(sql.ToString(), Tipo_Banco.Generico);

                return conta;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return null;
            }
        }

        void IBLLCadContasBancarias.ExcluirConta(ref EBLLContaBancaria conta)
        {
            // A exclusão filtra por cliente; nenhuma conta dele pode ter movimentações (preserva o histórico).
            if (ClientePossuiMovimentacoes(conta.codigo_cliente))
            {
                InvalidOperationException falha = new InvalidOperationException("A conta possui movimentações e não pode ser excluída.");
                falha.Data["Movimentacao.FalhaEsperada"] = true;
                throw falha;
            }

            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();

            condicoes.AddCondicao("codigo_cliente = {0}", conta.codigo_cliente);

            if (!_crud.Deletar("contas_bancarias", Tipo_Banco.Generico, condicoes))
            {
                throw new InvalidOperationException("Não foi possível excluir o cadastro: contas_bancarias. Confira os registros antes de repetir a operação.");
            }

            condicoes.Clear();
        }

        private bool ClientePossuiMovimentacoes(uint codigoCliente)
        {
            StringBuilder sql = new StringBuilder();
            sql.Append("SELECT COUNT(*) FROM transacoes t ");
            sql.Append("INNER JOIN contas_bancarias cb ON cb.codigo_conta = t.codigo_conta ");
            sql.AppendFormat("WHERE cb.codigo_cliente = {0}", codigoCliente);

            DataRow row_movimentos = (DataRow)_crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, false, true);

            // COUNT sempre devolve uma linha; sem ela, a consulta falhou e a exclusão não pode prosseguir.
            if (row_movimentos == null) throw new InvalidOperationException("Não foi possível consultar as movimentações da conta.");

            return Convert.ToInt64(row_movimentos[0]) > 0;
        }

        bool IBLLCadContasBancarias.InserirDadosContaBancaria(EBLLContaBancaria conta)
        {
            try
            {
                string tabela = "contas_bancarias";
                // Toda conta nasce com saldo zero; créditos usam IBLLMovimentacao.
                Dictionary<string, object> entradas = new Dictionary<string, object>
                {
                    { "codigo_cliente", conta.codigo_cliente },
                    { "codigo_conta", conta.codigo_conta },
                    { "numero", conta.numero },
                    { "tipo", conta.tipo },
                    { "agencia", conta.agencia },
                    { "saldo", 0m }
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

        public List<string> ListarNumerosContas()
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT DISTINCT numero FROM contas_bancarias");

                List<EBLLContaBancaria> lstContas = _crud.ExibirRegistros<EBLLContaBancaria>(sql.ToString(), Tipo_Banco.Generico);

                // Extrai apenas o número das contas para uma lista de string
                List<string> numeros = new List<string>();

                foreach (EBLLContaBancaria conta in lstContas)
                {
                    numeros.Add(conta.numero);
                }

                return numeros;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                throw;
            }
        }

        public ulong ObterCodigoClientePorNumeroConta(string numeroConta)
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.AppendLine("SELECT codigo_cliente FROM contas_bancarias WHERE numero = '" + numeroConta + "'");

                EBLLContaBancaria conta = _crud.ExibirUnico<EBLLContaBancaria>(sql.ToString(), Tipo_Banco.Generico);

                if (conta != null)
                {
                    return conta.codigo_cliente;
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return 0;
            }
        }

        // ----------------------------------------------------------------------------------

        string IBLLCadContasBancarias.GerarNumeroContaBancaria()
        {
            try
            {
                int geraNumero = _accountNumberSeed.Next(10000000, 999999999);
                NumeroContaBancaria = geraNumero.ToString();

                return NumeroContaBancaria;
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return string.Empty;
            }
        }

        string IBLLCadContasBancarias.GerarCodigoCliente()
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("SELECT MAX(codigo_cliente) FROM clientes");

                DataRow row_clientes = (DataRow)_crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, false, true);

                if (row_clientes != null && !Convert.IsDBNull(row_clientes[0]))
                {
                    return (Convert.ToInt32(row_clientes[0]) + 1).ToString(); // Gera código sequencial
                }

                return "1"; // Início da sequência se não houver registros
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return bool.FalseString; // Mesmo retorno da versão VB; a conversão para número falha no chamador.
            }
        }

        string IBLLCadContasBancarias.GerarCodigoEndereco()
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                sql.Append("SELECT MAX(codigo_endereco) FROM enderecos_clientes");

                DataRow row_endereco = (DataRow)_crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, false, true);

                if (row_endereco != null && !Convert.IsDBNull(row_endereco[0]))
                {
                    return (Convert.ToInt32(row_endereco[0]) + 1).ToString(); // Gera código sequencial
                }

                return "1";
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return bool.FalseString; // Mesmo retorno da versão VB; a conversão para número falha no chamador.
            }
        }

        string IBLLCadContasBancarias.GerarCodigoConta()
        {
            try
            {
                StringBuilder sql = new StringBuilder();
                // Considera também transacoes: um código já movimentado não pode ser reutilizado por conta nova.
                sql.Append("SELECT MAX(codigo_conta) FROM (");
                sql.Append("SELECT MAX(codigo_conta) AS codigo_conta FROM contas_bancarias ");
                sql.Append("UNION ALL SELECT MAX(codigo_conta) FROM transacoes) AS codigos");

                DataRow row_contas = (DataRow)_crud.ExecutaConsulta(sql.ToString(), Tipo_Banco.Generico, false, true);

                if (row_contas != null && !Convert.IsDBNull(row_contas[0]))
                {
                    return (Convert.ToInt32(row_contas[0]) + 1).ToString(); // Gera código sequencial
                }

                return "1";
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return bool.FalseString; // Mesmo retorno da versão VB; a conversão para número falha no chamador.
            }
        }

        // Relatórios futuros (não finalizados): manter comentado até a implementação.
        //private List<EBLLConta> ObterTodasContas()
        //{
        //    try
        //    {
        //        StringBuilder sql = new StringBuilder();

        //        sql.Append("SELECT * FROM contas_bancarias ");

        //        return _crud.ExibirRegistros<EBLLConta>(sql.ToString(), Tipo_Banco.Generico);
        //    }
        //    catch (Exception ex)
        //    {
        //        int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
        //        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
        //    }
        //}

        //private List<EBLLCliente> ObterTodosClientes()
        //{
        //    try
        //    {
        //        StringBuilder sql = new StringBuilder();

        //        sql.Append("SELECT * FROM clientes ");

        //        return _crud.ExibirRegistros<EBLLCliente>(sql.ToString(), Tipo_Banco.Generico);
        //    }
        //    catch (Exception ex)
        //    {
        //        int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
        //        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
        //    }
        //}

        //private List<EBLLEnderecoCliente> ObterTodosEnderecos()
        //{
        //    try
        //    {
        //        StringBuilder sql = new StringBuilder();

        //        sql.Append("SELECT * FROM enderecos_clientes ");

        //        return _crud.ExibirRegistros<EBLLEnderecoCliente>(sql.ToString(), Tipo_Banco.Generico);
        //    }
        //    catch (Exception ex)
        //    {
        //        int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
        //        EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));
        //    }
        //}

        public object Imprimir(string ordenar_por)
        {
            try
            {
                BLLEstruturaDataTable estruturaDadosContas = new BLLEstruturaDataTable();
                DataTable dt_contas = estruturaDadosContas.ObterDataTableDadosContasBancarias();
                dt_contas.TableName = "contas_bancarias";

                List<EBLLConsultaContaDetalhada> lst_contas = ((IBLLCadContasBancarias)this).ObterDadosContasBancarias();

                foreach (EBLLConsultaContaDetalhada conta in lst_contas)
                {
                    DataRow row = dt_contas.NewRow();

                    // Propriedades da conta bancária
                    row["codigo_conta"] = conta.codigo_conta;
                    row["numero"] = conta.numero;
                    row["tipo"] = conta.tipo;
                    row["agencia"] = conta.agencia;
                    row["saldo"] = conta.saldo;

                    // Propriedades do cliente (herdadas de EBLLCliente)
                    row["codigo_cliente"] = conta.codigo_cliente;
                    row["cpf_cnpj"] = conta.cpf_cnpj;
                    row["nome"] = conta.nome;
                    row["email"] = conta.email;
                    row["telefone"] = conta.telefone;
                    row["celular"] = conta.celular;
                    row["foto"] = conta.foto;
                    row["tipo_cliente"] = conta.tipo_cliente;
                    row["categoria"] = conta.categoria;

                    // Propriedades do endereço
                    row["codigo_endereco"] = conta.codigo_endereco;
                    row["cep"] = conta.cep;
                    row["endereco"] = conta.endereco;
                    row["numero_endereco"] = conta.numero_endereco;
                    row["complemento"] = conta.complemento;
                    row["referencia"] = conta.referencia;
                    row["bairro"] = conta.bairro;
                    row["cidade"] = conta.cidade;
                    row["estado"] = conta.estado;

                    dt_contas.Rows.Add(row);
                }

                if (dt_contas == null || dt_contas.Rows.Count == 0) return FormataMensagem(TipoMensagem.RegistrosNaoEncontrados);

                //BLLEstruturaDataTable estruturaDadosClientes = new BLLEstruturaDataTable();
                //DataTable dt_clientes = estruturaDadosClientes.ObterDataTableClientes();
                //dt_clientes.TableName = "clientes";

                //var lst_clientes = ObterTodosClientes();

                //foreach (var cliente in lst_clientes)
                //{
                //    DataRow row = dt_clientes.NewRow();
                //    row["codigo_cliente"] = cliente.codigo_cliente;
                //    row["cpf_cnpj"] = cliente.cpf_cnpj;
                //    row["nome"] = cliente.nome;
                //    row["email"] = cliente.email;
                //    row["telefone"] = cliente.telefone;
                //    row["celular"] = cliente.celular;
                //    row["foto"] = cliente.foto;
                //    row["tipo_cliente"] = cliente.tipo_cliente;
                //    row["categoria"] = cliente.categoria;

                //    dt_clientes.Rows.Add(row);
                //}

                //if (dt_clientes == null || dt_contas.Rows.Count == 0) return FormataMensagem(TipoMensagem.RegistrosNaoEncontrados);

                //BLLEstruturaDataTable estruturaDadosEnderecos = new BLLEstruturaDataTable();
                //DataTable dt_enderecos = estruturaDadosClientes.ObterDataTableEnderecos();
                //dt_enderecos.TableName = "enderecos";

                //var lst_enderecos = ObterTodosEnderecos();

                //foreach (var endereco in lst_enderecos)
                //{
                //    DataRow row = dt_enderecos.NewRow();
                //    row["codigo_endereco"] = endereco.codigo_endereco;
                //    row["codigo_cliente"] = endereco.codigo_cliente;
                //    row["cep"] = endereco.cep;
                //    row["endereco"] = endereco.endereco;
                //    row["numero"] = endereco.numero;
                //    row["complemento"] = endereco.complemento;
                //    row["referencia"] = endereco.referencia;
                //    row["bairro"] = endereco.bairro;
                //    row["cidade"] = endereco.cidade;
                //    row["estado"] = endereco.estado;

                //    dt_enderecos.Rows.Add(row);
                //}

                //if (dt_enderecos == null || dt_contas.Rows.Count == 0) return FormataMensagem(TipoMensagem.RegistrosNaoEncontrados);

                // A impressão grava os dados nesta pasta, ao lado do executável.
                Directory.CreateDirectory(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "relatorios_temp"));

                BLLImpressao objImpressao = new BLLImpressao();
                BLLParametrosImpressao objParams = new BLLParametrosImpressao();
                objParams.NomeRelatorio = "CadContasBancarias.rpt";
                objParams.Fontes = new ArrayList { "contas_bancarias" };
                objParams.TabelasTemporarias.Add(dt_contas);
                //objParams.TabelasTemporarias.Add(dt_clientes);
                //objParams.TabelasTemporarias.Add(dt_enderecos);

                return objImpressao.ImprimirRelatorio(objParams);
            }
            catch (Exception ex)
            {
                int num_erro = GravarErro(ex, BLLTratamentoErro.NumeroErro(ex), BLLTratamentoErro.NomeAplicacao);
                EMensagemErro.Msg(ex, MontaMensagemErro(num_erro));

                return false;
            }
        }

        // Atualiza apenas os campos cadastrais; saldo não pertence a este método.
        void IBLLCadContasBancarias.AtualizarCadastro(EBLLContaBancaria dados)
        {
            if (dados == null || dados.codigo_conta <= 0) throw new ArgumentException("Cadastro não selecionado.");

            string tabela = "contas_bancarias";
            Dictionary<string, object> entradas = new Dictionary<string, object>
            {
                { "tipo", dados.tipo },
                { "agencia", dados.agencia }
            };

            CrudGenerico.Filtro condicoes = new CrudGenerico.Filtro();
            condicoes.AddCondicao("codigo_conta = {0}", dados.codigo_conta);

            if (!_crud.Atualizar(ref entradas, ref tabela, Tipo_Banco.Generico, condicoes))
            {
                throw new InvalidOperationException("Não foi possível atualizar o cadastro: contas_bancarias.");
            }
        }
    }
}
