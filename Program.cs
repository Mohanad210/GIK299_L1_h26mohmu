namespace L1_h26mohmu_Muhanad_Mohamed
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Variabler för temperatur, vindhastighet och wind chill-faktor
            double temperature = 0;
            double vind = 0;
            double wct = 0;
            bool programmetKors = true;


            Console.WriteLine("Välkommen till Wind chill-kalkylatorn!");
            // Loopen körs så långe programmetKors är true.
            while (programmetKors)
            {
                // Visa Meny
                Console.WriteLine();
                Console.WriteLine("1 Beräkna wind chill");
                Console.WriteLine("2 Avsluta programmet");
                Console.WriteLine("Välj alternativ 1 eller 2:");
                string val = Console.ReadLine();
                // Hantera Menyvalet
                switch (val)
                {
                    case "1":
                        // Användaren vill beräkna wind chill


                        // Läs in temperatur och vindhastighet från användaren
                        Console.WriteLine("Ange temperature i Celsius:");
                        while (!double.TryParse(Console.ReadLine(), out temperature))
                        {
                            Console.WriteLine("Fel! Du måste skriva ett tal. Försök igen:");
                        }
                        // Fråga vilken enhet vinden anges i.
                        Console.WriteLine("Vill du ange vinden i km/h eller m/s? (skriv 'km/h' eller 'm/s')");
                        string enhet = Console.ReadLine();
                        // Fråga igen tills användaren skriver "km/h" eller "m/s"
                        while (enhet != "km/h" && enhet != "m/s")
                        {
                            Console.WriteLine("Fel! Skriv 'km/h' eller 'm/s':");
                            enhet = Console.ReadLine();
                        }

                        Console.WriteLine("Ange vindhastigheten:");
                        while (!double.TryParse(Console.ReadLine(), out vind))
                        {
                            Console.WriteLine("Fel! Du måste skriva ett tal. Försök igen:");
                        }
                        // Räkna om från m/s till km/h om det behövs
                        if (enhet == "m/s")
                        {
                            vind = vind * 3.6;
                        }
                        // Del 2 – Reflektion om debuggern:
                        // När programmet stannade vid breakpointen kunde jag se i Watch-fönstret att
                        // temperature var -20, vind var 36 (10 m/s omräknat till km/h) och wct fortfarande
                        // var 0, eftersom raden med formeln inte hade körts än. När jag tryckte F10 kördes
                        // den raden, och wct ändrades till -33,55. Det hjälper mot fel eftersom man kan se
                        // värdet på varje variabel medan programmet körs och direkt märka om något är orimligt.
                        // Om jag hade skrivit vind / 3.6 i stället för vind * 3.6 hade vind visat ungefär 2,8
                        // i stället för 36. Då hade jag sett felet på en gång.


                        // Räkna ut wind chill(Math.Pow används för upphöjt till)
                        wct = 13.12 + 0.6215 * temperature - 11.37 * Math.Pow(vind, 0.16) + 0.3965 * temperature * Math.Pow(vind, 0.16);

                        // Skriv ut resultatet med en decimal
                        Console.WriteLine("Wind chill-faktorn är " + wct.ToString("F1") + " grader.");

                        // Klassificera WCT-värdet med en if-else-kedja
                        // Bara den första grenen som är sann körs, därför börjar vi med varmaste
                        if (wct > -25)
                        {
                            
                           Console.WriteLine("Kallt");
                        }
                        else if (wct >= -35)
                        {
                            Console.WriteLine("Mycket kallt");
                        }
                        else if (wct >= -60)
                        {
                            Console.WriteLine("Risk för frostskada");
                        }
                        else
                        {
                            Console.WriteLine("Stor risk för frostskada");
                        }
                        break;
                    case "2":
                        // Avsluta programmet
                        Console.WriteLine("Tack och Hejdå!");
                        programmetKors = false;
                        break;

                    default:
                        // Om användaren skriver något annat än 1 eller 2
                        Console.WriteLine("Ogiltigt val. Försök igen.");
                        break;
                }    // slut på switch
            }
        }
    }
}