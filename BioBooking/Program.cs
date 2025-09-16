namespace BioBooking
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            // Lista för att lagra minBlogg strängvektorer

            List<string[]> Cinema = new List<string[]>();
            bool minBool = true;

            while (minBool)
            {
                // Skriver ut valmenyn i början så att användaren kan välja mellan dem
                Console.WriteLine("Welcome to Cinema.com");
                Console.WriteLine("Menu:");
                Console.WriteLine("[1] Movie list");
                Console.WriteLine("[2] choose a movie");
                Console.WriteLine("[3] add student discount");
                Console.WriteLine("[4] write out reciepe");
                Console.WriteLine("[5] exit");

                /* Använder SparaInlägg metoden för att lagra nya inlägg i listan (minBlogg)
                   och samma sak med de andra metoderna skriva ut och söka*/

                switch (Console.ReadLine())
                {
                    case "1":
                        Movies(Cinema);
                        break;

                    case "2":
                        SkrivUtInlägg(Cinema);
                        break;

                    case "3":
                        SökInlägg(Cinema);
                        break;

                    case "4":
                        SökInlägg(Cinema);
                        break;


                    case "5":
                        minBool = false; // Avsluta programmet
                        Console.WriteLine("exit program");
                        break;

                    default: // Felhantering vid fel val
                        Console.WriteLine("wrong choose, try again");
                        break;
                }
            }
        }

        /* Här sparas inläggen genom att först be användaren ange titeln ett namn
           sedan skapas det en vektor som lagrar dess värden, efter att inlägget 
           har skapats läggs det till i (minblogg) */

        static void Movies(List<string[]> minBlogg)
        {
            Console.Write("type number\n");
            Console.WriteLine("[1]Bamse: on saturday 17.00\n[2]breaking surface: on wednesday 18.00\n[3]Tuffa gänget: on friday 15.30");
            
            switch (Console.ReadLine())
            {
                case "1":
                    Console.WriteLine("you chose Bamse, price 50kr");
                    break;

                case "2":
                    Console.WriteLine("you chose Breaking surface, price 120kr");
                    break;
                

            }



        }

        // Metod för att skriva ut alla inlägg
        static void SkrivUtInlägg(List<string[]> minBlogg)
        {
            // Här kontrollerar jag om count är == 0 då finns det inga inlägg att redovisa 
            if (minBlogg.Count == 0)
            {
                // Meddelande om det finns inget inlägg att skriva ut
                Console.WriteLine("Inga inlägg hittades");
                return;
            }

            /* Använder en for-loop för att gå igenom varje inlägg i (minblogg) */
            Console.WriteLine("Inlägg i bloggen:");

            /* använder mig av for loop för att skriva ut varje inlägg,
               startar loopvariabeln i på 0, i++ Ökar värdet av i med 1 efter varje cykel
               så att loopen går vidare till nästa inlägg*/

            for (int i = 0; i < minBlogg.Count; i++)
            {
                Console.WriteLine($"Inlägg {i + 1}:");
                Console.WriteLine($"Titel: {minBlogg[i][0]}");
                Console.WriteLine($"Text: {minBlogg[i][1]}");
                Console.WriteLine(); // Tom rad för avstånd
            }
        }

        // Här använder jag metoden sökinlägg för att hitta sparade inlägg i minBlogg lista
        static void SökInlägg(List<string[]> minBlogg)
        {
            if (minBlogg.Count == 0)  //här kontrollerar jag om count är == 0 då finns det inga inlägg
            {
                // Ett meddelande om att det finns inget sparat vid sökning
                Console.WriteLine("Inga inlägg är sparade");
                return;// returnerar till valmenyn
            }
        }
    }
}
