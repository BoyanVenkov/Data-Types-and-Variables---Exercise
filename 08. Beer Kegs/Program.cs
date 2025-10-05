//π * r^2 * h. 

int kegInput = int.Parse(Console.ReadLine());

string biggestKeg = "";
double kegSize = 0;
double currentKeg = 0;

for (int i = kegInput; i > 0; i--)
{
    string model = Console.ReadLine();

    double radius = double.Parse(Console.ReadLine());

    double height = double.Parse(Console.ReadLine());

    currentKeg = Math.PI * Math.Pow(radius, 2) * height;

    if (currentKeg > kegSize)
    {
        kegSize = currentKeg;
        biggestKeg = model;
    }
}
Console.WriteLine(biggestKeg);
