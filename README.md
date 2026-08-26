# LH Pet

Aplicação web desenvolvida com ASP.NET Core MVC para exibir cadastros de clientes e fornecedores de uma clínica pet.

## Funcionalidades

- Exibição de uma lista de clientes.
- Exibição de uma lista de fornecedores.
- Tabelas responsivas estilizadas com Bootstrap.
- Separação da aplicação nos padrões Model, View e Controller.

## Tecnologias

- .NET 8
- ASP.NET Core MVC
- C#
- Razor (`.cshtml`)
- Bootstrap

## Estrutura MVC

- **Model**: define os dados das entidades `Cliente` e `Fornecedor`.
- **Controller**: cria as listas de dados e envia as informações para a View usando `ViewBag`.
- **View**: percorre as listas com `foreach` e exibe os dados em tabelas.

Principais arquivos:

```text
Controllers/HomeController.cs
Models/Cliente.cs
Models/Fornecedor.cs
Views/Home/Index.cshtml
```

## Como executar

É necessário ter o SDK do .NET 8 instalado.

1. Clone o repositório:

```bash
git clone https://github.com/Dr4gonPlus/DesenvolvendoUmaAplica-oWebMVC.git
```

2. Acesse a pasta do projeto:

```bash
cd DesenvolvendoUmaAplicaçãoWebMVC
```

3. Restaure as dependências e execute a aplicação:

```bash
dotnet restore
dotnet run
```

4. Abra no navegador o endereço informado pelo terminal, normalmente `http://localhost:5000` ou `https://localhost:5001`.

Para abrir o projeto no VS Code:

```bash
code .
```

## Teste de compilação

Para verificar se o projeto está correto, execute:

```bash
dotnet build
```

## Repositório

[GitHub - DesenvolvendoUmaAplicaçãoWebMVC](https://github.com/Dr4gonPlus/DesenvolvendoUmaAplica-oWebMVC)
