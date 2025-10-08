using System;
namespace inl36
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Skriv in ditt för- och efternamn");
            string namn = Console.ReadLine();
            string space = " ";
            int spaces = namn.IndexOf(space,0);
            string förnamn = namn.Substring(0, spaces);
            string efternamn = namn.Substring(spaces + 1);
            string fb = förnamn.Substring(0,1);
            string efb = efternamn.Substring(0,1);
            Console.WriteLine(fb);
            Console.WriteLine(efb);
            char ff = fb.ToCharArray()[0];
            char ef = efb.ToCharArray()[0];
            if(ff > ef)
            {
                Console.WriteLine(efternamn + " Comes before " + förnamn);
            }
            else
            {
                Console.WriteLine(förnamn + " Comes before " + efternamn);
            }
        }
    }
}