using Consoela = System.Console;
namespace opdracht2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Consoela.WriteLine("Geef 3 gehele getallen op:");
            int getal1 = int.Parse(Consoela.ReadLine());
            int getal2 = int.Parse(Consoela.ReadLine());
            int getal3 = int.Parse(Consoela.ReadLine());

            if(getal1 < getal2) {
                if(getal1 < getal3){
                    Consoela.WriteLine("Getal 1, '{0}', is het kleinste getal", getal1);
                } else {
                    Consoela.WriteLine("Getal 3, '{0}', is het kleinste getal", getal3);
                }
            } else {
                if (getal2 < getal3) {
                    Consoela.WriteLine("Getal 2, '{0}', is het kleinste getal", getal2);
                }
                else {
                    Consoela.WriteLine("Getal 3, '{0}', is het kleinste getal", getal3);
                }
            }
        }
    }
}
