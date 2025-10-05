int input = int.Parse(Console.ReadLine());

int sumNum = 0;
while (input != 0)
{
    sumNum += input % 10;
    input /= 10;
}
Console.WriteLine(sumNum);