Console.Write("Enter a sentence: ");
string sentence = Console.ReadLine() ?? "";

string[] words = sentence.ToLower().Split(' ' , StringSplitOptions.RemoveEmptyEntries);

string mostFrequent = "";
int maxCount = 0;

for(int i = 0; i < words.Length; i++)
{
    int count = 0;

    for(int j = 0; j < words.Length; j++)
    {
        if(words[j] == words[i])
        {
            count++;
        }
    }

    if(count > maxCount)
    {
        maxCount = count;
        mostFrequent = words[i];
    }
}

if(words.Length == 0)
{
    Console.WriteLine("No words entered.");
}
else
{
    Console.WriteLine($"{mostFrequent} ({maxCount})");
}