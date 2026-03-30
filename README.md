# ControleDeFuncionarios

Projeto desenvolvido em **C#** para simular um **sistema de cadastro de funcionários em console**, com persistência em **SQL Server** utilizando **Dapper** e exportação adicional dos dados em **JSON**.

O objetivo deste projeto é praticar conceitos de programação orientada a objetos, validação de dados, integração com banco de dados relacional, organização em pastas e serialização de objetos.

---

## Sobre o projeto

O **ControleDeFuncionarios** foi criado como projeto de estudo prático para reforçar conhecimentos em:

- C#
- Console Application
- Programação Orientada a Objetos
- DataAnnotations
- Dapper
- SQL Server LocalDB
- Serialização em JSON
- Organização em camadas simples

A aplicação foi organizada com divisão simples e didática em:

- **Controllers** → responsável pelo fluxo de cadastro
- **Entites** → responsável pelas entidades do sistema
- **Repositories** → responsável pela persistência dos dados

---

## Funcionalidades atuais

- Cadastro de funcionário via console
- Leitura de dados pessoais e de endereço
- Validação de dados com DataAnnotations
- Inserção em banco de dados com stored procedure
- Exportação dos dados para arquivo JSON
- Estrutura separada por pastas

---

## Estrutura do projeto

```bash
ControleDeFuncionarios/
├── Controllers/
│   └── FuncionarioController.cs
├── Entites/
│   ├── Funcionario.cs
│   └── Endereco.cs
├── Repositories/
│   └── FuncionarioRepository.cs
├── Program.cs
└── ControleDeFuncionarios.csproj
