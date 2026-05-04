namespace menu;

class Program
{
    static void Main(string[] args)
    {
    int menu;

        Console.WriteLine("faites votre choix");
        menu = Convert.ToInt32(Console.ReadLine());
        switch(menu)
        {
            case 1:
            Console.WriteLine("eau minerale, de prix : 500 FCFA");
            break;
            case 2:
            Console.WriteLine("Jus orange, de prix : 700 FCFA");
            break;
            case 3:
            Console.WriteLine("cafe, : 700FCFA");
            break;
            default:
            Console.WriteLine("choix invalide");
            break;


        }
    }
}
