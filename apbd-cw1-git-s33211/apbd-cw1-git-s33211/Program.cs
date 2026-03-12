
using apbd_cw1_git_s33211;

class Program
{
    static void Main(String [] args)
    {
        List<Double> numbers = new List<Double>();
        Console.WriteLine("Podaj liczby oddzielone spacją:");
        string input = Console.ReadLine();
        string[] parts = input.Split(' ');

        foreach (string part in parts)
        {
            numbers.Add(Double.Parse(part));
        }

        double min = StatisticsHelper.Min(numbers);
        double max = StatisticsHelper.Max(numbers);
        
        Console.WriteLine("Minimalna i maksymalna wartosc z listy: " + min + ", " + max);
    }
}




