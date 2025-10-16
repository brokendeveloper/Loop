using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Loop.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb_Admins",
                columns: table => new
                {
                    iId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sNome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    sEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    sIdExterno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    dtDataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtDataAtualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_Admins", x => x.iId);
                });

            migrationBuilder.CreateTable(
                name: "tb_Gestores",
                columns: table => new
                {
                    iId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sNome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    sEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    sIdExterno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    iAdminId = table.Column<int>(type: "integer", nullable: false),
                    dtDataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtDataAtualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_Gestores", x => x.iId);
                    table.ForeignKey(
                        name: "FK_tb_Gestores_tb_Admins_iAdminId",
                        column: x => x.iAdminId,
                        principalTable: "tb_Admins",
                        principalColumn: "iId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_Estagiarios",
                columns: table => new
                {
                    iId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sNome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    sEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    sIdExterno = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sSetor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    iGestorId = table.Column<int>(type: "integer", nullable: false),
                    dtDataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtDataAtualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_Estagiarios", x => x.iId);
                    table.ForeignKey(
                        name: "FK_tb_Estagiarios_tb_Gestores_iGestorId",
                        column: x => x.iGestorId,
                        principalTable: "tb_Gestores",
                        principalColumn: "iId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_RegistrosDePontos",
                columns: table => new
                {
                    iId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    dtDataHoraEntrada = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtDataHoraSaida = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    iEstagiarioId = table.Column<int>(type: "integer", nullable: false),
                    dtDataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtDataAtualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_RegistrosDePontos", x => x.iId);
                    table.ForeignKey(
                        name: "FK_tb_RegistrosDePontos_tb_Estagiarios_iEstagiarioId",
                        column: x => x.iEstagiarioId,
                        principalTable: "tb_Estagiarios",
                        principalColumn: "iId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tb_SolicitacoesDeAjuste",
                columns: table => new
                {
                    iId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sJustificativa = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    dtNovaDataHoraEntrada = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtNovaDataHoraSaida = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    iStatus = table.Column<int>(type: "integer", nullable: false),
                    iEstagiarioId = table.Column<int>(type: "integer", nullable: false),
                    iRegistroPontoId = table.Column<int>(type: "integer", nullable: false),
                    dtDataCriacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    dtDataAtualizacao = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb_SolicitacoesDeAjuste", x => x.iId);
                    table.ForeignKey(
                        name: "FK_tb_SolicitacoesDeAjuste_tb_Estagiarios_iEstagiarioId",
                        column: x => x.iEstagiarioId,
                        principalTable: "tb_Estagiarios",
                        principalColumn: "iId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tb_SolicitacoesDeAjuste_tb_RegistrosDePontos_iRegistroPonto~",
                        column: x => x.iRegistroPontoId,
                        principalTable: "tb_RegistrosDePontos",
                        principalColumn: "iId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tb_Admins_sEmail",
                table: "tb_Admins",
                column: "sEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_Admins_sIdExterno",
                table: "tb_Admins",
                column: "sIdExterno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_Estagiarios_iGestorId",
                table: "tb_Estagiarios",
                column: "iGestorId");

            migrationBuilder.CreateIndex(
                name: "IX_tb_Estagiarios_sEmail",
                table: "tb_Estagiarios",
                column: "sEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_Estagiarios_sIdExterno",
                table: "tb_Estagiarios",
                column: "sIdExterno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_Gestores_iAdminId",
                table: "tb_Gestores",
                column: "iAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_tb_Gestores_sEmail",
                table: "tb_Gestores",
                column: "sEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_Gestores_sIdExterno",
                table: "tb_Gestores",
                column: "sIdExterno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tb_RegistrosDePontos_iEstagiarioId",
                table: "tb_RegistrosDePontos",
                column: "iEstagiarioId");

            migrationBuilder.CreateIndex(
                name: "IX_tb_SolicitacoesDeAjuste_iEstagiarioId",
                table: "tb_SolicitacoesDeAjuste",
                column: "iEstagiarioId");

            migrationBuilder.CreateIndex(
                name: "IX_tb_SolicitacoesDeAjuste_iRegistroPontoId",
                table: "tb_SolicitacoesDeAjuste",
                column: "iRegistroPontoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb_SolicitacoesDeAjuste");

            migrationBuilder.DropTable(
                name: "tb_RegistrosDePontos");

            migrationBuilder.DropTable(
                name: "tb_Estagiarios");

            migrationBuilder.DropTable(
                name: "tb_Gestores");

            migrationBuilder.DropTable(
                name: "tb_Admins");
        }
    }
}
