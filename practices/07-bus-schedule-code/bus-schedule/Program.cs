namespace Buss
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = Convert.ToInt32(Console.ReadLine());

            while (N < 1 || N > 100)
            {
                N = Convert.ToInt32(Console.ReadLine());
            }

            List<string[]> busses = new List<string[]>();
            for (int i = 0; i < N; i++)
            {

                string[] x = Console.ReadLine().Split();

                if (Convert.ToInt32(x[1]) <= (24 * 60)) { busses.Add(x); }

            }


            string ans = "NO";

            foreach (string[] z in busses)
            {
                if (z[0] == "Szekszard" & Convert.ToInt32(z[1]) == -1 & Convert.ToInt32(z[2]) != 9999 )
                {

                    ans = "YES";
                }

            }
            Console.WriteLine(ans);
        }
    }
}
