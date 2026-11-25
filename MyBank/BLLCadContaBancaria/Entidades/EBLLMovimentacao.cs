using System;

namespace BLLCadContaBancaria
{
    public class EBLLMovimentacao
    {
        // Nomes e tipos correspondem à tabela transacoes.
        public uint id_transacao { get; set; }
        public int codigo_conta { get; set; }
        public decimal valor { get; set; }
        public DateTime data_transacao { get; set; }
        public string observacao { get; set; } = string.Empty;
        public byte tipo { get; set; }

        public enum TipoMovimentacao : byte
        {
            Credito = 1,
            Debito = 2
        }
    }
}
