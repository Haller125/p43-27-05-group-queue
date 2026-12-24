// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        Check("DefenseOrder(1 2 3; все объяснили)", Order(L(1, 2, 3), L()), "1 2 3");
        Check("DefenseOrder(1 2 3; не объяснила 2)", Order(L(1, 2, 3), L(2)), "1 2 3 2");
        Check("DefenseOrder(5 1 8; не объяснили 8 и 5)", Order(L(5, 1, 8), L(8, 5)), "5 1 8 5 8");
        Check("DefenseOrder(4; не объяснила 4)", Order(L(4), L(4)), "4 4");
        List<int> teams = L(1, 2, 3), fail = L(2);
        AttemptQueue.DefenseOrder(teams, fail);
        Check("после DefenseOrder списки прежние", $"{string.Join(" ", teams)}; {string.Join(" ", fail)}", "1 2 3; 2");

        Check("FinishTimes(1 2 3 2; по 5 мин)", Text(FinishTable.FinishTimes(L(1, 2, 3, 2), 5)), "1: 5, 2: 20, 3: 15");
        Check("FinishTimes(6 4; по 10 мин)", Text(FinishTable.FinishTimes(L(6, 4), 10)), "4: 20, 6: 10");

        Check("LastFinish(0 2 4; по 5 мин)", WaitingTime.LastFinish(L(0, 2, 4), 5), 15);
        Check("LastFinish(0 2 20; по 5 мин)", WaitingTime.LastFinish(L(0, 2, 20), 5), 25);
        Check("LastFinish(7; по 5 мин)", WaitingTime.LastFinish(L(7), 5), 12);
        Check("LastFinish(пусто)", WaitingTime.LastFinish(L(), 5), 0);

        Check("LongestWait(0 2 4; по 5 мин)", WaitingTime.LongestWait(L(0, 2, 4), 5), 6);
        Check("LongestWait(0 2 20; по 5 мин)", WaitingTime.LongestWait(L(0, 2, 20), 5), 3);
        Check("LongestWait(0 10 20; по 5 мин)", WaitingTime.LongestWait(L(0, 10, 20), 5), 0);
    }

    static List<int> L(params int[] numbers) => new List<int>(numbers);

    static string Order(List<int> teams, List<int> fail) => string.Join(" ", AttemptQueue.DefenseOrder(teams, fail));

    // Словарь одной строкой, ключи по возрастанию.
    static string Text(Dictionary<int, int> d) => string.Join(", ", d.OrderBy(p => p.Key).Select(p => $"{p.Key}: {p.Value}"));

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, int result, int expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {result}, ожидалось {expected} - {status}");
    }
}
