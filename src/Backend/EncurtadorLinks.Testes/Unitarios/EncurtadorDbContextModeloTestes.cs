using EncurtadorLinks.Api.Dominio;
using EncurtadorLinks.Api.Infraestrutura.BancoDados;
using Microsoft.EntityFrameworkCore;

namespace EncurtadorLinks.Testes.Unitarios;

public sealed class EncurtadorDbContextModeloTestes
{
    private static EncurtadorDbContext CriarContextoEmMemoriaDeModelo()
    {
        var opcoes = new DbContextOptionsBuilder<EncurtadorDbContext>()
            .UseNpgsql()
            .Options;

        return new EncurtadorDbContext(opcoes);
    }

    [Fact]
    public void Modelo_DeveMapearEntidadeLinkParaTabelaLinksComChavePrimariaId()
    {
        using var contexto = CriarContextoEmMemoriaDeModelo();
        var entidade = contexto.Model.FindEntityType(typeof(Link));

        Assert.NotNull(entidade);
        Assert.Equal("links", entidade.GetTableName());

        var chavePrimaria = entidade.FindPrimaryKey();
        Assert.NotNull(chavePrimaria);
        var propriedadeChave = Assert.Single(chavePrimaria.Properties);
        Assert.Equal(nameof(Link.Id), propriedadeChave.Name);
        Assert.Equal("id", propriedadeChave.GetColumnName());
    }

    [Fact]
    public void Modelo_DeveConfigurarCodigoComoObrigatorioTamanho20EIndiceUnico()
    {
        using var contexto = CriarContextoEmMemoriaDeModelo();
        var entidade = contexto.Model.FindEntityType(typeof(Link))!;
        var propriedadeCodigo = entidade.FindProperty(nameof(Link.Codigo));

        Assert.NotNull(propriedadeCodigo);
        Assert.Equal("codigo", propriedadeCodigo.GetColumnName());
        Assert.False(propriedadeCodigo.IsNullable);
        Assert.Equal(20, propriedadeCodigo.GetMaxLength());

        var indiceCodigo = entidade.GetIndexes()
            .SingleOrDefault(i => i.Properties.Any(p => p.Name == nameof(Link.Codigo)));

        Assert.NotNull(indiceCodigo);
        Assert.True(indiceCodigo.IsUnique);
        Assert.Equal("ix_links_codigo", indiceCodigo.GetDatabaseName());
    }

    [Fact]
    public void Modelo_DeveConfigurarDemaisColunasDaEntidadeLinkCorretamente()
    {
        using var contexto = CriarContextoEmMemoriaDeModelo();
        var entidade = contexto.Model.FindEntityType(typeof(Link))!;

        var urlDestino = entidade.FindProperty(nameof(Link.UrlDestino));
        Assert.NotNull(urlDestino);
        Assert.Equal("url_destino", urlDestino.GetColumnName());
        Assert.False(urlDestino.IsNullable);
        Assert.Equal(2048, urlDestino.GetMaxLength());

        var criadoEmUtc = entidade.FindProperty(nameof(Link.CriadoEmUtc));
        Assert.NotNull(criadoEmUtc);
        Assert.Equal("criado_em_utc", criadoEmUtc.GetColumnName());
        Assert.False(criadoEmUtc.IsNullable);

        var expiraEmUtc = entidade.FindProperty(nameof(Link.ExpiraEmUtc));
        Assert.NotNull(expiraEmUtc);
        Assert.Equal("expira_em_utc", expiraEmUtc.GetColumnName());
        Assert.True(expiraEmUtc.IsNullable);

        var totalAcessos = entidade.FindProperty(nameof(Link.TotalAcessos));
        Assert.NotNull(totalAcessos);
        Assert.Equal("total_acessos", totalAcessos.GetColumnName());
        Assert.False(totalAcessos.IsNullable);
        Assert.Equal(0L, totalAcessos.GetDefaultValue());
    }
}
