namespace BLLCadContaBancaria
{
    public class EBLLContaBancaria
    {
        // Parametros da conta bancária

        public int codigo_conta { get; set; }
        public uint codigo_cliente { get; set; }
        public string numero { get; set; }
        public string tipo { get; set; } = string.Empty;
        public string agencia { get; set; } = string.Empty;
        public decimal saldo { get; set; }
    }
}
