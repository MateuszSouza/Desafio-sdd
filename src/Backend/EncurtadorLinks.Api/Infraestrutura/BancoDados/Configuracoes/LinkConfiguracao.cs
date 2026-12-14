using EncurtadorLinks.Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EncurtadorLinks.Api.Infraestrutura.BancoDados.Configuracoes;

public sealed class LinkConfiguracao : IEntityTypeConfiguration<Link>
{
    public void Configure(EntityTypeBuilder<Link> builder)
    {
        builder.ToTable("links");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .HasColumnName("id");

        builder.Property(l => l.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(20)
            .IsRequired();

        builder.HasIndex(l => l.Codigo)
            .IsUnique()
            .HasDatabaseName("ix_links_codigo");

        builder.Property(l => l.UrlDestino)
            .HasColumnName("url_destino")
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(l => l.CriadoEmUtc)
            .HasColumnName("criado_em_utc")
            .IsRequired();

        builder.Property(l => l.ExpiraEmUtc)
            .HasColumnName("expira_em_utc");

        builder.Property(l => l.TotalAcessos)
            .HasColumnName("total_acessos")
            .HasDefaultValue(0L)
            .IsRequired();
    }
}
