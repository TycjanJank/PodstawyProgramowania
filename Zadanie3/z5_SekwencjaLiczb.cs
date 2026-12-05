Console.Write("Podaj N: ");
int n = int.Parse(Console.ReadLine());

for (int i = 1; i <= n; i++)
{
    long kwadrat = (long)i * i;

    Console.WriteLine($"{i} - kwadrat: {kwadrat}");
}
