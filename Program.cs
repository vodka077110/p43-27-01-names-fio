class Program
{
    // Буквы русского и казахского алфавита (строчные). Других букв в ФИО быть не может.
    const string Letters = "аәбвгғдеёжзийкқлмнңоөпрстуұүфхһцчшщъыіьэюя";

    // 1) Приведите ФИО к виду «Фамилия Имя Отчество»:
    //    - пробелы в начале и в конце убрать, между словами оставить ровно один пробел;
    //    - в каждом слове первая буква заглавная, остальные строчные;
    //    - в двойной фамилии после дефиса тоже заглавная: "петрова-сидорова" → "Петрова-Сидорова".
    // Пример: "  ким   АННА сергеевна " → "Ким Анна Сергеевна"
    static string Normalize(string raw)
    {
        // Делим по пробелам, пустые куски (лишние пробелы) выбрасываем
        string[] words = raw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < words.Length; i++)
        {
            // Двойная фамилия: каждую часть между дефисами делаем с заглавной
            string[] parts = words[i].Split('-');
            for (int j = 0; j < parts.Length; j++)
                parts[j] = Capitalize(parts[j]);
            words[i] = string.Join("-", parts);
        }
        return string.Join(" ", words);
    }

    // Первая буква заглавная, остальные строчные
    static string Capitalize(string word)
    {
        if (word.Length == 0)
            return word;
        return word.Substring(0, 1).ToUpper() + word.Substring(1).ToLower();
    }

    // 2) Фамилия и инициалы: "Ахметова Айгерим Болатқызы" → "Ахметова А. Б."
    //    Без отчества: "Жұмабекова Әсел" → "Жұмабекова Ә."
    //    ФИО приходит уже в правильном виде (после Normalize).
    static string ShortName(string fullName)
    {
        string[] words = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string result = words[0]; // фамилия целиком
        for (int i = 1; i < words.Length; i++)
            result += " " + words[i][0] + "."; // от имени и отчества — первая буква и точка
        return result;
    }

    // 3) Можно ли принять ФИО из анкеты? Сначала приведите строку через Normalize, затем проверьте:
    //    - слов 2 или 3;
    //    - в каждом слове не меньше 2 символов;
    //    - каждый символ слова — буква из Letters (в любом регистре) или дефис;
    //    - дефис не стоит первым или последним символом слова.
    // Пример: " ким   анна " → true, "Ким А." → false (точка), "Kim Anna" → false (латиница)
    static bool IsValid(string raw)
    {
        string fio = Normalize(raw);
        if (fio == "")
            return false;

        string[] words = fio.Split(' ');
        if (words.Length < 2 || words.Length > 3)
            return false;

        foreach (string word in words)
        {
            if (word.Length < 2)
                return false;
            if (word[0] == '-' || word[word.Length - 1] == '-')
                return false;
            foreach (char c in word.ToLower())
            {
                if (c != '-' && !Letters.Contains(c))
                    return false;
            }
        }
        return true;
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Запуск со своим ФИО: dotnet run -- "Фамилия Имя Отчество"
        if (args.Length > 0)
        {
            string mine = string.Join(" ", args);
            Console.WriteLine($"Normalize: \"{Normalize(mine)}\"");
            if (IsValid(mine))
                Console.WriteLine($"ShortName: \"{ShortName(Normalize(mine))}\"");
            else
                Console.WriteLine("IsValid: false, такое ФИО анкета не примет");
            return;
        }

        Check("Normalize(\"  ким   АННА сергеевна \")", Normalize("  ким   АННА сергеевна "), "Ким Анна Сергеевна");
        Check("Normalize(\"ахметова айгерим болатқызы\")", Normalize("ахметова айгерим болатқызы"), "Ахметова Айгерим Болатқызы");
        Check("Normalize(\"ЩЕРБАКОВ фёдор\")", Normalize("ЩЕРБАКОВ фёдор"), "Щербаков Фёдор");
        Check("Normalize(\"петрова-сидорова мария\")", Normalize("петрова-сидорова мария"), "Петрова-Сидорова Мария");
        Check("Normalize(\"   \")", Normalize("   "), "");

        Check("ShortName(\"Ахметова Айгерим Болатқызы\")", ShortName("Ахметова Айгерим Болатқызы"), "Ахметова А. Б.");
        Check("ShortName(\"Жұмабекова Әсел\")", ShortName("Жұмабекова Әсел"), "Жұмабекова Ә.");
        Check("ShortName(\"Петрова-Сидорова Мария Ивановна\")", ShortName("Петрова-Сидорова Мария Ивановна"), "Петрова-Сидорова М. И.");

        Check("IsValid(\" ким   анна \")", IsValid(" ким   анна "), true);
        Check("IsValid(\"Петрова-Сидорова Мария Ивановна\")", IsValid("Петрова-Сидорова Мария Ивановна"), true);
        Check("IsValid(\"Ли Ян\")", IsValid("Ли Ян"), true);
        Check("IsValid(\"Ким\")", IsValid("Ким"), false);
        Check("IsValid(\"Ким Анна Сергеевна Ли\")", IsValid("Ким Анна Сергеевна Ли"), false);
        Check("IsValid(\"Ким Я\")", IsValid("Ким Я"), false);
        Check("IsValid(\"Ким А.\")", IsValid("Ким А."), false);
        Check("IsValid(\"Ким Анна2\")", IsValid("Ким Анна2"), false);
        Check("IsValid(\"Kim Anna\")", IsValid("Kim Anna"), false);
        Check("IsValid(\"Петрова- Мария\")", IsValid("Петрова- Мария"), false);
        Check("IsValid(\"\")", IsValid(""), false);

        Console.WriteLine();
        Console.WriteLine($"Группа {OurGroup.Name}, ФИО из анкеты:");
        int accepted = 0;
        for (int i = 0; i < OurGroup.FromForm.Length; i++)
        {
            string raw = OurGroup.FromForm[i];
            if (IsValid(raw))
            {
                accepted++;
                Console.WriteLine($"{i + 1}. {ShortName(Normalize(raw))}");
            }
            else
            {
                Console.WriteLine($"{i + 1}. не принято: \"{raw}\"");
            }
        }
        Console.WriteLine($"Принято {accepted} из {OurGroup.FromForm.Length}");
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, bool result, bool expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {(result ? "true" : "false")}, ожидалось {(expected ? "true" : "false")} - {status}");
    }
}
