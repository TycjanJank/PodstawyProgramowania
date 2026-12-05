Console.Write("Podaj liczbę: ");
int liczba = int.Parse(Console.ReadLine());

int odwrocona = 0;

while (liczba > 0)
{
    int cyfra = liczba % 10;

    odwrocona = odwrocona * 10 + cyfra;

    liczba /= 10;
}

Console.WriteLine($"Liczba odwrotna: {odwrocona}");
