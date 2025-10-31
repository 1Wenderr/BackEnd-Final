using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiAics.Migrations
{
    /// <inheritdoc />
    public partial class ParaSenai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProdutoId",
                table: "Pagamento",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Pagamento_ProdutoId",
                table: "Pagamento",
                column: "ProdutoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagamento_Produto_ProdutoId",
                table: "Pagamento",
                column: "ProdutoId",
                principalTable: "Produto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagamento_Produto_ProdutoId",
                table: "Pagamento");

            migrationBuilder.DropIndex(
                name: "IX_Pagamento_ProdutoId",
                table: "Pagamento");

            migrationBuilder.DropColumn(
                name: "ProdutoId",
                table: "Pagamento");
        }
    }
}
