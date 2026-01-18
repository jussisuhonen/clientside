using System.Text.RegularExpressions;

class Calculator
{
    public static double DoOperation(double num1, double num2, string op)
    {
        double result = double.NaN;

        switch (op)
        {
            case "a":
                result = num1 + num2;
                break;
            case "s":
                result = num1 - num2;
                break;
            case "m":
                result = num1 * num2;
                break;
            case "d":
                if (num2 != 0)
                {
                    result = num1 / num2;

                }

                break;
            default:
                break;


        }

        return result;

    }
}
class Program
{
    static void Main(String[] args)
    {
        bool endApp = false;
        Console.WriteLine("Jussin laskin\r");
        Console.WriteLine("-------------\n");

        while (!endApp)
        {
            string? numInput1 = "";
            string? numInput2 = "";
            double result = 0;

            Console.WriteLine("Laita numero ja paina Enter: ");
            numInput1 = Console.ReadLine();


            double cleannum1 = 0;
            while (!double.TryParse(numInput1, out cleannum1))
            {
                Console.WriteLine("Tämä ei ole kelvollinen syöte: ");
                numInput1 = Console.ReadLine();
            }

            Console.Write("Anna toinen numero: ");
            numInput2 = Console.ReadLine();
            double cleannum2 = 0;
            while (!double.TryParse(numInput2, out cleannum2))
            {
                Console.WriteLine("Tämä ei ole kelvollinen syöte: ");
                numInput2 = Console.ReadLine();
            }


            Console.WriteLine("Valitse laskutoimitus:");
            Console.WriteLine("\ta - Yhteenlasku");
            Console.WriteLine("\ts - Vähennyslasku");
            Console.WriteLine("\tm - Kertolasku");
            Console.WriteLine("\td - Jakolasku");
            Console.Write("Anna valintasi: ");

            string? op = Console.ReadLine();
            if (op == null || !Regex.IsMatch(op, "^[asmd]$"))
            {
                Console.WriteLine("Virheellinen syöte");
            }
            else
            {
                try
                {
                    result = Calculator.DoOperation(cleannum1, cleannum2, op);
                    if (double.IsNaN(result))
                    {
                        Console.WriteLine("Tämä laskutoimitus aiheuttaa virheen.\n");
                    }
                    else
                    {
                        Console.WriteLine("Tuloksesi: {0:0.##}\n", result);
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Laskutoimituksessa tapahtui virhe.\n - Lisätiedot: " + e.Message);
                }
                Console.WriteLine("------------------------\n");

                Console.Write("Paina 'n' ja Enter sulkeaksesi ohjelman, tai paina mitä tahansa muuta näppäintä ja Enter jatkaaksesi: ");
                if (Console.ReadLine() == "n") endApp = true;
                Console.WriteLine("\n");

            }
            return;
        }
    }
}




