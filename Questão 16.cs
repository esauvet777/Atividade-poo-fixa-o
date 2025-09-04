Questão 16

class Usuario {
    public string Nome, Email;
    public Usuario(string nome, string email) {
        Nome = nome; Email = email;
    } 
    public void AlterarEmail(string novo) => Email = novo;
}