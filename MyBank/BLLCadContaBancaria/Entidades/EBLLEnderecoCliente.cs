namespace BLLCadContaBancaria
{
    public class EBLLEnderecoCliente
    {
        // Variaveis de endereço
        public uint codigo_endereco { get; set; }
        public uint codigo_cliente { get; set; }
        public string cep { get; set; } = string.Empty;
        public string endereco { get; set; } = string.Empty;
        public string numero { get; set; } = string.Empty;
        public string complemento { get; set; } = string.Empty;
        public string referencia { get; set; } = string.Empty;
        public string bairro { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
    }
}
