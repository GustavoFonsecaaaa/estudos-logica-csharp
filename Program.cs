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
    private static void Main(string[] args)
    {
        int num;

        Console.Write("Informe até que número você deseja receber as somas: ");
        num = int.Parse(Console.ReadLine());

        Console.WriteLine($"A soma dos números positivos é: {(SomaP(num))}");
        Console.WriteLine($"A soma dos números pares é: {(SomaPares(num))}");
        Console.WriteLine($"A soma dos números impares é: {(SomaImpares(num))}");

    }
}