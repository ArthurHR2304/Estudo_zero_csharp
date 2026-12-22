using System.Globalization;

namespace Desafio_Final
{
    class Program
    {
        static void Main(string[] args)
        {

            List<string> produtoslist = new List<string>();
            List<double> precoslist = new List<double>();
            string repete = "S";
            int opcao = 0;

            do
            {
                Console.WriteLine("|==========================|");
                Console.WriteLine("|     Escolha uma opção:   |");
                Console.WriteLine("|1 -  Cadastrar produto    |");
                Console.WriteLine("|2 -  Listar maior valor   |");
                Console.WriteLine("|3 -       Sair            |");
                Console.WriteLine("|==========================|");
                Console.Write("Digite a opção desejada:");
                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida. Digite um número válido.");
                    continue;
                }
                switch(opcao)
                {
                    case 1:

                        repete = "S";
                        Console.Clear();

                        do
                        {
                            String produto = "";

                            while(String.IsNullOrWhiteSpace(produto) || produto.Length < 3)
                            {
                                Console.Write("Digite o nome do produto (mínimo 3 caracteres): ");
                                produto = Console.ReadLine()?.Trim().ToUpper() ?? "";

                                if (String.IsNullOrWhiteSpace(produto) || produto.Length < 3)
                                {
                                    Console.WriteLine("Nome inválido. Digite o nome do produto (mínimo 3 caracteres):");
                                }
                            }
                            produtoslist.Add(produto);

                            double preco = 0;
                            while (preco <= 0)
                            {
                                Console.Write("Digite o preço do produto: ");
                                string entrada = (Console.ReadLine() ?? "").Trim().Replace('.', ','); // Substitui ponto por vírgula para aceitar o formato brasileiro de números decimais

                                if (!double.TryParse(entrada, NumberStyles.Number, CultureInfo.GetCultureInfo("pt-BR"), out preco) || preco <= 0) // Verifica se a entrada é um número válido e maior que 0
                                {
                                    Console.WriteLine("Preço inválido. Digite um valor maior que 0.");
                                }
                            }

                            precoslist.Add(preco);

                            Console.Write("Deseja cadastrar outro produto? (S/N): ");
                            repete = Console.ReadLine()?.Trim().ToUpper() ?? "";
                            if(repete != "S" && repete != "N")
                            {
                                Console.WriteLine("Opção inválida. Digite 'S' para sim ou 'N' para não.");
                            }

                            Console.Clear();
                        } while (repete == "S") ;
                        break;

                    case 2:
                        Console.Clear();
                        if (produtoslist.Count == 0)
                        {
                            Console.WriteLine("Nenhum produto cadastrado.");
                        }
                        else
                        {
                            double maiorPreco = precoslist.Max();
                            int indiceMaiorPreco = precoslist.IndexOf(maiorPreco);
                            string produtoMaisCaro = produtoslist[indiceMaiorPreco];
                            Console.WriteLine($"O produto mais caro é: {produtoMaisCaro} com o preço de R${maiorPreco:F2}");
                        }

                        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
                        Console.ReadKey(true);
                        Console.Clear();
                        break;
                }


            } while (opcao != 3);
        }
    }
}