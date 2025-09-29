# Mini Loja Virtual em C#

Este é um projeto de exemplo de uma pequena loja virtual desenvolvida em C# com WPF, seguindo as melhores práticas de desenvolvimento de software como SOLID, testes unitários e versionamento com Git.

## Funcionalidades

* Listagem de produtos.
* Adição de produtos ao carrinho de compras.
* Visualização do total do carrinho.
* Simulação de compra.

## Tecnologias Utilizadas

* **.NET** e **C#**
* **WPF** para a Interface Gráfica
* **xUnit** para Testes Unitários
* **Padrão MVVM** para separação de responsabilidades na UI

## Estrutura do Projeto

A solução está organizada em uma arquitetura de camadas para promover a separação de responsabilidades:

* `Core/`: Contém as entidades de domínio e interfaces (agnóstico de tecnologia).
* `Infrastructure/`: Contém as implementações de acesso a dados (banco de dados em memória).
* `WPFUI/`: A camada de apresentação (interface gráfica do usuário).
* `Tests/`: Projeto com os testes unitários da lógica de negócio.

## Como Executar o Projeto

1. Clone o repositório.
2. Certifique-se de ter o .NET SDK instalado.
3. Abra o terminal na raiz do projeto e execute o comando:

```bash
dotnet run --project WPFUI
```

## Como Rodar os Testes

Para rodar os testes unitários, execute o comando:

```bash
dotnet test
```
