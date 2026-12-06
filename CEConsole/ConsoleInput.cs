namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            var input = Console.ReadLine();
            if (int.TryParse(input, out var result))
            {
                return result;
            }
            ViewUtils.PrintError("Введите корректное целое число.");
            Console.Write(prompt);
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        Console.Write(prompt);
        while (true)
        {
            var input = Console.ReadLine()?.Trim().ToLower();
            if (input == "y" || input == "yes" || input == "да" || input == "д") return true;
            if (input == "n" || input == "no" || input == "нет" || input == "н") return false;

            ViewUtils.PrintError("Пожалуйста, введите y/yes/да/д или n/no/нет/н.");
            Console.Write(prompt);
        }
    }
}