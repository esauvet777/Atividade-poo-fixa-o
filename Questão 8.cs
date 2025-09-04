Questão 8 

class ContaBancaria {
    public double Saldo = 0;

    public void depositar(double valor) {
        Saldo += valor;
    }
}

class Program {
    static void Main() {
        ContaBancaria conta = new ContaBancaria();
        Console.WriteLine($"saldo: {conta.Saldo}"); 
    }
}