Questão 6

class Aluno {
    public string Nome;
    public double Nota;
}

class Program {
    static void Main() {
        Aluno a1 = new Aluno { Nome = "João", Nota = 8 };
        Aluno a2 = new Aluno { Nome = "Maria", Nota = 9};

        Console.WriteLine(a1.Nota > a2.Nota ? $"{a1.Nome} tem a maior nota.": $"{a2.Nome} tem a maior nota.");
    }
}
