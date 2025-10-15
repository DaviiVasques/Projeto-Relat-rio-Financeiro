using System.ServiceModel;

namespace ProjetoRelatorioFinanceiro.Services
{
    // Interface para o serviço SOAP de câmbio
    [ServiceContract]
    public interface ICurrencyExchangeService
    {
        [OperationContract]
        Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency);
    }

    // Implementação fictícia do serviço SOAP
    public class CurrencyExchangeService : ICurrencyExchangeService
    {
        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            // Simulação de chamada para serviço externo
            await Task.Delay(100); // Simular latência

            // Taxas de câmbio fictícias (exemplo: USD para BRL)
            var exchangeRates = new Dictionary<string, decimal>
            {
                { "USD_BRL", 5.20m },
                { "EUR_BRL", 5.80m },
                { "GBP_BRL", 6.50m },
                { "BRL_USD", 0.19m },
                { "EUR_USD", 1.12m },
                { "GBP_USD", 1.25m }
            };

            var key = $"{fromCurrency}_{toCurrency}";
            if (exchangeRates.ContainsKey(key))
            {
                return exchangeRates[key];
            }

            // Taxa padrão se não encontrada
            return 1.0m;
        }
    }

    // Cliente SOAP para integração
    public class CurrencyService
    {
        private readonly ICurrencyExchangeService _currencyService;

        public CurrencyService()
        {
            // Em produção, injetar via DI
            _currencyService = new CurrencyExchangeService();
        }

        public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            return await _currencyService.GetExchangeRateAsync(fromCurrency, toCurrency);
        }

        // Método para converter valor usando taxa de câmbio
        public async Task<decimal> ConvertCurrencyAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            var rate = await GetExchangeRateAsync(fromCurrency, toCurrency);
            return amount * rate;
        }
    }
}
