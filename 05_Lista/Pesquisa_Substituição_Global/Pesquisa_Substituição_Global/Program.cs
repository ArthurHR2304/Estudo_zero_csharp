List<string> palavras = new List<string>();
string continuar = "S";

// 1. CADASTRO INICIAL (roda enquanto o usuário quiser adicionar palavras)
do
{
    Console.Write("Digite uma palavra ou frase: ");
    string entrada = Console.ReadLine()?.Trim() ?? "";

    while (string.IsNullOrWhiteSpace(entrada))
    {
        Console.Write("Entrada inválida. Digite uma palavra ou frase: ");
        entrada = Console.ReadLine()?.Trim() ?? "";
    }

    palavras.Add(entrada);

    do
    {
        Console.Write("Deseja adicionar outra palavra? (S/N): ");
        continuar = Console.ReadLine()?.Trim().ToUpper() ?? "";
    } while (continuar != "S" && continuar != "N");

} while (continuar == "S");

// 2. SOLICITA A PALAVRA BUSCADA E A NOVA PALAVRA (após terminar o cadastro)
Console.Write("\nQual palavra você deseja buscar para substituir? ");
string palavraBuscada = Console.ReadLine()?.Trim() ?? "";

while (string.IsNullOrWhiteSpace(palavraBuscada))
{
    Console.Write("Digite uma palavra para buscar: ");
    palavraBuscada = Console.ReadLine()?.Trim() ?? "";
}

Console.Write("Por qual nova palavra ela deve ser substituída? ");
string novaPalavra = Console.ReadLine()?.Trim() ?? "";

while (string.IsNullOrWhiteSpace(novaPalavra))
{
    Console.Write("Digite a nova palavra: ");
    novaPalavra = Console.ReadLine()?.Trim() ?? "";
}

// 3. LISTA ANTES DA SUBSTITUIÇÃO
Console.WriteLine("\n=== Lista antes da substituição ===");
foreach (string palavra in palavras)
{
    Console.WriteLine(palavra);
}

// 4. SUBSTITUIÇÃO GLOBAL COM FOR
int substituicoes = 0;

for (int i = 0; i < palavras.Count; i++)
{
    if (palavras[i].Equals(palavraBuscada, StringComparison.OrdinalIgnoreCase))
    {
        palavras[i] = novaPalavra;
        substituicoes++;
    }
}

// 5. RESULTADO FINAL
Console.WriteLine($"\nTotal de substituições realizadas: {substituicoes}");
Console.WriteLine("=== Lista atualizada ===");
foreach (string palavra in palavras)
{
    Console.WriteLine(palavra);
}
