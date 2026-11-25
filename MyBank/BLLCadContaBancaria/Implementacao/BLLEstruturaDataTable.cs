using System.Data;

namespace BLLCadContaBancaria
{
    public class BLLEstruturaDataTable : IBLLEstruturaDataTable
    {
        DataTable IBLLEstruturaDataTable.GerarDataTableCadastroContasBancarias()
        {
            DataTable dt = new DataTable("contas_bancarias");

            // Contas bancárias
            dt.Columns.Add(new DataColumn { ColumnName = "codigo_conta", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "codigo_cliente", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "numero", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "tipo", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "agencia", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "saldo", DataType = typeof(decimal), DefaultValue = 0.00m });

            // Clientes
            dt.Columns.Add(new DataColumn { ColumnName = "cpf_cnpj", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "nome", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "email", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "telefone", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "celular", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "foto", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "tipo_cliente", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "categoria", DataType = typeof(string), DefaultValue = string.Empty });

            // Endereços
            dt.Columns.Add(new DataColumn { ColumnName = "codigo_endereco", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "cep", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "endereco", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "numero_endereco", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "complemento", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "referencia", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "bairro", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "cidade", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "estado", DataType = typeof(string), DefaultValue = string.Empty });

            return dt;
        }

        DataTable IBLLEstruturaDataTable.GerarDataTableContasBancarias()
        {
            DataTable dt = new DataTable("contas_bancarias");

            dt.Columns.Add(new DataColumn { ColumnName = "codigo_conta", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "codigo_cliente", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "numero", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "tipo", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "agencia", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "saldo", DataType = typeof(decimal), DefaultValue = 0.00m });

            return dt;
        }

        DataTable IBLLEstruturaDataTable.GerarDataTableClientes()
        {
            DataTable dt = new DataTable("clientes");

            dt.Columns.Add(new DataColumn { ColumnName = "codigo_cliente", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "cpf_cnpj", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "nome", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "email", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "telefone", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "celular", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "foto", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "tipo_cliente", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "categoria", DataType = typeof(string), DefaultValue = string.Empty });

            return dt;
        }

        DataTable IBLLEstruturaDataTable.GerarDataTableEnderecos()
        {
            DataTable dt = new DataTable("enderecos_clientes");

            dt.Columns.Add(new DataColumn { ColumnName = "codigo_endereco", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "codigo_cliente", DataType = typeof(ulong), DefaultValue = null });
            dt.Columns.Add(new DataColumn { ColumnName = "cep", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "endereco", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "numero", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "complemento", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "referencia", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "bairro", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "cidade", DataType = typeof(string), DefaultValue = string.Empty });
            dt.Columns.Add(new DataColumn { ColumnName = "estado", DataType = typeof(string), DefaultValue = string.Empty });

            return dt;
        }

        internal DataTable ObterDataTableContas()
        {
            return ((IBLLEstruturaDataTable)this).GerarDataTableContasBancarias();
        }

        internal DataTable ObterDataTableClientes()
        {
            return ((IBLLEstruturaDataTable)this).GerarDataTableClientes();
        }

        internal DataTable ObterDataTableEnderecos()
        {
            return ((IBLLEstruturaDataTable)this).GerarDataTableEnderecos();
        }

        internal DataTable ObterDataTableDadosContasBancarias()
        {
            return ((IBLLEstruturaDataTable)this).GerarDataTableCadastroContasBancarias();
        }
    }
}
