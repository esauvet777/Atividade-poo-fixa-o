Questão 22

class Conta {
    private double saldo = 0;
    public void Depositor(double v) => saldo += v;
    public void Sacar(double v) {
        if (v <= saldo) saldo -= v;
        else Console.WriteLine("Saldo insuficiente!");
    }
}