Questão 35

class Conta { public double Saldo; }
class ContaPoupança : Conta {
    public void RenderJuros() => Saldo += Saldo* 0.01;
}