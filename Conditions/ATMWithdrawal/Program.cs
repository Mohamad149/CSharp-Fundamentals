decimal balance = 500;
Console.Write("Enter amount to withdraw: ");

if(!decimal .TryParse(Console.ReadLine(), out decimal amount))
{
    Console.WriteLine("Failed: amount must be a number.");
}
else if(amount <= 0)
{
    Console.WriteLine("Failed: amount must be greater than 0");
}
else if(amount % 5 != 0)
{
    Console.WriteLine("Failed: amount must be a multiple of 5.");
}
else if(amount > balance)
{
    Console.WriteLine("Failed: insufficient balance. Your balance is " + balance + ".");
}
else
{
    balance -= amount;
    Console.WriteLine("Success! New balance:" + balance);
}
