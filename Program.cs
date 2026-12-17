using System.Collections.Generic;
using System.IO;
using System.Text;

Directory.CreateDirectory("data");

string[] testLines = { "80", "abc", "101", "90", "", "70", "2147483648" };
List<int> parsedScores = ParseScores(testLines);

Console.WriteLine($"Принято: {parsedScores.Count}");
Console.WriteLine($"Пропущено: {testLines.Length - parsedScores.Count}");

string missingPath = Path.Combine("data", "missing-example.txt");

try
{
    string missingText = File.ReadAllText(missingPath, Encoding.UTF8);
    Console.WriteLine(missingText);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл не найден");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

List<int> ParseScores(string[] lines)
{
    List<int> scores = new List<int>();

    foreach (string line in lines)
    {
        if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
        {
            scores.Add(score);
        }
    }

    return scores;
}
