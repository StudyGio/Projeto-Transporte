using System;
using System.Collections.Generic;

public class Frota
{
    public List<Veiculo> Veiculos { get; set; }
    public List<Garagem> Garagens { get; set; }
    public List<Viagem> Viagens { get; set; }
    public bool JornadaAtiva { get; set; }
    private int proximoIdViagem;

    public Frota()
    {
        Veiculos = new List<Veiculo>();
        Garagens = new List<Garagem>();
        Viagens = new List<Viagem>();
        JornadaAtiva = false;
        proximoIdViagem = 1;
    }

    public bool cadastrarVeiculo(Veiculo v)
    {
        if (JornadaAtiva) return false;
        if (pesquisarVeiculo(v.Id) != null) return false;
        Veiculos.Add(v);
        return true;
    }

    public bool cadastrarGaragem(Garagem g)
    {
        if (JornadaAtiva) return false;
        if (pesquisarGaragem(g.Nome) != null) return false;
        Garagens.Add(g);
        return true;
    }

    public Veiculo pesquisarVeiculo(int id)
    {
        foreach (var v in Veiculos)
        {
            if (v.Id == id) return v;
        }
        return null;
    }

    public Garagem pesquisarGaragem(string nome)
    {
        foreach (var g in Garagens)
        {
            if (string.Equals(g.Nome, nome, StringComparison.OrdinalIgnoreCase))
                return g;
        }
        return null;
    }

    public bool iniciarJornada()
    {
        if (JornadaAtiva || Garagens.Count == 0 || Veiculos.Count == 0)
            return false;

        foreach (var g in Garagens)
        {
            g.PilhaVeiculos.Clear();
        }

        foreach (var v in Veiculos)
        {
            v.PassageirosTransportadosJornada = 0;
        }

        for (int i = 0; i < Veiculos.Count; i++)
        {
            int indiceGaragem = i % Garagens.Count;
            Garagens[indiceGaragem].estacionar(Veiculos[i]);
        }

        JornadaAtiva = true;
        return true;
    }

    public List<string> encerrarJornada()
    {
        List<string> relatorio = new List<string>();
        if (!JornadaAtiva) return relatorio;

        foreach (var v in Veiculos)
        {
            relatorio.Add($"Van #{v.Id} ({v.Placa}): {v.PassageirosTransportadosJornada} passageiros transportados");
            v.PassageirosTransportadosJornada = 0;
        }

        Viagens.Clear();
        proximoIdViagem = 1;
        JornadaAtiva = false;
        return relatorio;
    }

    public bool liberarViagem(string nomeOrigem, string nomeDestino, out string mensagem)
    {
        mensagem = "";
        if (!JornadaAtiva)
        {
            mensagem = "A jornada diária não foi iniciada.";
            return false;
        }

        if (string.Equals(nomeOrigem, nomeDestino, StringComparison.OrdinalIgnoreCase))
        {
            mensagem = "Origem e destino não podem ser iguais.";
            return false;
        }

        Garagem origem = pesquisarGaragem(nomeOrigem);
        Garagem destino = pesquisarGaragem(nomeDestino);

        if (origem == null || destino == null)
        {
            mensagem = "Garagem de origem ou destino não encontrada.";
            return false;
        }

        if (origem.PilhaVeiculos.Count == 0)
        {
            mensagem = $"Garagem {origem.Nome} está vazia. Aguarde um veículo retornar.";
            return false;
        }

        Veiculo van = origem.sairParaViagem();
        int passageiros = van.Capacidade;
        van.PassageirosTransportadosJornada += passageiros;

        destino.estacionar(van);

        Viagem novaViagem = new Viagem(proximoIdViagem++, origem, destino, van, passageiros);
        Viagens.Add(novaViagem);

        mensagem = $"Viagem liberada: {novaViagem}";
        return true;
    }

    public int quantidadeViagens(string nomeOrigem, string nomeDestino)
    {
        int count = 0;
        foreach (var vg in Viagens)
        {
            if (string.Equals(vg.Origem.Nome, nomeOrigem, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(vg.Destino.Nome, nomeDestino, StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        return count;
    }

    public List<Viagem> listarViagens(string nomeOrigem, string nomeDestino)
    {
        List<Viagem> resultado = new List<Viagem>();
        foreach (var vg in Viagens)
        {
            if (string.Equals(vg.Origem.Nome, nomeOrigem, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(vg.Destino.Nome, nomeDestino, StringComparison.OrdinalIgnoreCase))
            {
                resultado.Add(vg);
            }
        }
        return resultado;
    }

    public int quantidadePassageiros(string nomeOrigem, string nomeDestino)
    {
        int total = 0;
        foreach (var vg in Viagens)
        {
            if (string.Equals(vg.Origem.Nome, nomeOrigem, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(vg.Destino.Nome, nomeDestino, StringComparison.OrdinalIgnoreCase))
            {
                total += vg.Passageiros;
            }
        }
        return total;
    }
}