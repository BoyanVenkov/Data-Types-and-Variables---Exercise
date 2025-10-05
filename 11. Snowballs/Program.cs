int count = int.Parse(Console.ReadLine());

double bestValue = double.MinValue;
int bestSnow = 0;
int bestTime = 0;
int bestQuality = 0;

for (int i = 0; i < count; i++)
{
    int snow = int.Parse(Console.ReadLine());
    int time = int.Parse(Console.ReadLine());
    int quality = int.Parse(Console.ReadLine());

    double value = Math.Pow(snow / (double)time, quality);

    if (value > bestValue)
    {
        bestValue = value;
        bestSnow = snow;
        bestTime = time;
        bestQuality = quality;
    }
}

// Най-често се иска закръгляне надолу (Math.Floor), но ако се иска класическо закръгляне, махни Math.Floor
Console.WriteLine($"{bestSnow} : {bestTime} = {Math.Floor(bestValue)} ({bestQuality})");