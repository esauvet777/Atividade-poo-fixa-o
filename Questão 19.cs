Questão 19

class Agenda {
    list<string> contatos;
    public Agenda(List<string> c) { contatos = c; }
    public string BuscarContato(string nome) => contatos.Find(c => c == nome);
}