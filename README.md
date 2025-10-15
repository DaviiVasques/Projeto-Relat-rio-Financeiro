# Projeto Relatório Financeiro

Este é um projeto de aplicação web ASP.NET Core MVC para gerenciamento de relatórios financeiros. Permite gerenciar contas, categorias e transações, além de gerar relatórios financeiros.

## Funcionalidades

- **Gerenciamento de Contas**: Criar, editar, visualizar e excluir contas bancárias.
- **Gerenciamento de Categorias**: Organizar transações por categorias (ex.: Alimentação, Transporte).
- **Gerenciamento de Transações**: Registrar entradas e saídas financeiras associadas a contas e categorias.
- **Relatórios**: Geração de relatórios financeiros via API.
- **Serviços de Moeda**: Integração com serviços de conversão de moedas.

## Tecnologias Utilizadas

- **ASP.NET Core MVC**: Framework para desenvolvimento web.
- **Entity Framework Core**: ORM para acesso a dados.
- **SQLite**: Banco de dados leve e embutido.
- **C#**: Linguagem de programação.
- **HTML/CSS/JavaScript**: Para as views e interface do usuário.

## Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) ou superior.
- Um editor de código como Visual Studio ou VS Code.

## Instalação

1. Clone o repositório:
   ```
   git clone <url-do-repositorio>
   cd ProjetoRelatorioFinanceiro/RelatorioFinanceiro
   ```

2. Restaure os pacotes NuGet:
   ```
   dotnet restore
   ```

3. Execute as migrações do banco de dados (se aplicável):
   ```
   dotnet ef database update
   ```

4. Execute a aplicação:
   ```
   dotnet run
   ```

A aplicação estará disponível em `https://localhost:5001` ou `http://localhost:5000`.

## Uso

### Interface Web

- Acesse a página inicial para navegar pelos módulos.
- Use os controladores para gerenciar contas, categorias e transações.

### API

A aplicação inclui uma API para relatórios:

- **GET /api/reports**: Retorna relatórios financeiros.

Exemplo de uso com curl:
```
curl -X GET "https://localhost:5001/api/reports" -H "accept: application/json"
```

## Estrutura do Projeto

- **Controllers**: Controladores MVC para Accounts, Categories, Transactions e API Reports.
- **Models**: Classes de modelo para Account, Category e Transaction.
- **Data**: Contexto do banco de dados e inicialização.
- **Services**: Serviços para relatórios e conversão de moedas.
- **Views**: Páginas Razor para a interface do usuário.

## Banco de Dados

O projeto utiliza SQLite. O banco de dados é inicializado automaticamente com dados de exemplo via `DbInitializer`.

## Contribuição

1. Fork o projeto.
2. Crie uma branch para sua feature (`git checkout -b feature/nova-feature`).
3. Commit suas mudanças (`git commit -am 'Adiciona nova feature'`).
4. Push para a branch (`git push origin feature/nova-feature`).
5. Abra um Pull Request.

## Licença

Este projeto está licenciado sob a MIT License - veja o arquivo LICENSE para detalhes.
