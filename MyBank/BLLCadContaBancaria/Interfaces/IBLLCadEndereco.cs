namespace BLLCadContaBancaria
{
    public interface IBLLCadEndereco
    {
        EBLLEnderecoCliente CarregarEnderecoCliente(ulong codigoCliente);
        bool InserirDadosEndereco(EBLLEnderecoCliente endereco);
        void ExcluirEndereco(ref EBLLContaBancaria conta, ref EBLLEnderecoCliente endereco);

        void AtualizarCadastro(EBLLEnderecoCliente dados);
    }
}
