namespace opdracht6 {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Geef 3 weerstanden in");
            float R1 = float.Parse(Console.ReadLine());
            float R2 = float.Parse(Console.ReadLine());
            float R3 = float.Parse(Console.ReadLine());

            Console.WriteLine("serie of parallel?");
            string serieParallel = Console.ReadLine();

            switch(serieParallel) {
                case ("serie"):
                    Console.WriteLine("De weerstand is {0:F2} Ohm", R1+R2+R3);
                    break;
                case ("parallel"):
                    Console.WriteLine("De weerstand is {0:F2} ohm", 1 / (1 / R1 + 1 / R2 + 1 / R3));
                    break;
                default:
                    goto case("serie");

            }
        }
    }
}
