using EncurtadorLinks.Api.Dominio;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class LinkEntidadeTestes
{
    [Fact]
    public void NovoLink_DeveIniciarComTotalAcessosIgualAZero()
    {
        var link = new Link();

        Assert.Equal(0L, link.TotalAcessos);
    }

    [Fact]
    public void EstaExpirado_QuandoNaoPossuiDataDeExpiracao_DeveRetornarFalso()
    {
        var link = new Link { ExpiraEmUtc = null };
        var agoraUtc = new DateTimeOffset(2026, 12, 8, 12, 0, 0, TimeSpan.Zero);

        Assert.False(link.EstaExpirado(agoraUtc));
    }

    [Fact]
    public void EstaExpirado_QuandoAgoraEhAnteriorAExpiracao_DeveRetornarFalso()
    {
        var expiracaoUtc = new DateTimeOffset(2026, 12, 8, 15, 0, 0, TimeSpan.Zero);
        var agoraUtc = expiracaoUtc.AddSeconds(-1);
        var link = new Link { ExpiraEmUtc = expiracaoUtc };

        Assert.False(link.EstaExpirado(agoraUtc));
    }

    [Fact]
    public void EstaExpirado_QuandoAgoraEhIgualAExpiracao_DeveRetornarFalso()
    {
        var expiracaoUtc = new DateTimeOffset(2026, 12, 8, 15, 0, 0, TimeSpan.Zero);
        var link = new Link { ExpiraEmUtc = expiracaoUtc };

        Assert.False(link.EstaExpirado(expiracaoUtc));
    }

    [Fact]
    public void EstaExpirado_QuandoAgoraEhPosteriorAExpiracao_DeveRetornarVerdadeiro()
    {
        var expiracaoUtc = new DateTimeOffset(2026, 12, 8, 15, 0, 0, TimeSpan.Zero);
        var agoraUtc = expiracaoUtc.AddTicks(1);
        var link = new Link { ExpiraEmUtc = expiracaoUtc };

        Assert.True(link.EstaExpirado(agoraUtc));
    }
}
