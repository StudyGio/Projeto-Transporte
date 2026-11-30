using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Frota frota = new Frota();

        // Carga inicial de 8 vans e rotas Congonhas / Guarulhos para facilitar testes
        frota.cadastrarGaragem(new Garagem("São Paulo", "Congonhas"));
        frota.cadastrarGaragem(new Garagem("Guarulhos", "Guarulhos"));

        for (int i = 1; i <= 8; i++)
        {
            frota.cadastrarVeiculo(new Veiculo(i, $"VAN-000{i}", 15));
        }

        Console.WriteLine("=== TESTE RÁPIDO INICIAL ===");
        frota.iniciarJornada();
        Console.WriteLine(frota.pesquisarGaragem("Congonhas"));
        Console.WriteLine(frota.pesquisarGaragem("Guarulhos"));

        if (frota.liberarViagem("Congonhas", "Guarulhos", out string msgTeste))
            Console.WriteLine(msgTeste);

        Console.WriteLine($"Viagens Congonhas -> Guarulhos: {frota.quantidadeViagens("Congonhas", "Guarulhos")}");
        Console.WriteLine($"Passageiros Congonhas -> Guarulhos: {frota.quantidadePassageiros("Congonhas", "Guarulhos")}");

        int opcao = -1;
        while (opcao != 0)
        {
            Console.WriteLine("\n--- FRETAMENTO AEROPORTOS ---");
            Console.WriteLine("0. Finalizar");
            Console.WriteLine("1. Cadastrar veículo");
            Console.WriteLine("2. Cadastrar garagem");
            Console.WriteLine("3. Iniciar jornada");
            Console.WriteLine("4. Encerrar jornada");
            Console.WriteLine("5. Liberar viagem (origem -> destino)");
            Console.WriteLine("6. Listar veículos em garagem");
            Console.WriteLine("7. Quantidade de viagens (origem -> destino)");
            Console.WriteLine("8. Listar viagens (origem -> destino)");
            Console.WriteLine("9. Quantidade de passageiros (origem -> destino)");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao)) continue;

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Encerrando programa...");
                    break;

                case 1:
                    Console.Write("ID do veículo: ");
                    int idV = int.Parse(Console.ReadLine());
                    Console.Write("Placa: ");
                    string placa = Console.ReadLine();
                    Console.Write("Capacidade de passageiros: ");
                    int cap = int.Parse(Console.ReadLine());
                    if (frota.cadastrarVeiculo(new Veiculo(idV, placa, cap)))
                        Console.WriteLine("Veículo cadastrado!");
                    else
                        Console.WriteLine("Não foi possível cadastrar (verifique se a jornada está encerrada e o ID é único).");
                    break;

                case 2:
                    Console.Write("Nome da garagem (ex: Viracopos): ");
                    string nomeG = Console.ReadLine();
                    Console.Write("Local/Cidade: ");
                    string localG = Console.ReadLine();
                    if (frota.cadastrarGaragem(new Garagem(localG, nomeG)))
                        Console.WriteLine("Garagem cadastrada!");
                    else
                        Console.WriteLine("Não foi possível cadastrar (verifique se a jornada está encerrada e o nome é único).");
                    break;

                case 3:
                    if (frota.iniciarJornada())
                        Console.WriteLine("Jornada iniciada! Veículos distribuídos alternadamente.");
                    else
                        Console.WriteLine("Não foi possível iniciar a jornada (verifique se já está ativa ou há garagens/veículos).");
                    break;

                case 4:
                    List<string> relatorio = frota.encerrarJornada();
                    if (relatorio.Count == 0)
                    {
                        Console.WriteLine("Nenhuma jornada ativa para encerrar.");
                    }
                    else
                    {
                        Console.WriteLine("=== RELATÓRIO DE ENCERRAMENTO ===");
                        foreach (var linha in relatorio)
                            Console.WriteLine(linha);
                        Console.WriteLine("Ocorrências de viagens limpas e jornada encerrada.");
                    }
                    break;

                case 5:
                    Console.Write("Origem: ");
                    string orig5 = Console.ReadLine();
                    Console.Write("Destino: ");
                    string dest5 = Console.ReadLine();
                    frota.liberarViagem(orig5, dest5, out string msg5);
                    Console.WriteLine(msg5);
                    break;

                case 6:
                    Console.Write("Nome da garagem: ");
                    Garagem gList = frota.pesquisarGaragem(Console.ReadLine());
                    if (gList == null)
                    {
                        Console.WriteLine("Garagem não encontrada.");
                    }
                    else
                    {
                        Console.WriteLine(gList.ToString());
                        foreach (var v in gList.PilhaVeiculos)
                            Console.WriteLine("  " + v.ToString());
                    }
                    break;

                case 7:
                    Console.Write("Origem: ");
                    string orig7 = Console.ReadLine();
                    Console.Write("Destino: ");
                    string dest7 = Console.ReadLine();
                    Console.WriteLine($"Total de viagens: {frota.quantidadeViagens(orig7, dest7)}");
                    break;

                case 8:
                    Console.Write("Origem: ");
                    string orig8 = Console.ReadLine();
                    Console.Write("Destino: ");
                    string dest8 = Console.ReadLine();
                    List<Viagem> listaV = frota.listarViagens(orig8, dest8);
                    if (listaV.Count == 0)
                        Console.WriteLine("Nenhuma viagem encontrada para esse trecho.");
                    else
                        foreach (var vg in listaV)
                            Console.WriteLine(vg.ToString());
                    break;

                case 9:
                    Console.Write("Origem: ");
                    string orig9 = Console.ReadLine();
                    Console.Write("Destino: ");
                    string dest9 = Console.ReadLine();
                    Console.WriteLine($"Total de passageiros: {frota.quantidadePassageiros(orig9, dest9)}");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }
}