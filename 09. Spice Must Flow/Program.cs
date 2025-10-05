int yield = int.Parse(Console.ReadLine());

int spicesMined = 0;
int daysMined = 0;

while (yield >= 100)
{
    spicesMined += yield;
    daysMined++;
    if (spicesMined < 26)
    {
        Console.WriteLine(daysMined);
        Console.WriteLine(spicesMined);
    
    }
    spicesMined -= 26;

    yield -= 10;

    if (yield < 100)
    {
        spicesMined -= 26;
        Console.WriteLine(daysMined);
        Console.WriteLine(spicesMined);
    
    }

}