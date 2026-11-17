using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APICatalogo.Models
{
    [Table("Produtos")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "O nome do produto é obrigatório")]
        [StringLength(80, ErrorMessage = "O nome do produto deve ter no máximo 100 caracteres")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "A descrição do produto é obrigatória")]
        [StringLength(300, ErrorMessage = "A descrição do produto deve ter no máximo 300 caracteres")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "O preço do produto é obrigatório")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "A URL da imagem é obrigatória")]
        [StringLength(300, ErrorMessage = "A URL da imagem deve ter no máximo 300 caracteres")]
        public string? ImageURL { get; set; }
        public float Stock { get; set; }
        public DateTime Log { get; set; }
        public int CategoryId { get; set; }
        public Category? Category  { get; set; }
    }
}
