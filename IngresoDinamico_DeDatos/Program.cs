using System;

class Program
{
    static void Main()
    {

        Console.Write("¿Cuántos estudiantes? ");
        int n = int.Parse(Console.ReadLine());

        string[] nombres = new string[n];   // tamaño dinámico
        double[] califs = new double[n];

        // ── Llenar el arreglo ─────────────────────
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre estudiante {i + 1}: ");
            nombres[i] = Console.ReadLine();

            Console.Write($"Calificación de {nombres[i]}: ");
            califs[i] = double.Parse(Console.ReadLine());
        }

        // ── Mostrar resultados ────────────────────
        Console.WriteLine("\n╔══════ REPORTE ══════╗");
        double suma = 0;
        for (int i = 0; i < n; i++)
        {
            string estado = califs[i] >= 70 ? "✔ Aprobado" : "✘ Reprobado";
            Console.WriteLine($"║ {nombres[i],-15} {califs[i],5:F1}  {estado}");
            suma += califs[i];
        }
        Console.WriteLine($"╚═ Promedio grupal: {suma / n:F2}");
    }
}
