# CRUD de Filmes em C#

### **Descrição**

Este projeto é uma aplicação de console desenvolvida em **C#** que simula um sistema de gerenciamento de filmes. Ele implementa as quatro operações fundamentais de um **CRUD (Create, Read, Update, Delete)**: adicionar, listar, buscar, atualizar e excluir filmes. O objetivo principal é consolidar os conhecimentos de **Programação Orientada a Objetos (POO)**, utilizando classes para representar entidades e serviços, garantindo um código limpo e organizado.

---

### **Funcionalidades**

O programa oferece um menu interativo com as seguintes opções:

* **Adicionar Novo Filme**: Cadastra um novo filme com título e ano de lançamento.
* **Listar Todos os Filmes**: Exibe a lista completa de filmes cadastrados.
* **Buscar Filme por ID**: Encontra e mostra os dados de um filme específico a partir de seu ID.
* **Atualizar Filme**: Permite modificar o título e/ou o ano de lançamento de um filme existente.
* **Excluir Filme**: Remove um filme do sistema com base em seu ID, após uma confirmação.

---

### **Estrutura do Projeto**

O código está dividido em classes com responsabilidades bem definidas, seguindo o princípio da **separação de responsabilidades**:

* **`Filme.cs`**: A classe de entidade que representa um filme. Ela possui propriedades para **ID**, **Título** e **Ano de Lançamento**. O ID é gerado automaticamente, garantindo que cada filme seja único.
* **`FilmeService.cs`**: A classe de serviço que encapsula a lógica de negócio do CRUD. Ela gerencia a lista de filmes, provendo os métodos para **adicionar**, **listar**, **buscar**, **atualizar** e **excluir**.
* **`Program.cs`**: O ponto de entrada da aplicação. Contém o `Main` e a lógica de interface com o usuário, exibindo o menu e chamando os métodos do `FilmeService` com base na escolha do usuário.

---

### **Tecnologias Utilizadas**

* **C#**: Linguagem de programação.
* **.NET**: Framework de desenvolvimento.
* **POO**: Aplicação de classes e encapsulamento para organizar o código.
* **Console I/O**: Interação com o usuário via terminal.

---

### **Como Executar**

1.  Clone este repositório para sua máquina local.
2.  Navegue até o diretório do projeto.
3.  Execute o comando `dotnet run` no terminal.
4.  O menu interativo será exibido, permitindo que você comece a gerenciar a lista de filmes.

---

### **Aprendizados**

Este projeto foi fundamental para praticar:

* **CRUD**: A implementação completa de um sistema de gerenciamento de dados básico.
* **Encapsulamento**: A separação da lógica de dados (`Filme`) e da lógica de negócio (`FilmeService`) para criar um código mais modular e fácil de manter.
* **Interação com o Usuário**: Como construir uma interface de console funcional e responsiva, com validações de entrada para evitar erros.

### **Diagrama de Classes (UML)**

```mermaid
classDiagram
    class Filme {
        +int Id
        +string Titulo
        +int AnoLancamento
        +Filme(titulo, anoLancamento)
    }

    class FilmeService {
        -List~Filme~ _filmes
        +FilmeService()
        +void AdicionarFilme(Filme novoFilme)
        +void ListarFilme()
        +Filme BuscarPorId(int idFilme)
        +void AtualizarFilme(int id, string titulo, int novoAno)
        +void ExcluirFilme(int id)
    }

    class Program {
        +static void Main(String[] Args)
        -static int ValidarEntrada(string mensagem)
        -static string lerString(string mensagem)
        -static int lerInteiro(string mensagem)
        -static void Adicionar(FilmeService service)
        -static void Listar(FilmeService service)
        -static void BuscarId(FilmeService service)
        -static void Atualizar(FilmeService service)
        -static void Excluir(FilmeService service)
    }
