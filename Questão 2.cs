Questão 2

class Carro {
    public string Cor = "Vermelho";
}

class Program {
    static void Main() {
        Carro c = new Carro();
        Console.Writeline($"Cor de carro: {c.cor}");
    }
}