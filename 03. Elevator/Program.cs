int people = int.Parse(Console.ReadLine());
int capacity = int.Parse(Console.ReadLine());

double courses = 0;
if (people == 0)
{
    Console.WriteLine(0);
}

if (people / (double)capacity != 0)
{
    courses = people / (double)capacity;
}
else
{
    courses = people / capacity;
}
    Console.WriteLine(Math.Ceiling(courses));