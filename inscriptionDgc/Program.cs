namespace inscriptionDgc;

class Program
{
    static void Main(string[] args)
    {
        double moyenne;
         double note1;
         double note2;
        int age;
        Console.WriteLine("entrez votre premiere note");
        note1 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("entrez votre deuxieme note");
        note2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("entrez votre age");
        age = Convert.ToInt32(Console.ReadLine());
        moyenne = (note1 + note2)/2;
        if(moyenne <= 12 && age < 26 )
         {
        Console.WriteLine("admis : " + moyenne " " + age "intello");
        }
        else 
        {
            Console.WriteLine("Refuser : " + moyenne " " + age "yeza");
        }

    }
}
