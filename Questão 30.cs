Questão 30

class Configuração {
    private Dictionary<string, string> config = new();
    public void set(string chave, string valor) => config[chave] = valor;
    public string Get(string chave) => config.ContainsKey(chave) ? config[chave] : null;
}