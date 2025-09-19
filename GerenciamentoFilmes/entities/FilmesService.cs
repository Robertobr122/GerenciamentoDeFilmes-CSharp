namespace NSFilmeService.entities;

using System.ComponentModel;
using Filmes.entities;


class FilmeService
{
    private static List<Filme> _filmes = new List<Filme>();

    public FilmeService()
    {
    }

    public void AdicionarFilme(Filme novoFilme)
    {
        _filmes.Add(novoFilme);
    }

    public void ListarFilme()
    {
        if (_filmes.Count == 0)
        {
            Console.WriteLine("Lista Vazia");
        }

        foreach (Filme obj in _filmes)
        {
            Console.WriteLine($"Id: {obj.Id} \nFilme: {obj.Titulo}, Ano de Lançamento: {obj.AnoLancamento}");
        }
    }

    public Filme? BuscarPorId(int idFilme)
    {
        foreach (Filme obj in _filmes)
        {
            if (obj.Id == idFilme)
            {
                return obj;
            }
        }
        return null;
    }

    public void AtualizarFilme(int id, string titulo, int novoAno)
    {
        Filme buscarId = BuscarPorId(id);
        if (buscarId != null)
        {
            buscarId.Titulo = titulo;
            buscarId.AnoLancamento = novoAno;
        }
    }

    public void ExcluirFilme(int id)
    {
        Filme valorId = BuscarPorId(id);
        if (valorId != null)
        {
            _filmes.Remove(valorId);
        }
    }
}
