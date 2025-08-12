using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace appChamados.Migrations
{
    /// <inheritdoc />
    public partial class RemoveColunasX : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chamados_Funcionarios_ResponsavelId",
                table: "Chamados");

            migrationBuilder.DropForeignKey(
                name: "FK_Chamados_Funcionarios_SolicitanteId",
                table: "Chamados");

            migrationBuilder.DropIndex(
                name: "IX_Chamados_ResponsavelId",
                table: "Chamados");

            migrationBuilder.DropIndex(
                name: "IX_Chamados_SolicitanteId",
                table: "Chamados");

            migrationBuilder.DropColumn(
                name: "ResponsavelId",
                table: "Chamados");

            migrationBuilder.DropColumn(
                name: "SolicitanteId",
                table: "Chamados");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResponsavelId",
                table: "Chamados",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SolicitanteId",
                table: "Chamados",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Chamados_ResponsavelId",
                table: "Chamados",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_Chamados_SolicitanteId",
                table: "Chamados",
                column: "SolicitanteId");

            migrationBuilder.AddForeignKey(
                name: "FK_Chamados_Funcionarios_ResponsavelId",
                table: "Chamados",
                column: "ResponsavelId",
                principalTable: "Funcionarios",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Chamados_Funcionarios_SolicitanteId",
                table: "Chamados",
                column: "SolicitanteId",
                principalTable: "Funcionarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
