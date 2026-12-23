namespace B3
{
    internal class Program
    {

       

        static void Main(string[] args)
        {
            Console.WriteLine("Write the number of settlements and the number of days and limit of temperature with space between :");
            string[] first = Console.ReadLine().Split(" ");

            int N;
            int M;
            int L;

            while (first.Length != 3 || !int.TryParse(first[0],out N) || N < 1 || N > 1000 || !int.TryParse(first[1],out M) || M < 1 || M > 1000 ||
                !int.TryParse(first[2],out L) || L < 20 || L > 50) {

                Console.WriteLine("Wrong input , it should be (1<=N<=1000)(1<=M<=1000)(20<=L<=50) : ");
                first = Console.ReadLine().Split(" ");
            }
            


            List<int[]> settlements = new List<int[]>();
            for (int i = 0; i < N; i++) {
                bool test = true;
                int[] T = new int[M];
                while (test)
                {
                    Console.WriteLine($"Write the temperatures for the {i+1} Settlement with space between :");
                    string[] second = Console.ReadLine().Split(" ");
                    bool isValidInput = true;
                    for (int z = 0; z < second.Length; z++)
                    {

                        int checker;
                        if (second.Length != M || !int.TryParse(second[z], out checker) || checker < 0 || checker > 50)
                        {
                          
                                isValidInput = false;
                                 Console.WriteLine($"Settlement {i+1} input was wrong and will not be considered ");
                            break;
                        }
                        else
                        {
                
                                T[z] = int.Parse(second[z]);
             
                            if (second.Length == z + 1) { test = false; }
                        }
                    }

                    if (!isValidInput)
                    {
                        break; // Break the current iteration if invalid input
                    }

                }

                if (!test) { settlements.Add(T); }
                
            }

            int differenceCounter(int x, int y)
            { int resault = x - y;
                return resault; }

            List<int> differences = new List<int>();
            foreach (int[] T in settlements )
            {
                int minimum = T[0];
                int Maximum = T[0];

                for (int i = 1; i < T.Length; i++)
                {
                    if (T[i] < minimum) { minimum = T[i]; }
                    if (T[i] > Maximum) { Maximum = T[i]; }
                
                }
                //  int difference = Maximum - minimum;
                int difference = differenceCounter(Maximum,minimum);
                differences.Add(difference);
            }
            int maxdifference = differences[0];
            int maxId = 0;
            for(int z = 1; z < differences.Count; z++ )
            {
                if (differences[z] > maxdifference )
                { maxdifference = differences[z]; maxId = z; }

            }

            Console.WriteLine("Settlement Id Of Biggest Temp-Difference is : ");
            Console.WriteLine(maxId+1);

        }
    }
}