using System.Diagnostics;

namespace ex01;

class Program
{
    static void Main(string[] args)
    {
        double [] vet;
        int N;
        N = int.Parse(Console.ReadLine());
        vet = new double[N];
        
        for (int i = 0; i < N; i++)
        {
            vet[i] = Convert.ToDouble(Console.ReadLine());
        }

        for (int i = 0; i < N; i++)
        {
            Console.WriteLine(vet[i]);
        }
    }
}