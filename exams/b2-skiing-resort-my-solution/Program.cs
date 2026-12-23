namespace b2_task7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = Convert.ToInt32(Console.ReadLine());
            while (N < 0 || N > 100)
            {
                N = Convert.ToInt32(Console.ReadLine());
            }
            int[] A = new int[N];
            for (int i = 0; i < N; i++)
            {
                A[i] = Convert.ToInt32(Console.ReadLine());
                while (A[i] < 0 || A[i] > 300)
                {
                    A[i] = Convert.ToInt32(Console.ReadLine());
                }
            }
            int cnt = 0;
            int[] B = new int[N];
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] == 0)
                {
                    B[cnt] = i;
                    cnt = cnt + 1;

                }
            }
            Console.Write(cnt);
            for (int i = 0; i < cnt; i++)
            {
                Console.Write(" " + (B[i] + 1));
            }



            /*
            int cnt = 0;
            List<int> B = new List<int>();
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] == 0)
                {
                    cnt = cnt + 1;
                    B.Add(i);
                }
            }
            Console.Write(cnt);
            foreach (int i in B)
            {
                Console.Write(" " + (i+1));
            }
            */







        }
    }
}