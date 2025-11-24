namespace Loops;

class Program
{
    static void Main(string[] args)
    {
        double soma = 0,idade = 0,media;
        int cont = 0;
            idade = Convert.ToDouble(Console.ReadLine());
        
        while (idade >= 0)
        {
            soma = soma + idade;
            cont++;
            Console.WriteLine("Digite sua idade");
            idade = Convert.ToDouble(Console.ReadLine());
        }

        if (cont == 0 ) {
            Console.WriteLine("Impossivel de calcular");
            
        }
        else {
            media = soma / cont;
            Console.WriteLine($"A media dos numeros e {media} ");
        }

      
    }
}