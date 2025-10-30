namespace Somma_numeri_coprimi
{
    internal class Program
    {
        static bool ncoprimi(int a, int b)
        {
            float D = 0;
            for (int i = 2; i <= b; i++)
            {
                if (a % i == 0 && b % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        static int somma(int n)
        {
            int somma = 0;
            for (int i = 2; i <= n; i++)
            {
                if (ncoprimi(i, n) == true)
                {
                    somma = somma + i;
                }
            }
            return somma;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(" dimmi un numero ");
            int n1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(somma(n1));

        }
    }
} 

