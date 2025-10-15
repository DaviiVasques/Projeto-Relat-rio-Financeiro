using System.ComponentModel.DataAnnotations;

namespace ProjetoRelatorioFinanceiro.Models
{
    public class Account
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string AccountNumber { get; set; }

        public decimal Balance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Relacionamento com Transactions
        public ICollection<Transaction> Transactions { get; set; }
    }
}
