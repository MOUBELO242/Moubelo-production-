namespace partageOrange;

class Program
{
    static void Main(string[] args)
    {
        int nbreOranges;
        int nbreEleves;
        int orangesRecues;
        int orangesRestantes;

          Console.WriteLine("nbre d'oranges totale");
          nbreOranges= Convert.ToInt32(Console.ReadLine());
          Console.WriteLine("nbre total des eleves");
          nbreEleves= Convert.ToInt32(Console.ReadLine());
          orangesRecues=(nbreOranges/nbreEleves);
          Console.WriteLine("chaque eleve recevera:"+ orangesRecues);

          orangesRestantes=nbreOranges%nbreEleves;
          Console.WriteLine("le sage recevera:" + orangesRestantes);
    }
}
