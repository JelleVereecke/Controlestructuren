namespace opdracht7 {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Welke grootheid wil je berekenen?");
            string grootheid = Console.ReadLine();

            float spanning, stroom, weerstand;

            switch(grootheid) {
                case ("spanning"):
                    Console.Write("Voer de stroom in: ");
                    stroom = float.Parse(Console.ReadLine());
                    Console.Write("Voer de weerstand in: ");
                    weerstand = float.Parse(Console.ReadLine());

                    spanning = stroom * weerstand;

                    Console.WriteLine("De spanning is: {0}V", spanning);

                    break;
                case ("stroom"):
                    Console.Write("Voer de spanning in: ");
                    spanning = float.Parse(Console.ReadLine());
                    Console.Write("Voer de weerstand in: ");
                    weerstand = float.Parse(Console.ReadLine());

                    stroom = spanning / weerstand;

                    Console.WriteLine("De stroom is: {0}A", stroom);

                    break;
                case ("weerstand"):
                    Console.Write("Voer de spanning in: ");
                    spanning = float.Parse(Console.ReadLine());
                    Console.Write("Voer de stroom in: ");
                    stroom = float.Parse(Console.ReadLine());

                    weerstand = spanning / stroom;

                    Console.WriteLine("De weerstand is: {0} ohm", weerstand);

                    break;
                default:
                    Console.WriteLine("Geen geldige grootheid gelezen. Standaard spanning berekenen");
                    goto case ("spanning");
            }
        }
    }
}
