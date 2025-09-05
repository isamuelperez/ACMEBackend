using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ACME.Infrasctructure.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CuentasAhorro",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroCuenta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SaldoTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoEnCanje = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoDisponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstadoCuenta = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentasAhorro", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Personas",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoDocumento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personas", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "MovimientosCuentaAhorro",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CuentaAhorroID = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TipoMovimiento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaTransaccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumeroTransaccionUnico = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosCuentaAhorro", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovimientosCuentaAhorro_CuentasAhorro_CuentaAhorroID",
                        column: x => x.CuentaAhorroID,
                        principalTable: "CuentasAhorro",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CuentasAhorroTitulares",
                columns: table => new
                {
                    CuentaAhorroID = table.Column<int>(type: "int", nullable: false),
                    PersonaID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentasAhorroTitulares", x => new { x.CuentaAhorroID, x.PersonaID });
                    table.ForeignKey(
                        name: "FK_CuentasAhorroTitulares_CuentasAhorro_CuentaAhorroID",
                        column: x => x.CuentaAhorroID,
                        principalTable: "CuentasAhorro",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CuentasAhorroTitulares_Personas_PersonaID",
                        column: x => x.PersonaID,
                        principalTable: "Personas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonasJuridicas",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    NIT = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RazonSocial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoEmpresa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RepresentanteLegalID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasJuridicas", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PersonasJuridicas_Personas_ID",
                        column: x => x.ID,
                        principalTable: "Personas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonasJuridicas_Personas_RepresentanteLegalID",
                        column: x => x.RepresentanteLegalID,
                        principalTable: "Personas",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PersonasNaturales",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Nombres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Apellidos = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartamentoResidencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MunicipioResidencia = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasNaturales", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PersonasNaturales_Personas_ID",
                        column: x => x.ID,
                        principalTable: "Personas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TarjetasCredito",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Franquicia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumeroTarjeta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CupoAprobado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CupoDisponible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalPagar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstadoTarjeta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TitularID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TarjetasCredito", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TarjetasCredito_Personas_TitularID",
                        column: x => x.TitularID,
                        principalTable: "Personas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonasRoles",
                columns: table => new
                {
                    PersonaID = table.Column<int>(type: "int", nullable: false),
                    RolID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonasRoles", x => new { x.PersonaID, x.RolID });
                    table.ForeignKey(
                        name: "FK_PersonasRoles_Personas_PersonaID",
                        column: x => x.PersonaID,
                        principalTable: "Personas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonasRoles_Roles_RolID",
                        column: x => x.RolID,
                        principalTable: "Roles",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Accionistas",
                columns: table => new
                {
                    PersonaJuridicaID = table.Column<int>(type: "int", nullable: false),
                    AccionistaID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accionistas", x => new { x.PersonaJuridicaID, x.AccionistaID });
                    table.ForeignKey(
                        name: "FK_Accionistas_PersonasJuridicas_PersonaJuridicaID",
                        column: x => x.PersonaJuridicaID,
                        principalTable: "PersonasJuridicas",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Accionistas_Personas_AccionistaID",
                        column: x => x.AccionistaID,
                        principalTable: "Personas",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "MovimientosTarjetaCredito",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TarjetaCreditoID = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TipoMovimiento = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaTransaccion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NumeroTransaccionUnico = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientosTarjetaCredito", x => x.ID);
                    table.ForeignKey(
                        name: "FK_MovimientosTarjetaCredito_TarjetasCredito_TarjetaCreditoID",
                        column: x => x.TarjetaCreditoID,
                        principalTable: "TarjetasCredito",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Accionistas_AccionistaID",
                table: "Accionistas",
                column: "AccionistaID");

            migrationBuilder.CreateIndex(
                name: "IX_CuentasAhorroTitulares_PersonaID",
                table: "CuentasAhorroTitulares",
                column: "PersonaID");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosCuentaAhorro_CuentaAhorroID",
                table: "MovimientosCuentaAhorro",
                column: "CuentaAhorroID");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosTarjetaCredito_TarjetaCreditoID",
                table: "MovimientosTarjetaCredito",
                column: "TarjetaCreditoID");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasJuridicas_NIT",
                table: "PersonasJuridicas",
                column: "NIT",
                unique: true,
                filter: "[NIT] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasJuridicas_RepresentanteLegalID",
                table: "PersonasJuridicas",
                column: "RepresentanteLegalID");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasNaturales_NumeroDocumento",
                table: "PersonasNaturales",
                column: "NumeroDocumento",
                unique: true,
                filter: "[NumeroDocumento] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonasRoles_RolID",
                table: "PersonasRoles",
                column: "RolID");

            migrationBuilder.CreateIndex(
                name: "IX_TarjetasCredito_TitularID",
                table: "TarjetasCredito",
                column: "TitularID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Accionistas");

            migrationBuilder.DropTable(
                name: "CuentasAhorroTitulares");

            migrationBuilder.DropTable(
                name: "MovimientosCuentaAhorro");

            migrationBuilder.DropTable(
                name: "MovimientosTarjetaCredito");

            migrationBuilder.DropTable(
                name: "PersonasNaturales");

            migrationBuilder.DropTable(
                name: "PersonasRoles");

            migrationBuilder.DropTable(
                name: "PersonasJuridicas");

            migrationBuilder.DropTable(
                name: "CuentasAhorro");

            migrationBuilder.DropTable(
                name: "TarjetasCredito");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Personas");
        }
    }
}
