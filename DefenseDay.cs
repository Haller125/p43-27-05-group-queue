// Вымышленный день защиты.
// Этот файл НЕ МЕНЯТЬ.

static class DefenseDay
{
    public const int Length = 5;                                                       // минут на одну попытку

    public static List<int> Teams() => new List<int> { 4, 1, 7, 2, 9, 3 };             // порядок в очереди
    public static List<int> FailFirst() => new List<int> { 7, 3 };                     // не объяснили код с первого раза
    public static List<int> Arrivals() => new List<int> { 0, 3, 4, 22, 23, 40 };       // минуты, когда подходили команды
}
