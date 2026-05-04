namespace factorielle;
 
class Program
{
    static void Main(string[] args)
    {
        
        int nombre = 5;
        long factorielle = 1;

        for (int i = 1; i <= nombre; i++)
        {
            factorielle *= i;
        }

        Console.WriteLine($"La factorielle de {nombre} est : {factorielle}");
    }
}
