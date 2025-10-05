int pokePowerN = int.Parse(Console.ReadLine());

int pokeDistanceM = int.Parse(Console.ReadLine());

int exhaustFactorY = int.Parse(Console.ReadLine());

int pokedCount = 0;

int originalValueN = pokePowerN;

while (pokePowerN >= pokeDistanceM)
{
    pokedCount++;
    pokePowerN -= pokeDistanceM;

    if (originalValueN / 2 == pokePowerN && exhaustFactorY != 0)
    {
        pokePowerN /= exhaustFactorY;

    }
    if (pokePowerN < pokeDistanceM)
    {

    
    }

}
Console.WriteLine(pokePowerN);
Console.WriteLine(pokedCount);