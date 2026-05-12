using MatematikaLibraries;

namespace Main
{
    internal static class Program
    {

        static void Main(string[] args)
        {
            //FPB
            Console.WriteLine("FPB dari 60 dan 45 adalah " + MatematikaLibraries.MatematikaLibraries.FPB(60, 45));

            //KPK
            Console.WriteLine("KPK dari 12 dan 8 adalah " + MatematikaLibraries.MatematikaLibraries.KPK(12, 8));

            //Turunan
            Console.WriteLine("Turunan dari persamaan polinomial {1, 4, -12, 9} adalah " + MatematikaLibraries.MatematikaLibraries.Turunan(new int[] { 1, 4, -12, 9 }));

            //Integral
            Console.WriteLine("Integral dari persamaan {4, 6, -12, 9} adalah " + MatematikaLibraries.MatematikaLibraries.Integral(new int[] { 4, 6, -12, 9 }));

        }
    }
}