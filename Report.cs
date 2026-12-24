// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        List<int> attempts = AttemptQueue.DefenseOrder(DefenseDay.Teams(), DefenseDay.FailFirst());
        Console.WriteLine($"Порядок защиты: {string.Join(", ", attempts)}");
        foreach (var finish in FinishTable.FinishTimes(attempts, DefenseDay.Length).OrderBy(f => f.Value))
            Console.WriteLine($"Команда {finish.Key} освободилась на {finish.Value}-й минуте");

        Console.WriteLine();
        Console.WriteLine($"Команды подходили на минутах: {string.Join(", ", DefenseDay.Arrivals())}");
        Console.WriteLine($"Последняя команда закончила на {WaitingTime.LastFinish(DefenseDay.Arrivals(), DefenseDay.Length)}-й минуте");
        Console.WriteLine($"Самое долгое ожидание: {WaitingTime.LongestWait(DefenseDay.Arrivals(), DefenseDay.Length)} мин");
    }
}
