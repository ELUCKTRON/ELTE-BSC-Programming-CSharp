using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace class7
{
    internal class Program
    {
        /*
         public struct city
        {
           public int D;
           public int P;

        }
        */

        public struct Buss {
           public string city;
           public int arrival;
           public int departure;
        }

        static void Main(string[] args)
        {
            /* 1-
            string input = Console.ReadLine();
            int dayslength = Convert.ToInt32(input.Split(" ")[0]);
            int compdays = Convert.ToInt32(input.Split(" ")[1]);
            int[] metrics = new int[dayslength];
            int cnt = 0;
            for (int i = 0; i < dayslength; i++)
            {
                metrics[i] = Convert.ToInt32(Console.ReadLine());
            }
          
            for (int i = 0; i < metrics.Length; i++)
            {
                if (metrics[i] > 100)
                    cnt++;
            }
            Console.WriteLine(cnt);
            */

            /* 2-
            int N = int.Parse(Console.ReadLine());

            while (N < 1 || N > 100) { 
            N=int.Parse(Console.ReadLine());
            }

            int[] L = new int[N];
            for (int i = 0; i < N; i++)
            {
                L[i] = Convert.ToInt32(Console.ReadLine());
                while ( L[i] < 1 || L[i] > 100)
                {
                    L[i] = int.Parse(Console.ReadLine());
                }
            }

            int result = 0;
            for (int i = 0; i < L.Length; i++)
            {

                result =  result + Convert.ToInt32(Math.Pow(L[i],3)) ;
            }


            Console.WriteLine(result);
            */

            /*

                 int N = int.Parse(Console.ReadLine());

                 while (N < 1 || N > 100)
                 {
                     N = int.Parse(Console.ReadLine());
                 }



             string[] x = new string[N];


                 List<city> cities = new List<city>();


                 for (int i = 0; i < N; i++)
                 {
                     city c = new city();

                     x = Console.ReadLine().Split();


                     c.D = Convert.ToInt32(x[0]);
                     while (c.D< 1 || c.D > 20000)
                     {
                         x = Console.ReadLine().Split("");
                     }


                     c.P = Convert.ToInt32(x[1]);
                     while (c.P < 1 || c.P > 2000000)
                     {
                         x = Console.ReadLine().Split("");
                     }

                     cities.Add(c);
                 }

                 int maxP = 0;
                 int maxD = 0 ;
                 foreach (city z in cities)
                 {
                     if (z.D>maxD) { 
                        maxD = z.D;
                        maxP = z.P;
                     }
                 }

                 Console.WriteLine(maxP);
            */

            /// 3
            

            int N = int.Parse(Console.ReadLine());

            while (N < 1 || N > 100)
            {
                N = int.Parse(Console.ReadLine());
            }


        }
    }
}