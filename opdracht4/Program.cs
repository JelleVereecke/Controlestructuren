namespace opdracht4 {
    internal class Program {
        static void Main(string[] args) {
            Console.Write("Geef de temperatuur in: ");
            int temp = int.Parse(Console.ReadLine());

            if(temp < 0) {
                Console.WriteLine("Het is zeer koud");
            } else if(temp > 30) {
                Console.WriteLine("Het is zeer warm");
            } else {
                Console.WriteLine("Het is een goede temperatuur");
            }
        }
    }
}
