Questão 9 

class Produto {
    public string Nome;
    public double Preco;

    public void AplicarDesconto() {
        Preco *= 0.9;
    }
}

class Program {
    static void Main() {
        Produto p = new Produto { Nome = "Camisa", Preco = 50 };
        p.AplicarDesconto();
        Console.WriteLine($"Preço com desconto: {p.Preço}");
    }
}