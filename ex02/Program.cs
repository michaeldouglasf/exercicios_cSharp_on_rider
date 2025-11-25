namespace ex02;

class Program
{
    static void Main(string[] args)
    {
        int N;
        
        N = Convert.ToInt32(Console.ReadLine());
        int[] vet = new int[N];

        string[] s = Console.ReadLine().Split(' ');
        for (int i = 0; i < N; i++)
        {
            vet[i] = Convert.ToInt32(s[i]);
        }

        for (int i = 0; i < N; i++)
        {
            if (vet[i] < 0)
            {
                Console.WriteLine(vet[i]);
            }
        }
    }
}