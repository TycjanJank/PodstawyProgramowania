Console.Write("Podaj liczbę: ");
int liczba = int.Parse(Console.ReadLine());

int temp = liczba;
int liczbaCyfr = 0;
int sumaCyfr = 0;

while (temp > 0)
{
    int cyfra = temp % 10;

    sumaCyfr += cyfra;
    liczbaCyfr++;

    temp /= 10;
}

Console.WriteLine($"Liczba cyfr: {liczbaCyfr}");
Console.WriteLine($"Suma cyfr: {sumaCyfr}");
