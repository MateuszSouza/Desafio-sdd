using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EncurtadorLinks.Api.Infraestrutura.BancoDados.Migracoes
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "links",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    url_destino = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                    criado_em_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expira_em_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    total_acessos = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_links", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_links_codigo",
                table: "links",
                column: "codigo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "links");
        }
    }
}
