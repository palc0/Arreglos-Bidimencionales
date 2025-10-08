using System;
using System.Collections.Generic;

class Program
{
    const int Students = 4;
    const int Subjects = 3;

    static void Main()
    {
        Console.WriteLine("1) Promedios 4x3");
        Console.WriteLine("2) Matriz dinámica (máx/mín y posiciones)");
        Console.Write("Opción: ");
        var op = Console.ReadLine();

        if (op == "1") Promedios4x3();
        else if (op == "2") MatrizDinamica();
        else Console.WriteLine("Opción inválida.");
    }

    // === (1) Promedios: 4 estudiantes x 3 asignaturas ===
    static void Promedios4x3()
    {
        double[,] g = new double[Students, Subjects];

        for (int i = 0; i < Students; i++)
            for (int j = 0; j < Subjects; j++)
                g[i, j] = LeerDouble($"Nota Estudiante {i + 1}, Asignatura {j + 1} (0-100): ", 0, 100);

        Console.WriteLine("\nMatriz de calificaciones:");
        ImprimirTabla(g);

        Console.WriteLine("\nPromedio por estudiante:");
        for (int i = 0; i < Students; i++)
        {
            double s = 0;
            for (int j = 0; j < Subjects; j++) s += g[i, j];
            Console.WriteLine($"Estudiante {i + 1}: {(s / Subjects):F2}");
        }

        Console.WriteLine("\nPromedio por asignatura:");
        for (int j = 0; j < Subjects; j++)
        {
            double s = 0;
            for (int i = 0; i < Students; i++) s += g[i, j];
            Console.WriteLine($"Asignatura {j + 1}: {(s / Students):F2}");
        }
    }

    // === (2) Matriz dinámica: máximo, mínimo, posiciones ===
    static void MatrizDinamica()
    {
        int filas = LeerInt("Filas (>0): ", 1);
        int cols = LeerInt("Columnas (>0): ", 1);
        int[,] M = new int[filas, cols];

        Console.WriteLine("\nIngresa los valores enteros:");
        for (int i = 0; i < filas; i++)
            for (int j = 0; j < cols; j++)
                M[i, j] = LeerInt($"M[{i},{j}] = ");

        Console.WriteLine("\nMatriz:");
        ImprimirTabla(M);

        int max = int.MinValue, min = int.MaxValue;
        var posMax = new List<(int r, int c)>();
        var posMin = new List<(int r, int c)>();

        // Un solo recorrido para max/min y sus posiciones
        for (int i = 0; i < filas; i++)
            for (int j = 0; j < cols; j++)
            {
                int v = M[i, j];
                if (v > max) { max = v; posMax.Clear(); posMax.Add((i, j)); }
                else if (v == max) posMax.Add((i, j));

                if (v < min) { min = v; posMin.Clear(); posMin.Add((i, j)); }
                else if (v == min) posMin.Add((i, j));
            }

        Console.WriteLine($"\nMáximo = {max} en: {FormatearPosiciones(posMax)}");
        Console.WriteLine($"Mínimo = {min} en: {FormatearPosiciones(posMin)}");
    }

    // === Utilidades simples ===
    static int LeerInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max) return v;
            Console.WriteLine("Valor inválido.");
        }
    }

    static double LeerDouble(string prompt, double min = double.MinValue, double max = double.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double v) && v >= min && v <= max) return v;
            Console.WriteLine("Valor inválido.");
        }
    }

    static void ImprimirTabla(int[,] M)
    {
        int f = M.GetLength(0), c = M.GetLength(1);
        for (int i = 0; i < f; i++)
        {
            for (int j = 0; j < c; j++)
                Console.Write(M[i, j] + "\t");
            Console.WriteLine();
        }
    }

    static void ImprimirTabla(double[,] M)
    {
        int f = M.GetLength(0), c = M.GetLength(1);
        for (int i = 0; i < f; i++)
        {
            for (int j = 0; j < c; j++)
                Console.Write($"{M[i, j]:0.00}\t");
            Console.WriteLine();
        }
    }

    static string FormatearPosiciones(List<(int r, int c)> pos)
    {
        // Ej: (0,1) (2,2)
        var s = "";
        for (int i = 0; i < pos.Count; i++)
            s += $"({pos[i].r},{pos[i].c})" + (i < pos.Count - 1 ? " " : "");
        return s;
    }
}

