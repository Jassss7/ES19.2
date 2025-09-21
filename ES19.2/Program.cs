// See https://aka.ms/new-console-template for more information
using System.Collections;

ArrayList nomi = new ArrayList();
string nuovoNome = "q";
while (nuovoNome != "")
{
    nuovoNome = Console.ReadLine();
    if (nuovoNome != "")
    {
        nomi.Add(nuovoNome);
    }
}
Console.WriteLine($"{nomi.Count}");
string iniziale = Console.ReadLine();
foreach (string nome in nomi)
{
    if (nome.Substring(0, 1).ToLower() == iniziale)
        Console.WriteLine($"{nome} ");
}
