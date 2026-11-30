using System;

public class Viagem
{
    public int Id { get; set; }
    public Garagem Origem { get; set; }
    public Garagem Destino { get; set; }
    public Veiculo Veiculo { get; set; }
    public int Passageiros { get; set; }
    public DateTime DataHora { get; set; }

    public Viagem(int id, Garagem origem, Garagem destino, Veiculo veiculo, int passageiros)
    {
        Id = id;
        Origem = origem;
        Destino = destino;
        Veiculo = veiculo;
        Passageiros = passageiros;
        DataHora = DateTime.Now;
    }

    public override string ToString()
    {
        return $"Viagem #{Id} | {Origem.Nome} -> {Destino.Nome} | {Veiculo.Placa} | Pax: {Passageiros} | {DataHora:dd/MM HH:mm}";
    }
}