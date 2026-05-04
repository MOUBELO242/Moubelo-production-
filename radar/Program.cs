namespace radar;

class Program
{
    static void Main(string[] args)
    {
        double vitesseActuelle;

        Console.WriteLine("entrez la vitesse actuelle");
        vitesseActuelle = Convert.ToDouble(Console.ReadLine());
        if(vitesseActuelle > 110)
        {
            Console.WriteLine("exces de vitesse, amende de 5OOO FCFA");
        }
        else if(vitesseActuelle < 40)
        {
            Console.WriteLine("vitesse trop basse, danger");
        }
        else {
            Console.WriteLine("vitesse correct. Bonne route !!!!");
        }
    }
}
