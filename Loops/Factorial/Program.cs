Console.Write("Enter n : ");

if(!int .TryParse(Console.ReadLine() ,out int n) || n < 0)
{
    Console.WriteLine("Invalid input: please enter a whole number, 0 or more.");
    return;
}

long factorial = 1;
for(int i =2; i <= n; i++)
{
    factorial += i;
}

Console.WriteLine(n + "!= " +  factorial);