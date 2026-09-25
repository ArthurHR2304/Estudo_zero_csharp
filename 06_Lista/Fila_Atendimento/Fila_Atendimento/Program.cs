using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime;

namespace Fila_Atendimento
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> fila = new List<string>();
            string repita = "S";
            int opcao;

            while (true)
            {
               
                Console.WriteLine("|======================================|");
                Console.WriteLine("|=== Sistema de Fila de Atendimento ===|");
                Console.WriteLine("|======================================|");
                Console.WriteLine();
                Console.WriteLine("|======================================|");
                Console.WriteLine("|1 - Adicionar pessoa à fila           |");
                Console.WriteLine("|2 - Atender próxima pessoa            |");
                Console.WriteLine("|3 - Listar pessoas na fila            |");
                Console.WriteLine("|4 - Sair                              |");
                Console.WriteLine("|======================================|");
                Console.WriteLine();
             
                Console.Write("Opção: ");
           
                if (int.TryParse(Console.ReadLine(), out opcao))
                {

                    switch (opcao)
                    {
                        case 1:
                            do
                            {
                                Console.Clear();
                                string nomeDigitado = "";

                                while (string.IsNullOrWhiteSpace(nomeDigitado) || nomeDigitado.Trim().Length < 3)
                                {
                                    Console.Write("Digite o nome da pessoa (mínimo 3 caracteres): ");
                                    nomeDigitado = Console.ReadLine().ToUpper();

                                    if (string.IsNullOrWhiteSpace(nomeDigitado) || nomeDigitado.Trim().Length < 3)
                                    {
                                        Console.WriteLine("Nome inválido! O nome deve conter pelo menos 3 caracteres.\n");
                                    }

                                    Console.WriteLine("Paciente adicionado à fila.");
                                    Console.WriteLine();
                                }
                                
                                fila.Add(nomeDigitado);

                                repita = "";

                                while (repita != "S" && repita != "N")
                                {
                                    Console.Write("Deseja adicionar outra pessoa? (S/N): ");
                                    repita = Console.ReadLine().ToUpper();

                                    if (repita != "S" && repita != "N")
                                    {
                                        Console.WriteLine("Opção inválida! Digite apenas 'S' para Sim ou 'N' para Não.\n");
                                    }
                                }

                                Console.WriteLine();
                                Console.Clear();

                            } while (repita == "S");
                            
                            break;
                            

                        case 2:
                            Console.Clear();
                            if (fila.Count > 0)
                            {
                                string pessoaAtendida = fila[0];
                                fila.RemoveAt(0);
                                Console.WriteLine($"'{pessoaAtendida}' foi atendido(a).");

                            }
                            else
                            {
                                Console.WriteLine("Não há pessoas na fila para atender.");
                            }

                            Console.WriteLine();
                            Console.Write("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case 3:
                            Console.Clear();
                            Console.WriteLine("Pessoas na fila:");
                            if (fila.Count > 0)
                            {
                                for (int i = 0; i < fila.Count; i++)
                                {
                                    Console.WriteLine($"-{fila[i]}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Não há pessoas na fila.");
                            }

                            Console.WriteLine();
                            Console.Write("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            Console.Clear();
                            break;

                        case 4:
                            Console.WriteLine("Saindo do programa...");
                            return;
                    }
                }
                else
                {
                    Console.WriteLine("Opção inválida. Tente novamente.");
                }
            }
        }
    }
}