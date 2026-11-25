namespace BLLCadContaBancaria
{
    public class EBLLCliente
    {
        // Parametros dos dados pessoais do cliente
        public uint codigo_cliente { get; set; }
        public string cpf_cnpj { get; set; } = string.Empty;
        public string nome { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string celular { get; set; } = string.Empty;
        public string foto { get; set; } = string.Empty;
        public string tipo_cliente { get; set; } = string.Empty;
        public string categoria { get; set; } = string.Empty;
    }
}
