namespace EncurtadorLinks.Api.Aplicacao;

public sealed class ValidadorCodigoLink
{
    public const int TamanhoMinimo = 4;
    public const int TamanhoMaximo = 20;

    public string? Validar(string codigo)
    {
        if (string.IsNullOrEmpty(codigo))
            return "O código personalizado não pode ser vazio.";

        if (codigo.Length < TamanhoMinimo || codigo.Length > TamanhoMaximo)
            return $"O código personalizado deve ter entre {TamanhoMinimo} e {TamanhoMaximo} caracteres.";

        foreach (var caractere in codigo)
        {
            var ehLetraMaiuscula = caractere is >= 'A' and <= 'Z';
            var ehDigitoValido = caractere is >= '1' and <= '9';

            if (!ehLetraMaiuscula && !ehDigitoValido)
                return "O código deve conter apenas letras maiúsculas de A a Z e números de 1 a 9, sem o dígito 0, espaços ou caracteres especiais.";
        }

        return null;
    }
}
