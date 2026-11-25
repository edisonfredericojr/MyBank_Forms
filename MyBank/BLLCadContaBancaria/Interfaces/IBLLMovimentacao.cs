using System.Collections.Generic;

namespace BLLCadContaBancaria
{
    public interface IBLLMovimentacao
    {
        decimal Creditar(int codigoConta, decimal valor, string observacao);
        decimal Debitar(int codigoConta, decimal valor, string observacao);
        List<EBLLMovimentacao> ObterExtrato(int codigoConta);
    }
}
