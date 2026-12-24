Console.Write("Enter yearly income (JD): ");

if(!decimal.TryParse(Console.ReadLine(), out decimal income) || income < 0)
{
    Console.WriteLine("Invalid input: please enter a valid income (a number, 0 or more).");
    return;
}

decimal tax = 0;

if(income > 20000)
{
    tax += (income - 20000) * 0.20m;
    income = 20000;
}

if(income > 10000)
{
    tax += (income - 10000) * 0.10m;
    income = 10000;
}

if(income > 5000)
{
    tax += (income - 5000) * 0.05m;
}

Console.WriteLine("Total tax: " + tax + "JD");