Questão 11

class Retangulo {
    public double Largura, Altura;

    public Retangulo(double largura, double altura) {
        Largura = largura;
        Altura = altura;
    }

    public double Area() => Largura * Altura;
     
}

class Program {
    static void Main() {
        Retangulo r = new Retangulo(5, 3);
        Console.WriteLine($"Área: {r.Area()}");
    }
}
