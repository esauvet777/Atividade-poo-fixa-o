Questão 24

class Produto {
    private double preco;
    private void AplicardDesconto(double perc) {
        double novo = preco - (preco * perc / 100);
        if (novo >= 0) preco = novo;
    }
} 