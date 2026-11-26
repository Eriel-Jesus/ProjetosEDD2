using System;
using System.Linq;

namespace ProjetoTransporte
{
    class Program
    {
        static Transporte sistema = new Transporte();

        static void Main(string[] args)
        {
            int opcao = -1;

            while (opcao != 0)
            {
                Console.WriteLine("\n=== SISTEMA DE TRANSPORTE (FRETAMENTO) ===");
                Console.WriteLine($"Status da Jornada: {(sistema.jornadaIniciada ? "EM ANDAMENTO" : "ENCERRADA")}");
                Console.WriteLine("0. Finalizar");
                Console.WriteLine("1. Cadastrar veículo");
                Console.WriteLine("2. Cadastrar garagem");
                Console.WriteLine("3. Iniciar jornada");
                Console.WriteLine("4. Encerrar jornada");
                Console.WriteLine("5. Liberar viagem de uma determinada origem para um determinado destino");
                Console.WriteLine("6. Listar veículos em determinada garagem");
                Console.WriteLine("7. Informar quantidade de viagens efetuadas (origem -> destino)");
                Console.WriteLine("8. Listar viagens efetuadas (origem -> destino)");
                Console.WriteLine("9. Informar quantidade de passageiros transportados (origem -> destino)");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida!");
                    continue;
                }

                Console.WriteLine();

                switch (opcao)
                {
                    case 1:
                        if (sistema.jornadaIniciada)
                        {
                            Console.WriteLine("Erro: Encerre a jornada antes de cadastrar novos veículos.");
                            break;
                        }
                        Console.Write("ID do Veículo: ");
                        if (!int.TryParse(Console.ReadLine(), out int idV))
                        {
                            Console.WriteLine("Erro: ID de veículo inválido.");
                            break;
                        }
                        Console.Write("Placa: ");
                        string placa = Console.ReadLine() ?? string.Empty;
                        Console.Write("Lotação máxima: ");
                        if (!int.TryParse(Console.ReadLine(), out int lotacao))
                        {
                            Console.WriteLine("Erro: Lotação máxima inválida.");
                            break;
                        }

                        if (sistema.cadastrarVeiculo(new Veiculo(idV, placa, lotacao)))
                            Console.WriteLine("Veículo cadastrado com sucesso!");
                        else
                            Console.WriteLine("Erro: ID de veículo já existente.");
                        break;

                    case 2:
                        if (sistema.jornadaIniciada)
                        {
                            Console.WriteLine("Erro: Encerre a jornada antes de cadastrar novas garagens.");
                            break;
                        }
                        Console.Write("ID da Garagem: ");
                        if (!int.TryParse(Console.ReadLine(), out int idG))
                        {
                            Console.WriteLine("Erro: ID de garagem inválido.");
                            break;
                        }
                        Console.Write("Nome do Local/Aeroporto: ");
                        string local = Console.ReadLine() ?? string.Empty;

                        if (sistema.cadastrarGaragem(new Garagem(idG, local)))
                            Console.WriteLine("Garagem cadastrada com sucesso!");
                        else
                            Console.WriteLine("Erro: ID de garagem já existente.");
                        break;

                    case 3:
                        if (sistema.iniciarJornada())
                            Console.WriteLine("Jornada iniciada! Veículos distribuídos alternadamente nas garagens.");
                        else
                            Console.WriteLine("Erro: Não foi possível iniciar (já iniciada ou sem frota/garagens).");
                        break;

                    case 4:
                        Console.WriteLine(sistema.encerrarJornada());
                        break;

                    case 5:
                        ListarGaragensDisponiveis();
                        Console.Write("ID Garagem Origem: ");
                        if (!int.TryParse(Console.ReadLine(), out int idOrig))
                        {
                            Console.WriteLine("Erro: ID da garagem de origem inválido.");
                            break;
                        }
                        Console.Write("ID Garagem Destino: ");
                        if (!int.TryParse(Console.ReadLine(), out int idDest))
                        {
                            Console.WriteLine("Erro: ID da garagem de destino inválido.");
                            break;
                        }

                        Console.WriteLine(sistema.liberarViagem(idOrig, idDest));
                        break;

                    case 6:
                        ListarGaragensDisponiveis();
                        Console.Write("ID da Garagem: ");
                        if (!int.TryParse(Console.ReadLine(), out int idGar))
                        {
                            Console.WriteLine("Erro: ID de garagem inválido.");
                            break;
                        }
                        Garagem g = sistema.buscarGaragem(idGar);

                        if (g != null)
                        {
                            Console.WriteLine($"\n--- Garagem: {g.local} ---");
                            Console.WriteLine($"Quantidade de veículos: {g.qtdeVeiculos()}");
                            Console.WriteLine($"Potencial de transporte: {g.potencialTransporte()} passageiros");
                            Console.WriteLine("Ordem de saída (Topo -> Base da Pilha):");
                            foreach (var v in g.veiculos)
                            {
                                Console.WriteLine($"  -> {v}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Garagem não encontrada.");
                        }
                        break;

                    case 7:
                        ListarGaragensDisponiveis();
                        Console.Write("ID Garagem Origem: ");
                        if (!int.TryParse(Console.ReadLine(), out int o7))
                        {
                            Console.WriteLine("Erro: ID da garagem de origem inválido.");
                            break;
                        }
                        Console.Write("ID Garagem Destino: ");
                        if (!int.TryParse(Console.ReadLine(), out int d7))
                        {
                            Console.WriteLine("Erro: ID da garagem de destino inválido.");
                            break;
                        }

                        var viagens7 = sistema.filtrarViagens(o7, d7);
                        Console.WriteLine($"Quantidade de viagens efetuadas no trecho: {viagens7.Count}");
                        break;

                    case 8:
                        ListarGaragensDisponiveis();
                        Console.Write("ID Garagem Origem: ");
                        if (!int.TryParse(Console.ReadLine(), out int o8))
                        {
                            Console.WriteLine("Erro: ID da garagem de origem inválido.");
                            break;
                        }
                        Console.Write("ID Garagem Destino: ");
                        if (!int.TryParse(Console.ReadLine(), out int d8))
                        {
                            Console.WriteLine("Erro: ID da garagem de destino inválido.");
                            break;
                        }

                        var viagens8 = sistema.filtrarViagens(o8, d8);
                        if (viagens8.Count == 0)
                        {
                            Console.WriteLine("Nenhuma viagem registrada neste trecho.");
                        }
                        else
                        {
                            foreach (var v in viagens8) Console.WriteLine(v);
                        }
                        break;

                    case 9:
                        ListarGaragensDisponiveis();
                        Console.Write("ID Garagem Origem: ");
                        if (!int.TryParse(Console.ReadLine(), out int o9))
                        {
                            Console.WriteLine("Erro: ID da garagem de origem inválido.");
                            break;
                        }
                        Console.Write("ID Garagem Destino: ");
                        if (!int.TryParse(Console.ReadLine(), out int d9))
                        {
                            Console.WriteLine("Erro: ID da garagem de destino inválido.");
                            break;
                        }

                        var viagens9 = sistema.filtrarViagens(o9, d9);
                        int totalPass = viagens9.Sum(v => v.passageiros);
                        Console.WriteLine($"Total de passageiros transportados no trecho: {totalPass}");
                        break;

                    case 0:
                        Console.WriteLine("Finalizando sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
                Console.ReadKey();
                Console.Clear();    
            }
        }

        static void ListarGaragensDisponiveis()
        {
            Console.Write("Garagens: ");
            foreach (var g in sistema.garagens)
            {
                Console.Write($"[{g.id} - {g.local}] ");
            }
            Console.WriteLine();
        }
    }
}