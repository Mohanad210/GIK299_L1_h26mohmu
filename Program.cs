namespace L1_h26mohmu_Muhanad_Mohamed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double temperature = 0;
            double vind = 0;
            double wct = 0;

            Console.WriteLine("Välkommen till Wind chill-kalkylatorn!");

            Console.WriteLine("Ange temperature i Celsius:");
            while (!double.TryParse(Console.ReadLine(), out temperature))
            {
                Console.WriteLine("Fel! Du måste skriva ett tal. Försök igen:");
            }

            Console.WriteLine("Vill du ange vinden i km/h eller m/s? (skriv 'km/h' eller 'm/s')");  
            string enhet = Console.ReadLine();                                                     

            Console.WriteLine("Ange vindhastigheten:");
            while (!double.TryParse(Console.ReadLine(), out vind))
            {
                Console.WriteLine("Fel! Du måste skriva ett tal. Försök igen:");
            }

            if (enhet == "m/s")   
            {
                vind = vind * 3.6;
            }
            
            // Räkna ut wind chill enligt formeln
            wct = 13.12 + 0.6215 * temperature - 11.37 * Math.Pow(vind, 0.16) + 0.3965 * temperature * Math.Pow(vind, 0.16);

            // Skriv ut resultatet med en decimal
            Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");
        }   
    }       
}           