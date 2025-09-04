Questão 38

class Transporte { pulic virtual string Mover() => "Movendo"; }
class Aviao: Transporte {
    public int Altitude;
    public override string Mover() => "Voando";
}