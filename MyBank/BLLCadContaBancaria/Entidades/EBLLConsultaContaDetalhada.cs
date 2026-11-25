namespace BLLCadContaBancaria
{
    public class EBLLConsultaContaDetalhada : EBLLCliente
    {
        // Propriedades da conta bancária
        public int codigo_conta { get; set; }
        public string numero { get; set; } = string.Empty;
        public string tipo { get; set; } = string.Empty;
        public string agencia { get; set; } = string.Empty;
        public decimal saldo { get; set; }

        // Propriedades do endereço
        public uint codigo_endereco { get; set; }
        public string cep { get; set; } = string.Empty;
        public string endereco { get; set; } = string.Empty;
        public string numero_endereco { get; set; } = string.Empty;
        public string complemento { get; set; } = string.Empty;
        public string referencia { get; set; } = string.Empty;
        public string bairro { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
    }
}
