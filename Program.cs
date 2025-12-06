using System.Runtime.InteropServices;

internal class Program
{

    static int SomaP(int num)
    {
        int resultadoP = 0, i = 0;

        for (; i <= num; i++)
        {
            if (i > 0)
            {
                resultadoP = resultadoP + i;
            }
        }
        return resultadoP;
    }

    static int SomaPares(int num)
    {
        int resultadoPares = 0, i = 0;

        for (; i <= num; i++)
        {
            if (i % 2 == 0)
            {
                resultadoPares = resultadoPares + i;
            }
        }
        return resultadoPares;
    }

    static int SomaImpares(int num)
    {
        int resultadoImpares = 0, i = 0;

        for (; i <= num; i++)
        {
            if (i % 2 == 1)
            {
                resultadoImpares = resultadoImpares + i;
            }
        }
        return resultadoImpares;
    }

    static void EscreverSomaPositivos(int num)
    {
        
        Console.WriteLine($"Números Positivos até {num} ");
        for (int i = 1; i <= num; i++)
        {
            
            Console.Write(i + " "); 
        }
        Console.WriteLine();
    }


    static void EscreverSomaPares(int num)
    {
       Console.WriteLine($"Números Pares até {num}");
        for (int i = 1; i <= num; i++)
        {
            if (i % 2 == 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }
    static void EscreverSomaImpares(int num)
    {
        Console.WriteLine($"Números Ímpares até {num}");
        for (int i = 1; i <= num; i++)
        {
            if (i % 2 != 0)
            {
                Console.Write(i + " ");
            }
        }
        Console.WriteLine();
    }
    private static void Main(string[] args)
    {
        int num;

        Console.Write("Informe até que número você deseja receber as somas: ");
        num = int.Parse(Console.ReadLine());

        EscreverSomaPositivos(num);
        Console.WriteLine($"A soma dos núumeros é {(SomaP(num))}");
        EscreverSomaPares(num);
        Console.WriteLine($"A soma dos núumeros pares é {(SomaPares(num))}");
        EscreverSomaImpares(num);
        Console.WriteLine($"A soma dos núumeros impares é {(SomaImpares(num))}");
    }
}