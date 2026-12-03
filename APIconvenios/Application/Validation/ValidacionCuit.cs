namespace APIconvenios.Application.Validation
{
    public static class ValidacionCuit
    {
        private static readonly int[] Pesos = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];

        public static string? ObtenerError(string? cuit)
        {
            if (string.IsNullOrWhiteSpace(cuit))
                return "El CUIT de la empresa es obligatorio.";

            var valor = cuit.Trim();
            var digitos = valor.Replace("-", string.Empty);
            var formatoConGuionesValido =
                !valor.Contains('-') ||
                (valor.Length == 13 && valor[2] == '-' && valor[11] == '-');

            if (!formatoConGuionesValido ||
                digitos.Length != 11 ||
                !digitos.All(digito => digito >= '0' && digito <= '9'))
            {
                return "El CUIT debe tener 11 dígitos y puede ingresarse con o sin guiones (00-00000000-0).";
            }

            var suma = Pesos
                .Select((peso, indice) => peso * (digitos[indice] - '0'))
                .Sum();

            var resto = suma % 11;
            var digitoVerificador = resto == 0 ? 0 : resto == 1 ? 9 : 11 - resto;

            return digitos[10] - '0' == digitoVerificador
                ? null
                : "El CUIT no tiene un dígito verificador válido.";
        }

        public static string Normalizar(string cuit)
        {
            return cuit.Trim().Replace("-", string.Empty);
        }
    }
}
