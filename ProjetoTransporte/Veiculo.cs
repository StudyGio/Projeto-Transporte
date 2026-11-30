using System;

public class Veiculo
{
    public int Id { get; set; }
    public string Placa { get; set; }
    public int Capacidade { get; set; }
    public int PassageirosTransportadosJornada { get; set; }

    public Veiculo()
    {
        Placa = "";
        Capacidade = 15;
        PassageirosTransportadosJornada = 0;
    }

    public Veiculo(int id, string placa, int capacidade)
    {
        Id = id;
        Placa = placa;
        Capacidade = capacidade;
        PassageirosTransportadosJornada = 0;
    }

    public override string ToString()
    {
        return $"Van #{Id} [{Placa}] - Cap: {Capacidade} | Transportados na jornada: {PassageirosTransportadosJornada}";
    }

    public override bool Equals(object obj)
    {
        if (obj is Veiculo outro)
            return Id == outro.Id;
        return false;
    }

    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}