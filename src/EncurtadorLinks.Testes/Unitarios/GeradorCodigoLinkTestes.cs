using EncurtadorLinks.Api.Aplicacao;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class GeradorCodigoLinkTestes
{
    private readonly GeradorCodigoLink _gerador = new();

    [Fact]
    public void Gerar_DeveRetornarCodigoComSeteCaracteres()
    {
        var codigo = _gerador.Gerar();

        Assert.Equal(GeradorCodigoLink.TamanhoCodigoAutomatico, codigo.Length);
        Assert.Equal(7, codigo.Length);
    }

    [Fact]
    public void Alfabeto_DeveConterApenasMaiusculasAZEDigitos1A9SemZero()
    {
        const string alfabetoEsperado = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789";

        Assert.Equal(alfabetoEsperado, GeradorCodigoLink.Alfabeto);
        Assert.Equal(35, GeradorCodigoLink.Alfabeto.Length);
        Assert.DoesNotContain('0', GeradorCodigoLink.Alfabeto);
    }

    [Fact]
    public void Gerar_EmMultiplasExecucoes_DeveRespeitarFormatoEAlfabetoPermitido()
    {
        for (var i = 0; i < 1000; i++)
        {
            var codigo = _gerador.Gerar();

            Assert.Equal(7, codigo.Length);
            Assert.DoesNotContain('0', codigo);

            foreach (var caractere in codigo)
            {
                var ehValido = caractere is (>= 'A' and <= 'Z') or (>= '1' and <= '9');
                Assert.True(ehValido, $"Caractere inválido gerado: '{caractere}' no código '{codigo}'.");
            }
        }
    }

    [Fact]
    public void Gerar_EmChamadasConsecutivas_DeveProduzirCodigosAleatorios()
    {
        var codigos = Enumerable.Range(0, 100)
            .Select(_ => _gerador.Gerar())
            .ToHashSet(StringComparer.Ordinal);

        Assert.True(codigos.Count >= 95, $"Esperava alta variabilidade nos códigos gerados, mas obteve apenas {codigos.Count} distintos.");
    }
}
