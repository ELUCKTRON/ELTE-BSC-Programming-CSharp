namespace NoBite
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = Convert.ToInt32(Console.ReadLine());
            while ( N < 1 || N > 100) { N = Convert.ToInt32(Console.ReadLine());  }

            int[] fishes = new int[N];
            for (int i = 0; i < N; i++)
            {
                fishes[i] = Convert.ToInt32(Console.ReadLine());
                while (fishes[i] > 30 || fishes[i] < 0 ) { fishes[i] = Convert.ToInt32(Console.ReadLine()); }


            }

            int index = -1;
            for (int i = 0; i < N; i ++) {
                if (fishes[i] == 0) {
                    index = i;
                    break;
                }
            }

            if (index == -1) { Console.WriteLine(index); }
            else { Console.WriteLine(index + 1 ); }
            
        }
    }
}
