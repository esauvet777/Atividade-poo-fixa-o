Questão 13

class Data {
    int Dia, Mes, Ano;

    public Data(int d, int m, inta a) {
        Dia = d; Mes = m; Ano = a;
    }

    public string Formatar() => $"{Dia:D2}/{Mes:D2}/{Ano}";
}