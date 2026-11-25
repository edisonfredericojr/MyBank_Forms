using System.Collections.Generic;

namespace BLLCadContaBancaria
{
    public interface IBLLCadContasBancarias
    {
        EBLLContaBancaria CarregarNumeroConta(string numeroConta);
        List<EBLLConsultaContaDetalhada> ObterDadosContasBancarias();
        object Imprimir(string ordenar_por);
        bool InserirDadosContaBancaria(EBLLContaBancaria conta);
        void ExcluirConta(ref EBLLContaBancaria conta);
        List<string> ListarNumerosContas();
        ulong ObterCodigoClientePorNumeroConta(string numeroConta);
        string GerarNumeroContaBancaria();
        string GerarCodigoCliente();
        string GerarCodigoEndereco();
        string GerarCodigoConta();

        void AtualizarCadastro(EBLLContaBancaria dados);
    }
}
