using System.Linq;
using static Globais.Rotinas;

namespace BLLCadContaBancaria
{
    public class BLLValidacoesCadastrais
    {
        public bool ValidarCpf(string cpf)
        {
            // Object Null Reference - Objeto não está instanciado, ou seja, o valor dele é NULL
            // NULL É DIFERENTE DE VAZIO!!!!!!!!!!!!!!!!

            cpf = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(cpf)));

            if (cpf.Length != 11)
            {
                return false;
            }

            int cpf_digito_01 = int.Parse(cpf.Substring(0, 1));
            int cpf_digito_02 = int.Parse(cpf.Substring(1, 1));
            int cpf_digito_03 = int.Parse(cpf.Substring(2, 1));
            int cpf_digito_04 = int.Parse(cpf.Substring(3, 1));
            int cpf_digito_05 = int.Parse(cpf.Substring(4, 1));
            int cpf_digito_06 = int.Parse(cpf.Substring(5, 1));
            int cpf_digito_07 = int.Parse(cpf.Substring(6, 1));
            int cpf_digito_08 = int.Parse(cpf.Substring(7, 1));
            int cpf_digito_09 = int.Parse(cpf.Substring(8, 1));
            int cpf_digito_verificador_01 = int.Parse(cpf.Substring(9, 1));
            int cpf_digito_verificador_02 = int.Parse(cpf.Substring(10, 1));
            int soma_cpf_dig_verificador_01, soma_cpf_dig_verificador_02;

            // Algoritimo para validar o primeiro digito verificador do CPF :
            // Multiplica-se os 09 primeiros dígitos do CPF pela sequência decrescente de números de 10 à 02:
            // 10,9,8,7,6,7,4,3,2

            soma_cpf_dig_verificador_01 = (cpf_digito_01 * 10) + (cpf_digito_02 * 9) + (cpf_digito_03 * 8) + (cpf_digito_04 * 7) +
                                          (cpf_digito_05 * 6) + (cpf_digito_06 * 5) + (cpf_digito_07 * 4) + (cpf_digito_08 * 3) + (cpf_digito_09 * 2);

            int sobra_cpf_dig_verificador_01 = (soma_cpf_dig_verificador_01 * 10) % 11;

            if (sobra_cpf_dig_verificador_01 == 10)
            {
                sobra_cpf_dig_verificador_01 = 0;
            }

            if (sobra_cpf_dig_verificador_01 != cpf_digito_verificador_01)
            {
                return false;
            }

            // Algoritimo para validar o segundo digito verificador do CPF :
            // Multiplica-se os 09 primeiros dígitos E o primeiro digito verificador do CPF,
            // pela sequência decrescente de números de 11 à 02:
            // 11,10,9,8,7,6,7,4,3,2

            soma_cpf_dig_verificador_02 = (cpf_digito_01 * 11) + (cpf_digito_02 * 10) + (cpf_digito_03 * 9) +
                                          (cpf_digito_04 * 8) + (cpf_digito_05 * 7) + (cpf_digito_06 * 6) +
                                          (cpf_digito_07 * 5) + (cpf_digito_08 * 4) + (cpf_digito_09 * 3) + (cpf_digito_verificador_01 * 2);

            int sobra_cpf_dig_verificador_02 = (soma_cpf_dig_verificador_02 * 10) % 11;

            if (sobra_cpf_dig_verificador_02 == 10)
            {
                sobra_cpf_dig_verificador_02 = 0;
            }

            if (sobra_cpf_dig_verificador_02 != cpf_digito_verificador_02)
            {
                return false;
            }

