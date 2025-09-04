Questão 12

class Funcionario {
    public string Nome;
    public double Salario;

    public Funcionario(string nome, double salario) {
        Nome = nome; Salario = salario;
    }

    public void AumentarSalario(double percentual) {
        Salario += Salario * (percentual / 100);
    }
}