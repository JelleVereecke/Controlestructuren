namespace opdracht5 {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Geef twee getallen in tussen -25000 en 25000");
            short getal1 = short.Parse(Console.ReadLine());
            short getal2 = short.Parse(Console.ReadLine());
            Console.WriteLine("{0} is het grootste getal", (getal1 > getal2)?"Getal 1":"Getal 2");
        }
    }
}
