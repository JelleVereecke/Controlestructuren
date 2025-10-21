namespace opdracht3 {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Voer een zeer klein geheel getal in");
            short getal = short.Parse(Console.ReadLine());

            if(getal > 0 && getal != 0) {
                Console.WriteLine("Jouw getal is positief");
            } else if (getal == 0) {
                Console.WriteLine("Jouw getal is 0");
            } else {
                Console.WriteLine("Jouw getal is negatief");
            }
        }
    }
}
