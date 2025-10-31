using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiAics.Migrations
{
    /// <inheritdoc />
    public partial class AjustarCEPUsuarioJuri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produto_UsuariosJuri_UsuarioJuriModelId",
                table: "Produto");

            migrationBuilder.DropForeignKey(
                name: "FK_Produto_Usuarios_UsuarioModelId",
                table: "Produto");

            migrationBuilder.DropIndex(
                name: "IX_Produto_UsuarioJuriModelId",
                table: "Produto");

            migrationBuilder.DropIndex(
                name: "IX_Produto_UsuarioModelId",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "UsuarioJuriModelId",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "UsuarioModelId",
                table: "Produto");

            migrationBuilder.AlterColumn<string>(
                name: "CEP",
                table: "UsuariosJuri",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CEP",
                table: "UsuariosJuri",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioJuriModelId",
                table: "Produto",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioModelId",
                table: "Produto",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Produto_UsuarioJuriModelId",
                table: "Produto",
                column: "UsuarioJuriModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Produto_UsuarioModelId",
                table: "Produto",
                column: "UsuarioModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produto_UsuariosJuri_UsuarioJuriModelId",
                table: "Produto",
                column: "UsuarioJuriModelId",
                principalTable: "UsuariosJuri",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Produto_Usuarios_UsuarioModelId",
                table: "Produto",
                column: "UsuarioModelId",
                principalTable: "Usuarios",
                principalColumn: "Id");
        }
    }
}