            return true;
        }

        public bool ValidarCnpj(string cnpj)
        {
            cnpj = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(cnpj)));

            if (cnpj.Length != 14)
            {
                return false;
            }

            int cnpj_digito_01 = int.Parse(cnpj.Substring(0, 1));
            int cnpj_digito_02 = int.Parse(cnpj.Substring(1, 1));
            int cnpj_digito_03 = int.Parse(cnpj.Substring(2, 1));
            int cnpj_digito_04 = int.Parse(cnpj.Substring(3, 1));
            int cnpj_digito_05 = int.Parse(cnpj.Substring(4, 1));
            int cnpj_digito_06 = int.Parse(cnpj.Substring(5, 1));
            int cnpj_digito_07 = int.Parse(cnpj.Substring(6, 1));
            int cnpj_digito_08 = int.Parse(cnpj.Substring(7, 1));
            int cnpj_digito_09 = int.Parse(cnpj.Substring(8, 1));
            int cnpj_digito_10 = int.Parse(cnpj.Substring(9, 1));
            int cnpj_digito_11 = int.Parse(cnpj.Substring(10, 1));
            int cnpj_digito_12 = int.Parse(cnpj.Substring(11, 1));
            int cnpj_dig_vericador_01 = int.Parse(cnpj.Substring(12, 1));
            int cnpj_dig_vericador_02 = int.Parse(cnpj.Substring(13, 1));
            int soma_cnpj_dig_verificador_01, soma_cnpj_dig_verificador_02;

            // Algoritimo para validar o primeiro digito verificar de CNPJ:
            // Distribua os 12 primeiros dígitos do CNPJ, multiplicando-os na sequencia:
            // 5,4,3,2,9,8,7,6,5,4,3,2

            soma_cnpj_dig_verificador_01 = (cnpj_digito_01 * 5) + (cnpj_digito_02 * 4) + (cnpj_digito_03 * 3) + (cnpj_digito_04 * 2) +
                                  (cnpj_digito_05 * 9) + (cnpj_digito_06 * 8) + (cnpj_digito_07 * 7) + (cnpj_digito_08 * 6) +
                                  (cnpj_digito_09 * 5) + (cnpj_digito_10 * 4) + (cnpj_digito_11 * 3) + (cnpj_digito_12 * 2);

            int sobra_cnpj_dig_verificador_01 = soma_cnpj_dig_verificador_01 % 11;

            if (sobra_cnpj_dig_verificador_01 < 2)
            {
                sobra_cnpj_dig_verificador_01 = 0;
            }
            else
            {
                sobra_cnpj_dig_verificador_01 = (11 - (sobra_cnpj_dig_verificador_01));
            }

            if (sobra_cnpj_dig_verificador_01 != cnpj_dig_vericador_01)
            {
                return false;
            }

            // Algoritimo para validar o segundo digito verificar de CNPJ:
            // Distribua os 12 primeiros dígitos E o primeiro digito verificador do CNPJ , multiplicando-os na sequencia:
            // 6,5,4,3,2,9,8,7,6,5,4,3,2

            soma_cnpj_dig_verificador_02 = (cnpj_digito_01 * 6) + (cnpj_digito_02 * 5) + (cnpj_digito_03 * 4) + (cnpj_digito_04 * 3) +
                                    (cnpj_digito_05 * 2) + (cnpj_digito_06 * 9) + (cnpj_digito_07 * 8) + (cnpj_digito_08 * 7) +
                                    (cnpj_digito_09 * 6) + (cnpj_digito_10 * 5) + (cnpj_digito_11 * 4) + (cnpj_digito_12 * 3) +
                                    (cnpj_dig_vericador_01 * 2);

            int sobra_cnpj_dig_verificador_02 = soma_cnpj_dig_verificador_02 % 11;

            if (sobra_cnpj_dig_verificador_02 < 2)
            {
                sobra_cnpj_dig_verificador_02 = 0;
            }
            else
            {
                sobra_cnpj_dig_verificador_02 = (11 - (sobra_cnpj_dig_verificador_02));
            }

            if (sobra_cnpj_dig_verificador_02 != cnpj_dig_vericador_02)
            {
                return false;
            }

            return true;
        }

        public bool ValidarNome(string nome)
        {
            nome = RetornaLetras(LimparCaracteresPerigosos(LimparTexto(nome)));

            if (nome.Length < 3 || nome.All(c => c == ' '))
            {
                return false;
            }

            return true;
        }

        public bool ValidarNumeroTelefone(string numero_celular)
        {
            numero_celular = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(numero_celular)));

            if (numero_celular.Length != 11)
            {
                return false;
            }

            return true;
        }

        public bool ValidarCep(string cep)
        {
            cep = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(cep)));

            if (cep.Length != 8)
            {
                return false;
            }

            return true;
        }

        public bool ValidarNumeroResidencial(string numero_residencia)
        {
            numero_residencia = RetornaNumeros(LimparCaracteresPerigosos(LimparTexto(numero_residencia)));

            if (!double.TryParse(numero_residencia, out double numero) || numero < 1)
            {
                return false;
            }

            return true;
        }
    }
}
