using System;

namespace u5pro10
{
    internal class Program
    {
        static int n = 22;
        static int m = 10;
        static int[] arreglo1 = new int[n];
        static int[] arreglo2 = new int[m];
        static int[] arreglo3 = new int[n + m];
        static Random rnd = new Random();
        static int i = 0;
        static int j = 0;
        static int k = 0;

        static void Main(string[] args)
        {
            //Ciclos para generar los numeros aleatorios y los guardan en los arreglos
            for (int i = 0; i < n; i++)
            {
                arreglo1[i] = rnd.Next(1, 2500);
            }
            for (int i = 0; i < m; i++)
            {
                arreglo2[i] = rnd.Next(1, 2500);
            }
            //Impresion de los numeros aleatorios generados sin ordenar
            Console.WriteLine("Arreglo 1 sin ordenar:");
            foreach (int x in arreglo1)
            {
                Console.Write(x + " ");
            }
            Console.WriteLine("\n\nArreglo 2 sin ordenar:");
            foreach (int x in arreglo2)
            {
                Console.Write(x + " ");
            }
            Array.Sort(arreglo1); //Ordena el arreglo1 
            Array.Sort(arreglo2); //Ordena el arreglo2


            //Metodo de ordenamiento de intercalacion simple 2

            while (i < n && j < m) // si ambos arreglos tienen elementos
            {
                //Si el arreglo1 en la posicion i es menor o igual al arreglo2 en la posicion j
                if (arreglo1[i] <= arreglo2[j]) 
                {
                    //El arreglo3 en la posicion k toma el valor del arreglo1 en la posicion i
                    arreglo3[k] = arreglo1[i];
                    i++; //Incrementa i, para que apunte al siguiente elemento del arreglo1
                }
                else //Si el arreglo2 en la posicion j es menor al arreglo1 en la posicion i
                {
                    arreglo3[k] = arreglo2[j]; //El arreglo3 en la posicion k toma el valor del arreglo2 en la posicion j
                    j++; //Incrementa j, para que apunte al siguiente elemento del arreglo2
                }
                k++; //Incrementa k, para que apunte al siguiente elemento del arreglo3
            }

            if (i == n) //Si se han recorrido todos los elementos del arreglo1
            {
                //Ciclo para copiar los elementos restantes del arreglo2 al arreglo3
                for (int p = j; p < m; p++)
                {
                    arreglo3[k] = arreglo2[p]; //Copia el elemento del arreglo2 al arreglo3
                    k++; //Incrementa k, para que apunte al siguiente elemento del arreglo3
                }
            }
            else //Si se han recorrido todos los elementos del arreglo2
            {
                //Ciclo para copiar los elementos restantes del arreglo1 al arreglo3
                for (int p = i; p < n; p++)
                {
                    arreglo3[k] = arreglo1[p]; //Copia el elemento del arreglo1 al arreglo3
                    k++; //Incrementa k, para que apunte al siguiente elemento del arreglo3
                }
            }
            //Impresion de los numeros aleatorios ordenados
            Console.WriteLine("\n\nArreglo ordenado:");
            foreach (int x in arreglo3)
            {
                Console.Write(x + " ");
            }

            Console.ReadKey();
        }
    }
}
