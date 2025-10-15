using System.ComponentModel.DataAnnotations;

namespace ProjetoRelatorioFinanceiro.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        // Relacionamento com Transactions
        public ICollection<Transaction> Transactions { get; set; }
    }
}
