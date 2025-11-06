using System;
namespace upgift 
{
    class Program
    {
        static void Main(string[] args)
        {
        int startavgift = 300;
        int kostnadperkm = 1;
        int extrakostnad = 500;

        Console.WriteLine("hur måga dagar vill du använda:");
        int dagar = int.Parse(Console.ReadLine());
        Console.WriteLine("hur många km kommer du köra:");
        int km= int.Parse(Console.ReadLine());
        int extradagar = 0;
        if (dagar > 1)
        {
            extradagar = dagar - 1;
        }

        int totalekostnad = startavgift + (kostnadperkm * km) + (extrakostnad * extradagar);  
           Console.WriteLine("totalkostnaden blir: " + totalekostnad + " kr");  




        }
    }
}   