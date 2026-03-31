using System;

class Program
{
    static void Main()
    {
        // Definindo o tamanho e a matriz no padrão C#
        const int TAM = 3;
        int[,] matriz = new int[TAM, TAM];

        // 1. Preenchimento da Matriz
        for (int i = 0; i < TAM; i++)
        {
            for (int j = 0; j < TAM; j++)
            {
                Console.Write($"Valor [{i}][{j}]: ");
                // No C#, usamos int.Parse para converter a entrada de texto
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        Console.WriteLine("\nDiagonal Secundaria:");

        // 2. Lógica para exibir apenas a diagonal secundária
        for (int i = 0; i < TAM; i++)
        {
            for (int j = 0; j < TAM; j++)
            {
                // A condição i + j == TAM - 1 identifica a diagonal inversa
                if (i + j == TAM - 1)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                else
                {
                    // Imprime um espaço tabulado para manter o alinhamento visual
                    Console.Write(" \t");
                }
            }
            Console.WriteLine(); // Quebra de linha ao fim de cada linha da matriz
        }

        // Simulação do system("pause")
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}
