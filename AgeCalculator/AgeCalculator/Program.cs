Console.Write("Enter your age: ");
int age = int.Parse(Console.ReadLine());

int months = age * 12;
int days = age * 365;
long seconds = age * 365L * 24 * 60 * 60;

Console.WriteLine("Months: " + months);
Console.WriteLine("Days: " + days);
Console.WriteLine("Seconds: " + seconds);