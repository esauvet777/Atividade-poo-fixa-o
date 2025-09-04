Questão 39

class Jogo { public string Nome; }
class JogoOnline : Jogo {
    public string Servidor;
    public void Conectar() => Console.WriteLine($"Conectando ao {Servidor}"); 
}