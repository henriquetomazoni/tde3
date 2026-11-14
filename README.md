# TDE3 - Sistema de Loja (.NET MAUI)

Aplicativo .NET MAUI com banco SQLite local para cadastro de **clientes**, **produtos** e
registro de **compras** (com itens, cálculo de total e controle de estoque).

## Funcionalidades

- **Clientes** - cadastrar, atualizar e excluir (nome, RG, telefone), com validação dos campos.
- **Produtos** - cadastrar, atualizar e excluir (nome, tipo, preço, estoque).
- **Compras** - escolher cliente, montar um carrinho com vários produtos, finalizar a compra
  (o estoque é baixado automaticamente) e consultar/excluir o histórico (a exclusão devolve o estoque).
- Não é possível excluir um cliente ou produto que já tenha compras registradas.

## Estrutura

```
tde3/
├── Models/        Cliente, Produto, Compra, ItemCompra (+ CompraResumo para o histórico)
├── Data/          LojaDatabase (conexão SQLite) e repositórios por entidade
├── Services/      IDialogService / DialogService (alertas)
├── ViewModels/    Lógica das telas (MVVM)
├── Views/         Telas em XAML
├── AppShell.xaml  Navegação por abas
└── MauiProgram.cs Injeção de dependência
```

Banco de dados: arquivo `loja.db3`, criado automaticamente em `FileSystem.AppDataDirectory`.

## Requisitos

- .NET SDK 10 com a workload do MAUI (`dotnet workload install maui`)
- Visual Studio 2026 (ou VS Code com a extensão .NET MAUI)

## Executando

```bash
dotnet build tde3/tde3.csproj -f net10.0-android
dotnet run   --project tde3/tde3.csproj -f net10.0-windows10.0.19041.0   # Windows
```
