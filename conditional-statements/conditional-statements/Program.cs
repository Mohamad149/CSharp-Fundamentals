//project -1 : Income Tax

Console.Write("Enter your income: ");
double income = Convert.ToDouble(Console.ReadLine());

double tax = 0;

if (income <= 5000)
{
    tax = 0;
}
else if (income <= 10000)
{
    tax = (income - 5000) * 0.05;
}
else if (income <= 20000)
{
    tax = 250 + (income - 10000) * 0.10;
}
else
{
    tax = 1250 + (income - 20000) * 0.20;
}

Console.WriteLine("Total tax: " + tax);

