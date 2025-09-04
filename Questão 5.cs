Questão 5

class Quadrado {
    public double Lado;

    public double Area() {
        return lado * Lado;
    }
}

class Program {
    static void Main() {
        Quadrado q = new Quadrado { Lado = 4 };
        Console.WriteLine($"Área: {q.Area()}"):
    }
}