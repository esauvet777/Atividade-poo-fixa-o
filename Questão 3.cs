Questão 3

class Animal {
    public string Nome;
    public int Idade;
}

class Program {
    static void Main() {
        Animal a = new Animal { Nome = "Leão", Idade = 5};
        Console.Writeline($"Animal: {a.Nome}, idade: {a.Idade}");
    }
}