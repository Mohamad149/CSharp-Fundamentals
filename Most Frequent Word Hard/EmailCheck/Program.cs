
Console.Write("Enter an email: ");
string email = Console.ReadLine() ?? "";

int atIndex = email.IndexOf('@');

bool hasOneAt = atIndex != -1 && atIndex == email.LastIndexOf('@');
bool hasDotAfterAt = hasOneAt && email.IndexOf('.', atIndex) != -1;
bool hasNoSpaces = !email.Contains(' ');

if (hasOneAt && hasDotAfterAt && hasNoSpaces)
{
    string username = email.Substring(0, atIndex);
    string domain = email.Substring(atIndex + 1);

    Console.WriteLine("Valid email");
    Console.WriteLine($"Username: {username}");
    Console.WriteLine($"Domain: {domain}");
}
else
{
    Console.WriteLine("Invalid email");
}

