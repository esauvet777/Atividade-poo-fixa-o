Questão 4

class Livro {
    public string Título;
    public string Autor;

    public void ExibirInfo() {
        Console.WriteLine($"{Título}, de {Autor}");
    }
}

class Program {
    static void Main() {
        livro 1 = new Livro { Titulo = "1984", Autor = 'George Orwell'};
        1.ExibirInfo();
    }
}