using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EXAMEN_U_II.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "operaciones",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    expresion = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    resultado = table.Column<decimal>(type: "TEXT", nullable: true),
                    es_valida = table.Column<bool>(type: "INTEGER", nullable: false),
                    error = table.Column<string>(type: "TEXT", nullable: true),
                    create_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operaciones", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pasos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    orden = table.Column<int>(type: "INTEGER", nullable: false),
                    token = table.Column<string>(type: "TEXT", nullable: false),
                    pila = table.Column<string>(type: "TEXT", nullable: false),
                    operacion_id = table.Column<Guid>(type: "TEXT", nullable: false),
                    create_date = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pasos", x => x.id);
                    table.ForeignKey(
                        name: "FK_pasos_operaciones_operacion_id",
                        column: x => x.operacion_id,
                        principalTable: "operaciones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_pasos_operacion_id",
                table: "pasos",
                column: "operacion_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "pasos");

            migrationBuilder.DropTable(
                name: "operaciones");
        }
    }
}
