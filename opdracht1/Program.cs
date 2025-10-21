namespace opdracht1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Geef een natuurlijk getal in:");
            uint getal = uint.Parse(Console.ReadLine());
            uint rest = getal % 2;

            if(rest == 0) {
                Console.WriteLine("{0} is een even getal", getal);
            } else {
                Console.WriteLine("{0} is een even ongetal", getal);
            }
        }
    }
}
