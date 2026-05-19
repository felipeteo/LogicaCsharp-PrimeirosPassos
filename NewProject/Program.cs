Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine();

Console.WriteLine("Em qual ano você nasceu?");
int anoNascimento = int.Parse(Console.ReadLine());
int idade = DateTime.Now.Year - anoNascimento;

Console.WriteLine($"Olá, {nome}! Você tem {idade} anos e já comecou sua jornada no Backend");

if (idade >= 18)
{
    Console.WriteLine("Status: Você é maior de idade.");
}
else
{
    Console.WriteLine("Status: Você é menor de idade.");
}
