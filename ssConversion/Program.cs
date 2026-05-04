namespace ssConversion;

class Program
{
    static void Main(string[] args)
    {
       // double montantFCFA;
       // double montantEURO;
       //Const taux = 655.957;

        //Console.WriteLine("inscriver le montant en fcfa");
        //montantFCFA = Convert.ToDouble(Console.ReadLine());
        //montantEURO = (montantFCFA*taux)/2;
        //Console.WriteLine("votre conversion:" + montantEURO "£");
int A;
Console.WriteLine("entrez le nombre");
A = Convert.ToInt32(Console.ReadLine());
if (A % 2 == 0) 
{
Console.WriteLine("il est pair" +A);
}
else 
{
 Console.WriteLine("il est impair " +A);
}


    }
}
