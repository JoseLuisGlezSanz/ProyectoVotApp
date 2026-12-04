using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VotAppApi.Migrations
{
    /// <inheritdoc />
    public partial class SyncVotAppDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Candidatos",
                columns: table => new
                {
                    IdCandidato = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCandidato = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    PartidoCoalicion = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidatos", x => x.IdCandidato);
                });

            migrationBuilder.CreateTable(
                name: "ListasNominales",
                columns: table => new
                {
                    IdListaNominal = table.Column<byte>(type: "tinyint", nullable: false),
                    NombreEstado = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListasNominales", x => x.IdListaNominal);
                });

            migrationBuilder.CreateTable(
                name: "Administradores",
                columns: table => new
                {
                    IdAdministrador = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Apellidos = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: false),
                    Correo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Contraseña = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    FechaConsulta = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FKIdListaNominal = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administradores", x => x.IdAdministrador);
                    table.ForeignKey(
                        name: "FK_Administrador_ListaNominal",
                        column: x => x.FKIdListaNominal,
                        principalTable: "ListasNominales",
                        principalColumn: "IdListaNominal");
                });

            migrationBuilder.CreateTable(
                name: "Votantes",
                columns: table => new
                {
                    ClaveElector = table.Column<string>(type: "char(18)", unicode: false, fixedLength: true, maxLength: 18, nullable: false),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Apellidos = table.Column<string>(type: "varchar(80)", unicode: false, maxLength: 80, nullable: false),
                    Correo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Telefono = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    EstadoCredencial = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    EstatusVotacion = table.Column<bool>(type: "bit", nullable: false),
                    Contraseña = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    FKIdListaNominal = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Votantes", x => x.ClaveElector);
                    table.ForeignKey(
                        name: "FK_Votante_ListaNominal",
                        column: x => x.FKIdListaNominal,
                        principalTable: "ListasNominales",
                        principalColumn: "IdListaNominal");
                });

            migrationBuilder.CreateTable(
                name: "Votos",
                columns: table => new
                {
                    IdVoto = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FechaHoraEmision = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())"),
                    FKIdListaNominal = table.Column<byte>(type: "tinyint", nullable: false),
                    FKIdCandidato = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Votos", x => x.IdVoto);
                    table.ForeignKey(
                        name: "FK_Voto_Candidato",
                        column: x => x.FKIdCandidato,
                        principalTable: "Candidatos",
                        principalColumn: "IdCandidato");
                    table.ForeignKey(
                        name: "FK_Voto_ListaNominal",
                        column: x => x.FKIdListaNominal,
                        principalTable: "ListasNominales",
                        principalColumn: "IdListaNominal");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Administradores_FKIdListaNominal",
                table: "Administradores",
                column: "FKIdListaNominal");

            migrationBuilder.CreateIndex(
                name: "UQ_Administrador_Correo",
                table: "Administradores",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_ListaNominal_Nombre",
                table: "ListasNominales",
                column: "NombreEstado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Votantes_FKIdListaNominal",
                table: "Votantes",
                column: "FKIdListaNominal");

            migrationBuilder.CreateIndex(
                name: "UQ_Votante_Correo",
                table: "Votantes",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Votante_Telefono",
                table: "Votantes",
                column: "Telefono",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Votos_FKIdCandidato",
                table: "Votos",
                column: "FKIdCandidato");

            migrationBuilder.CreateIndex(
                name: "IX_Votos_FKIdListaNominal",
                table: "Votos",
                column: "FKIdListaNominal");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Administradores");

            migrationBuilder.DropTable(
                name: "Votantes");

            migrationBuilder.DropTable(
                name: "Votos");

            migrationBuilder.DropTable(
                name: "Candidatos");

            migrationBuilder.DropTable(
                name: "ListasNominales");
        }
    }
}
