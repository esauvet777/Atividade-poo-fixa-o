Questão 7

class Circulo {
    public double Raio;

    public double Area() => Math.PI * Raio * Raio;
    public double Perimetro() => 2 * Math.PI * Raio;
}

class Program {
    static void Main() {
        Circulo c = new Circulo { Raio = 3};
        Console.writeLine($"Área: {c.Area()}, Perímetro: {c.Perímetro()}");
    }
}
