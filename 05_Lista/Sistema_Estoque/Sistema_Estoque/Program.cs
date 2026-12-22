namespace Sistema_Estoque
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> produtos = new List<string>();
            List<int> quantidades = new List<int> ();
            string repete = "S";
            int opcao = 0;

            do
            {
                Console.WriteLine("|==========================|");
                Console.WriteLine("|     Escolha uma opção:   |");
                Console.WriteLine("|1 -  Cadastrar produto    |");
                Console.WriteLine("|2 -  Listar estoque       |");
                Console.WriteLine("|3 -       Sair            |");
                Console.WriteLine("|==========================|");
                Console.Write("Digite a opção desejada:");
                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida. Digite um número válido.");
                    continue;
                }
                switch (opcao)
                {
                    case 1:
                        repete = "S";
                        Console.Clear();

                        do
                        {
                            string NomeProduto = "";

                            while (string.IsNullOrWhiteSpace(NomeProduto) || NomeProduto.Length < 2)
                            {
                                Console.Write("Digite o nome do produto (mínimo 2 caracteres):");
                                NomeProduto = Console.ReadLine()?.Trim().ToUpper() ?? "";

                                if (string.IsNullOrWhiteSpace(NomeProduto) || NomeProduto.Length < 2)
                                {
                                    Console.WriteLine("Nome inválido. Digite o nome do produto (mínimo 2 caracteres):");
                                }

                            }
                            produtos.Add(NomeProduto);

                            int quantidadeProduto = 0;

                            while (quantidadeProduto <= 0)
                            {
                                Console.Write("Digite a quantidade do produto (maior que 0):");
                                if (!int.TryParse(Console.ReadLine(), out quantidadeProduto) || quantidadeProduto <= 0)
                                {
                                    Console.WriteLine("Quantidade inválida. Digite um número maior que 0.");
                                }
                            }

                            quantidades.Add(quantidadeProduto);

                            Console.WriteLine($"Produto '{NomeProduto}' com quantidade {quantidadeProduto} cadastrado com sucesso!\n");
                            Console.WriteLine();

                            repete = "";
                            while (repete != "S" && repete != "N")
                            {
                                Console.Write("Deseja cadastrar um novo produto? (S/N): ");
                                repete = Console.ReadLine()?.Trim().ToUpper();

                                if (repete != "S" && repete != "N")
                                {
                                    Console.WriteLine("Opção inválida! Digite apenas 'S' para Sim ou 'N' para Não.\n");
                                }
                            }
                            Console.Clear();

                        } while (repete == "S");
                      break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("=== ESTOQUE ATUAL ===");

                        if (produtos.Count == 0)
                        {
                            Console.WriteLine("Nenhum produto cadastrado no estoque.");
                        }
                        else
                        {
                            for (int i = 0; i < produtos.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {produtos[i]} | Quantidade: {quantidades[i]}");
                            }
                        }

                        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;


                    case 3:
                        Console.Clear();

                        repete = "N";
                        Console.WriteLine("Saindo do sistema. Obrigado e volte sempre!");
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Digite um número válido.");
                        break;
                }
            } while (opcao != 3);



        

            
        }
    }
}