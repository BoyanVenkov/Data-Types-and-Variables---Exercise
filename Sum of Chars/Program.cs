int input = int.Parse(Console.ReadLine());

int sum = 0;

for (int i = 1; i <= input; i++)
{ 
    char inputChar = char.Parse(Console.ReadLine());

    sum += (int)inputChar;
}

Console.WriteLine($"The sum equals: {sum}");