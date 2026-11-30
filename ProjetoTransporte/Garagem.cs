using System;
using System.Collections.Generic;

public class Garagem
{
    public string Local { get; set; }
    public string Nome { get; set; }
    public Stack<Veiculo> PilhaVeiculos { get; set; }

    public Garagem()
    {
        Local = "";
        Nome = "";
        PilhaVeiculos = new Stack<Veiculo>();
    }

    public Garagem(string local, string nome)
    {
        Local = local;
        Nome = nome;
        PilhaVeiculos = new Stack<Veiculo>();
    }

    public void estacionar(Veiculo v)
    {
        PilhaVeiculos.Push(v);
    }

    public Veiculo sairParaViagem()
    {
        if (PilhaVeiculos.Count == 0)
            return null;
        return PilhaVeiculos.Pop();
    }

    public int potencialTransporte()
    {
        int total = 0;
        foreach (var v in PilhaVeiculos)
        {
            total += v.Capacidade;
        }
        return total;
    }

    public override string ToString()
    {
        return $"{Nome} ({Local}) - Veículos na pilha: {PilhaVeiculos.Count} | Potencial: {potencialTransporte()} pax";
    }

    public override bool Equals(object obj)
    {
        if (obj is Garagem outra)
            return string.Equals(Nome, outra.Nome, StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public override int GetHashCode()
    {
        return (Nome ?? "").ToLower().GetHashCode();
    }
}