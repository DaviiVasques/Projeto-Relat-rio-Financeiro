using Microsoft.AspNetCore.Mvc;
using ProjetoRelatorioFinanceiro.Services;

namespace ProjetoRelatorioFinanceiro.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly ReportService _reportService;
        private readonly CurrencyService _currencyService;

        public ReportsController(ReportService reportService, CurrencyService currencyService)
        {
            _reportService = reportService;
            _currencyService = currencyService;
        }

        // GET: api/reports/top-clients
        [HttpGet("top-clients")]
        public async Task<IActionResult> GetTop10ClientsByTransactionVolume()
        {
            try
            {
                var result = await _reportService.GetTop10ClientsByTransactionVolumeLastQuarterAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Erro interno do servidor", message = ex.Message });
            }
        }

        // GET: api/reports/transactions-by-category?startDate=2023-01-01&endDate=2023-12-31
        [HttpGet("transactions-by-category")]
        public async Task<IActionResult> GetTransactionsByCategory([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            try
            {
                var result = await _reportService.GetTransactionsByCategoryAsync(startDate, endDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Erro interno do servidor", message = ex.Message });
            }
        }

        // GET: api/reports/account-balances
        [HttpGet("account-balances")]
        public async Task<IActionResult> GetAccountBalances()
        {
            try
            {
                var result = await _reportService.GetAccountBalancesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Erro interno do servidor", message = ex.Message });
            }
        }

        // GET: api/reports/transactions?startDate=2023-01-01&endDate=2023-12-31&accountId=1&categoryId=1&page=1&pageSize=50
        [HttpGet("transactions")]
        public async Task<IActionResult> GetFilteredTransactions(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] int? accountId,
            [FromQuery] int? categoryId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var result = await _reportService.GetFilteredTransactionsAsync(startDate, endDate, accountId, categoryId, page, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Erro interno do servidor", message = ex.Message });
            }
        }

        // GET: api/reports/statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetGeneralStatistics()
        {
            try
            {
                var result = await _reportService.GetGeneralStatisticsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Erro interno do servidor", message = ex.Message });
            }
        }

        // GET: api/reports/exchange-rate?from=USD&to=BRL&amount=100
        [HttpGet("exchange-rate")]
        public async Task<IActionResult> GetExchangeRate([FromQuery] string from, [FromQuery] string to, [FromQuery] decimal amount)
        {
            try
            {
                var rate = await _currencyService.GetExchangeRateAsync(from, to);
                var convertedAmount = await _currencyService.ConvertCurrencyAsync(amount, from, to);

                return Ok(new
                {
                    FromCurrency = from,
                    ToCurrency = to,
                    ExchangeRate = rate,
                    OriginalAmount = amount,
                    ConvertedAmount = convertedAmount
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Erro interno do servidor", message = ex.Message });
            }
        }
    }
}
