using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashFlow_.Migrations
{
    /// <inheritdoc />
    public partial class AdicionandoContaModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Conta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                    CartaoCredito = table.Column<bool>(type: "INTEGER", nullable: false),
                    LimiteFatura = table.Column<decimal>(type: "TEXT", nullable: false),
                    Voucher = table.Column<bool>(type: "INTEGER", nullable: false),
                    LimiteVoucher = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conta", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Conta");
        }
    }
}
