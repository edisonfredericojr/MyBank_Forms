namespace BLLCadContaBancaria
{
    public interface IBLLCadCliente
    {
        EBLLCliente CarregarCliente(ulong codigoCliente);
        bool InserirDadosCliente(EBLLCliente cliente);
        void ExcluirCliente(ref EBLLContaBancaria conta, ref EBLLCliente cliente);

        // O QUE E INTERFACE? :  CONTRATO / PROTOCOLO

        void AtualizarCadastro(EBLLCliente dados);
        EBLLCliente CarregarPorCpf(string cpf);
    }
}
