using System.Runtime.ExceptionServices;

namespace shortestroad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] firstline = Console.ReadLine().Split();
            int N = Convert.ToInt32(firstline[0]);
            int M = Convert.ToInt32(firstline[1]);
            while (N < 1 || N > 10000 || M < 1 || M > 100)
            {
                firstline = Console.ReadLine().Split();
                 N = Convert.ToInt32(firstline[0]);
                 M = Convert.ToInt32(firstline[1]);
            }
           
            

            int[] length = new int[M];
            for (int i = 0; i < M; i++) {
                string[] line = Console.ReadLine().Split();
                int first = int.Parse(line[0]);
                int second = int.Parse(line[1]);
                while (second < first ) {
                    line = Console.ReadLine().Split();
                    first = int.Parse(line[0]);
                    second = int.Parse(line[1]);
                }

                length[i] = second - first;
            }

            int shortest = length[0];
            foreach (int i in length)
            {
                if (i < shortest) { shortest = i; }

            }

            Console.WriteLine(shortest);
        }
    }
}
