using System.Data;

namespace BLLCadContaBancaria
{
    public interface IBLLEstruturaDataTable
    {
        DataTable GerarDataTableContasBancarias();
        DataTable GerarDataTableClientes();
        DataTable GerarDataTableEnderecos();
        DataTable GerarDataTableCadastroContasBancarias();
    }
}
