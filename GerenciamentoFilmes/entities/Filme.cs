using System.Data.Common;

namespace Filmes.entities;

class Filme
{

    private static int _id = 1;
    public int Id { get; private set; }
    public string Titulo { get; set; }
    public int AnoLancamento { get; set; }

    public Filme()
    {
    }
    public Filme(string titulo, int anoLancamento)
    {
        Id = _id++;
        Titulo = titulo;
        AnoLancamento = anoLancamento;
    }


    public void AtribuirId(int id)
    {
        Id = id;
    }

}
