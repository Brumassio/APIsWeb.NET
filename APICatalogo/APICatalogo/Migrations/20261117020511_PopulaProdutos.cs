using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APICatalogo.Migrations
{
    /// <inheritdoc />
    public partial class PopulaProdutos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder mb)
        {
            mb.Sql("INSERT INTO Produtos (Name, Description, Price, ImageURL, Stock, Log, CategoryId) VALUES('Coca-Cola', 'Refrigerante de cola', 5.99, 'coca-cola.png', 10, NOW(), 1)");
            mb.Sql("INSERT INTO Produtos (Name, Description, Price, ImageURL, Stock, Log, CategoryId) VALUES('Hambúrguer', 'Hambúrguer artesanal com queijo e bacon', 12.99, 'hamburguer.png', 5, NOW(), 2)");
            mb.Sql("INSERT INTO Produtos (Name, Description, Price, ImageURL, Stock, Log, CategoryId) VALUES('Sorvete', 'Sorvete de chocolate com cobertura de caramelo', 8.99, 'sorvete.png', 8, NOW(), 3)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder mb)
        {
            mb.Sql("DELETE FROM Produtos");
        }
    }
}
