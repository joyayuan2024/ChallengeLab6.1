// You are given an n x n 2D matrix representing an image, rotate the image by 90 degrees (clockwise).

// You have to rotate the image in-place, which means you have to modify the input 2D matrix directly. DO NOT allocate another 2D matrix and do the rotation.

using System;

class RotateMatrix
{
    /*
    public static void Rotate(int[][] matrix)
    {
        int n = matrix.Length;

        // Step 1: Transpose (swap across diagonal)
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                int temp = matrix[i][j];
                matrix[i][j] = matrix[j][i];
                matrix[j][i] = temp;
            }
        }

        // Step 2: Reverse each row
        for (int i = 0; i < n; i++)
        {
            Array.Reverse(matrix[i]);
        }
    }
    */


    static void PrintMatrix(int[][] matrix)
    {
        foreach (var row in matrix)
        {
            Console.WriteLine(string.Join(" ", row));
        }
    }

    static void Main(string[] args)
    {
        // Example 1
        int[][] matrix1 = new int[][]
        {
            new int[] {1, 2, 3},
            new int[] {4, 5, 6},
            new int[] {7, 8, 9}
        };

        Console.WriteLine("Original Matrix:");
        PrintMatrix(matrix1);

        Rotate(matrix1);

        Console.WriteLine("\nRotated Matrix:");
        PrintMatrix(matrix1);

        // Example 2
        int[][] matrix2 = new int[][]
        {
            new int[] {5, 1, 9, 11},
            new int[] {2, 4, 8, 10},
            new int[] {13, 3, 6, 7},
            new int[] {15, 14, 12, 16}
        };

        Console.WriteLine("\nOriginal Matrix:");
        PrintMatrix(matrix2);

        Rotate(matrix2);

        Console.WriteLine("\nRotated Matrix:");
        PrintMatrix(matrix2);
    }


    static void Rotate(int[][] matrix)
    {
        if (matrix == null || matrix.Length <= 1)
        {
            return;
        }
        int n = matrix.Length;
        for (int i = 0; i < n; i++)
        {
            for (int j = i; j < n; j++)
            {
                int temp = matrix[i][j];
                matrix[i][j] = matrix[j][i];
                matrix[j][i] = temp;
            }
        }
        for (int i = 0; i < n; i++)
        {
            int head = 0;
            int tail = n - 1;
            while (head < tail)
            {
                int temp = matrix[i][head];
                matrix[i][head] = matrix[i][tail];
                matrix[i][tail] = temp;
                head++;
                tail--;
            }
        }
    }
}
