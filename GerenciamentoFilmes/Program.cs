using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using Filmes.entities;
using NSFilmeService.entities;

class Program

{
    static void Main(String[] Args)
    {
        FilmeService filmeService = new FilmeService();
        bool sair = false;
        do
        {
            Console.WriteLine();
            Console.WriteLine("--- Sistema Filme ---\n");
            Console.WriteLine("1) Adicionar novo filme");
            Console.WriteLine("2) Listar todos os filmes");
            Console.WriteLine("3) Buscar filme por ID");
            Console.WriteLine("4) Atualizar filme");
            Console.WriteLine("5) Excluir filme");
            Console.WriteLine("0) Sair");
            Console.WriteLine("-------------------------------");

            switch (ValidarEntrada("Selecione uma opcao:"))
            {
                case 1:
                    Adicionar(filmeService);
                    continue;
                case 2:
                    Listar(filmeService);
                    continue;
                case 3:
                    BuscarId(filmeService);
                    continue;
                case 4:
                    Atualizar(filmeService);
                    continue;
                case 5:
                    Excluir(filmeService);
                    continue;
                case 0:
                    Console.WriteLine("Fechando programa");
                    sair = true;
                    break;
            }
        }
        while (sair == false);

    }

    private static int ValidarEntrada(string mensagem)
    {

        int valor;
        bool entrada = true;
        do
        {
            Console.WriteLine(mensagem);
            if (!int.TryParse(Console.ReadLine(), out valor) || valor > 5 || valor < 0)
            {
                Console.Write("\nValor digitado incoretamente. Tente novamente.\n\n");
                entrada = false;
            }
            else
            {
                entrada = true;
            }

        }
        while (entrada == false);
        return valor;
    }

    private static string lerString(string mensagem)
    {
        Console.Write(mensagem);
        string valor = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(valor))
        {
            Console.Write("Valor invalido. Digite Novamente!");
            valor = Console.ReadLine();
        }
        return valor;
    }

    private static int lerInteiro(string mensagem)
    {
        int valor;
        bool entrada = true;
        do
        {
            Console.Write(mensagem);
            if (!int.TryParse(Console.ReadLine(), out valor) || valor < 0)
            {
                Console.WriteLine("Digite um valor válido. Tente novamente");
                entrada = false;
            }
            else
            {
                entrada = true;
            }

        } while (entrada == false);
        return valor;

    }

    private static void Adicionar(FilmeService service)
    {
        Console.WriteLine("\n--- Adicionar Novo Filme ---");
        string titulo = lerString("Titulo: ");
        int ano = lerInteiro("Ano: ");

        Filme filme = new Filme(titulo: titulo, anoLancamento: ano);
        service.AdicionarFilme(filme);

        Console.WriteLine("\n Filme Adicionado com Sucesso");
    }

    private static void Listar(FilmeService service)
    {
        Console.WriteLine("--- Filmes Cadastrados ---");
        service.ListarFilme();
    }

    private static void BuscarId(FilmeService service)
    {
        Console.WriteLine("--- Buscar por ID ---");
        int id = lerInteiro("ID do Filme: ");
        Filme filmeEncontrado = service.BuscarPorId(id);

        if (filmeEncontrado != null)
        {
            Console.WriteLine("\nFilme Encontrado:");
            Console.WriteLine($"ID: {filmeEncontrado.Id}");
            Console.WriteLine($"Título: {filmeEncontrado.Titulo}");
            Console.WriteLine($"Ano de Lançamento: {filmeEncontrado.AnoLancamento}");
        }
        else
        {
            Console.WriteLine("\nFilme não encontrado.");
        }
    }

    private static void Atualizar(FilmeService service)
    {
        Console.WriteLine("--- Atualizar Filme --- ");
        int id = lerInteiro("Digite um ID: ");
        Filme filmeEncontrado = service.BuscarPorId(id);

        if (filmeEncontrado != null)
        {
            string novoNome = lerString($"Titulo cadastrado atualmente {filmeEncontrado.Titulo}: ");
            int novoAno = lerInteiro($"Ano cadastrado atualmente {filmeEncontrado.AnoLancamento}: ");

            service.AtualizarFilme(id, novoNome, novoAno);
        }
        else
        {
            Console.WriteLine("Id não cadastrado");
        }
    }

    private static void Excluir(FilmeService service)
    {
        Console.WriteLine(" --- Excluir Filme --- ");
        int id = lerInteiro("Digite o ID do Filme: ");
        Filme filmeEncontrado = service.BuscarPorId(id);

        if (filmeEncontrado != null)
        {
            Console.WriteLine($"Filme que será excluído {filmeEncontrado.Titulo} do ano {filmeEncontrado.AnoLancamento}");
            Console.WriteLine("Deseja Realmente deleta-lo? (S/N)");
            string confirmacao = Console.ReadLine();

            if (confirmacao == "s" || confirmacao == "S")
            {
                service.ExcluirFilme(id);
            }
            else
            {
                Console.WriteLine("O id não foi encontrado");
            }
        }
    }

}
