int inputLines = int.Parse(Console.ReadLine());



int totalLitres = 0;

for(int i = 1; i <= inputLines; i++)
{
    int litresIn = int.Parse(Console.ReadLine());
    totalLitres += litresIn;
    if (totalLitres > 255)
    {
        Console.WriteLine("Insufficient capacity!");
        totalLitres -= litresIn;
    }
}
Console.WriteLine(totalLitres);