using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiAics.Migrations
{
    /// <inheritdoc />
    public partial class TentarAdicionar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carrinho_UsuariosJuri_UsuarioJuriId",
                table: "Carrinho");

            migrationBuilder.DropForeignKey(
                name: "FK_Pedido_UsuariosJuri_UsuarioJuriId",
                table: "Pedido");

            migrationBuilder.DropForeignKey(
                name: "FK_Produto_UsuariosJuri_UsuarioJuriId",
                table: "Produto");

            migrationBuilder.DropTable(
                name: "UsuariosJuri");

            migrationBuilder.DropIndex(
                name: "IX_Produto_UsuarioJuriId",
                table: "Produto");

            migrationBuilder.DropIndex(
                name: "IX_Pedido_UsuarioJuriId",
                table: "Pedido");

            migrationBuilder.DropIndex(
                name: "IX_Carrinho_UsuarioJuriId",
                table: "Carrinho");

            migrationBuilder.DropColumn(
                name: "UsuarioJuriId",
                table: "Produto");

            migrationBuilder.DropColumn(
                name: "UsuarioJuriId",
                table: "Pedido");

            migrationBuilder.DropColumn(
                name: "UsuarioJuriId",
                table: "Carrinho");

            migrationBuilder.AlterColumn<int>(
                name: "CategoriaId",
                table: "Produto",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CategoriaId",
                table: "Produto",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioJuriId",
                table: "Produto",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioJuriId",
                table: "Pedido",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsuarioJuriId",
                table: "Carrinho",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UsuariosJuri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CEP = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CNPJ = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    RazaoSocial = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Responsavel = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Senha = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Telefone = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosJuri", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Produto_UsuarioJuriId",
                table: "Produto",
                column: "UsuarioJuriId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedido_UsuarioJuriId",
                table: "Pedido",
                column: "UsuarioJuriId");

            migrationBuilder.CreateIndex(
                name: "IX_Carrinho_UsuarioJuriId",
                table: "Carrinho",
                column: "UsuarioJuriId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carrinho_UsuariosJuri_UsuarioJuriId",
                table: "Carrinho",
                column: "UsuarioJuriId",
                principalTable: "UsuariosJuri",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Pedido_UsuariosJuri_UsuarioJuriId",
                table: "Pedido",
                column: "UsuarioJuriId",
                principalTable: "UsuariosJuri",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Produto_UsuariosJuri_UsuarioJuriId",
                table: "Produto",
                column: "UsuarioJuriId",
                principalTable: "UsuariosJuri",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
