namespace multiplication;

class Program
{
    static void Main(string[] args)
    {
        int n , multiplication;
    
        Console.WriteLine("entrez votre nombre ");
        n = Convert .ToInt32(Console.ReadLine());
        for(int i=1; i<=10; i++ ) {
           multiplication = n*i; 
           Console.WriteLine(n + " X " + i + " = " + multiplication);
        }
        
    }
}
