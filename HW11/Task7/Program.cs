class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        List<int> even = Filter(numbers, number => number % 2 == 0);
        List<int> greaterThanFive = Filter(numbers, number => number > 5);
        Console.WriteLine(string.Join(", ", even));
        Console.WriteLine(string.Join(", ", greaterThanFive));
    }

    static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }
}
