using ProjetoRelatorioFinanceiro.Models;

namespace ProjetoRelatorioFinanceiro.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Accounts.Any() || context.Categories.Any() || context.Transactions.Any())
            {
                return; // DB has been seeded
            }

            // Seed Categories
            var categories = new Category[]
            {
                new Category { Name = "Alimentação", Description = "Gastos com comida e refeições" },
                new Category { Name = "Transporte", Description = "Gastos com transporte" },
                new Category { Name = "Saúde", Description = "Gastos médicos e saúde" },
                new Category { Name = "Educação", Description = "Gastos com educação" },
                new Category { Name = "Entretenimento", Description = "Gastos com lazer" },
                new Category { Name = "Moradia", Description = "Gastos com casa" },
                new Category { Name = "Vestuário", Description = "Gastos com roupas" },
                new Category { Name = "Tecnologia", Description = "Gastos com eletrônicos" }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            // Seed Accounts
            var accounts = new Account[]
            {
                new Account { Name = "João Silva", AccountNumber = "ACC001", Balance = 15000.00m },
                new Account { Name = "Maria Santos", AccountNumber = "ACC002", Balance = 25000.00m },
                new Account { Name = "Pedro Oliveira", AccountNumber = "ACC003", Balance = 18000.00m },
                new Account { Name = "Ana Costa", AccountNumber = "ACC004", Balance = 32000.00m },
                new Account { Name = "Carlos Ferreira", AccountNumber = "ACC005", Balance = 22000.00m },
                new Account { Name = "Sofia Rodrigues", AccountNumber = "ACC006", Balance = 28000.00m },
                new Account { Name = "Miguel Pereira", AccountNumber = "ACC007", Balance = 19000.00m },
                new Account { Name = "Luísa Gomes", AccountNumber = "ACC008", Balance = 35000.00m },
                new Account { Name = "André Martins", AccountNumber = "ACC009", Balance = 27000.00m },
                new Account { Name = "Beatriz Alves", AccountNumber = "ACC010", Balance = 31000.00m }
            };

            context.Accounts.AddRange(accounts);
            context.SaveChanges();

            // Seed Transactions (milhares de registros)
            var random = new Random();
            var transactions = new List<Transaction>();
            var startDate = new DateTime(2023, 1, 1);
            var endDate = DateTime.Now;

            for (int i = 1; i <= 10000; i++) // 10.000 transações
            {
                var account = accounts[random.Next(accounts.Length)];
                var category = categories[random.Next(categories.Length)];
                var transactionDate = startDate.AddDays(random.Next((endDate - startDate).Days));
                var amount = (decimal)(random.NextDouble() * 10000 - 5000); // Valores entre -5000 e 5000

                transactions.Add(new Transaction
                {
                    AccountId = account.Id,
                    CategoryId = category.Id,
                    Description = $"Transação {i}",
                    Amount = amount,
                    TransactionDate = transactionDate
                });
            }

            context.Transactions.AddRange(transactions);
            context.SaveChanges();
        }
    }
}
