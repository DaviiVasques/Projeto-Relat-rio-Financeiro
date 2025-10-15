using Microsoft.EntityFrameworkCore;
using ProjetoRelatorioFinanceiro.Data;
using ProjetoRelatorioFinanceiro.Models;

namespace ProjetoRelatorioFinanceiro.Services
{
    public class ReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Top 10 Clientes por Volume de Transação no Último Trimestre
        public async Task<List<dynamic>> GetTop10ClientsByTransactionVolumeLastQuarterAsync()
        {
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);

            var result = await Task.Run(() =>
                _context.Transactions
                    .Where(t => t.TransactionDate >= threeMonthsAgo)
                    .GroupBy(t => t.Account)
                    .Select(g => new
                    {
                        ClientName = g.Key.Name,
                        TotalVolume = g.Sum(t => t.Amount > 0 ? t.Amount : -t.Amount)
                    })
                    .AsEnumerable()
                    .OrderByDescending(x => x.TotalVolume)
                    .Take(10)
                    .ToList()
            );

            return result.Cast<dynamic>().ToList();
        }

        // Relatório de Transações por Categoria
        public async Task<List<dynamic>> GetTransactionsByCategoryAsync(DateTime startDate, DateTime endDate)
        {
            var result = await Task.Run(() =>
                _context.Transactions
                    .Where(t => t.TransactionDate >= startDate && t.TransactionDate <= endDate)
                    .GroupBy(t => t.Category)
                    .Select(g => new
                    {
                        CategoryName = g.Key.Name,
                        TotalAmount = g.Sum(t => t.Amount),
                        TransactionCount = g.Count()
                    })
                    .AsEnumerable()
                    .OrderByDescending(x => x.TotalAmount)
                    .ToList()
            );

            return result.Cast<dynamic>().ToList();
        }

        // Relatório de Saldos de Contas
        public async Task<List<dynamic>> GetAccountBalancesAsync()
        {
            var result = await Task.Run(() =>
                _context.Accounts
                    .Select(a => new
                    {
                        AccountName = a.Name,
                        AccountNumber = a.AccountNumber,
                        Balance = a.Balance,
                        TransactionCount = a.Transactions.Count
                    })
                    .AsEnumerable()
                    .OrderByDescending(x => x.Balance)
                    .ToList()
            );

            return result.Cast<dynamic>().ToList();
        }

        // Relatório de Transações com Filtros
        public async Task<List<dynamic>> GetFilteredTransactionsAsync(
            DateTime? startDate = null,
            DateTime? endDate = null,
            int? accountId = null,
            int? categoryId = null,
            int page = 1,
            int pageSize = 50)
        {
            var query = _context.Transactions
                .Include(t => t.Account)
                .Include(t => t.Category)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(t => t.TransactionDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(t => t.TransactionDate <= endDate.Value);

            if (accountId.HasValue)
                query = query.Where(t => t.AccountId == accountId.Value);

            if (categoryId.HasValue)
                query = query.Where(t => t.CategoryId == categoryId.Value);

            var result = await query
                .OrderByDescending(t => t.TransactionDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new
                {
                    TransactionId = t.Id,
                    AccountName = t.Account.Name,
                    CategoryName = t.Category.Name,
                    Description = t.Description,
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate
                })
                .ToListAsync();

            return result.Cast<dynamic>().ToList();
        }

        // Estatísticas Gerais
        public async Task<dynamic> GetGeneralStatisticsAsync()
        {
            var totalTransactions = await _context.Transactions.CountAsync();
            var totalAccounts = await _context.Accounts.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var totalBalance = await _context.Accounts.SumAsync(a => a.Balance);
            var transactions = await _context.Transactions.ToListAsync();
            var averageTransactionAmount = transactions.Any() ? transactions.Average(t => Math.Abs(t.Amount)) : 0;

            return new
            {
                TotalTransactions = totalTransactions,
                TotalAccounts = totalAccounts,
                TotalCategories = totalCategories,
                TotalBalance = totalBalance,
                AverageTransactionAmount = averageTransactionAmount
            };
        }
    }
}
