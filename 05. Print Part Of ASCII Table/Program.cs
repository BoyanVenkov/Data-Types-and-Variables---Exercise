int first = int.Parse(Console.ReadLine());
int second = int.Parse(Console.ReadLine());

for (int i  = first; i <= second; i++)
{
    char index = (char)i;
    Console.Write($"{index} ");
}

