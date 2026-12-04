using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VotAppApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Candidato",
                columns: table => new
                {
                    IdCandidato = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCandidato = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    PartidoCoalicion = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Candidato", x => x.IdCandidato);
                });

            migrationBuilder.CreateTable(
                name: "ListaNominal",
                columns: table => new
                {
                    IdListaNominal = table.Column<byte>(type: "tinyint", nullable: false),
                    NombreEstado = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaNominal", x => x.IdListaNominal);
                });

            migrationBuilder.CreateTable(
                name: "Administrador",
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
                    table.PrimaryKey("PK_Administrador", x => x.IdAdministrador);
                    table.ForeignKey(
                        name: "FK_Administrador_ListaNominal",
                        column: x => x.FKIdListaNominal,
                        principalTable: "ListaNominal",
                        principalColumn: "IdListaNominal");
                });

            migrationBuilder.CreateTable(
                name: "Votante",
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
                    table.PrimaryKey("PK_Votante", x => x.ClaveElector);
                    table.ForeignKey(
                        name: "FK_Votante_ListaNominal",
                        column: x => x.FKIdListaNominal,
                        principalTable: "ListaNominal",
                        principalColumn: "IdListaNominal");
                });

            migrationBuilder.CreateTable(
                name: "Voto",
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
                    table.PrimaryKey("PK_Voto", x => x.IdVoto);
                    table.ForeignKey(
                        name: "FK_Voto_Candidato",
                        column: x => x.FKIdCandidato,
                        principalTable: "Candidato",
                        principalColumn: "IdCandidato");
                    table.ForeignKey(
                        name: "FK_Voto_ListaNominal",
                        column: x => x.FKIdListaNominal,
                        principalTable: "ListaNominal",
                        principalColumn: "IdListaNominal");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Administrador_FKIdListaNominal",
                table: "Administrador",
                column: "FKIdListaNominal");

            migrationBuilder.CreateIndex(
                name: "UQ_Administrador_Correo",
                table: "Administrador",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_ListaNominal_Nombre",
                table: "ListaNominal",
                column: "NombreEstado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Votante_FKIdListaNominal",
                table: "Votante",
                column: "FKIdListaNominal");

            migrationBuilder.CreateIndex(
                name: "UQ_Votante_Correo",
                table: "Votante",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ_Votante_Telefono",
                table: "Votante",
                column: "Telefono",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Voto_FKIdCandidato",
                table: "Voto",
                column: "FKIdCandidato");

            migrationBuilder.CreateIndex(
                name: "IX_Voto_FKIdListaNominal",
                table: "Voto",
                column: "FKIdListaNominal");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Administrador");

            migrationBuilder.DropTable(
                name: "Votante");

            migrationBuilder.DropTable(
                name: "Voto");

            migrationBuilder.DropTable(
                name: "Candidato");

            migrationBuilder.DropTable(
                name: "ListaNominal");
        }
    }
}
