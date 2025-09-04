Questão 20

class Jogo {
    string Nome, Plataforma;
    public Jogo(string nome, string plataforma) {
        Nome = nome; Plataforma = plataforma;
    }
    public void Jogar() => Console.WriteLine($"{Nome} rodando no {Plataforma}");
}