namespace B3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string[] first = Console.ReadLine().Split(" ");
            while (int.Parse(first[0]) < 1 || int.Parse(first[0]) > 1000 || int.Parse(first[1]) < 1 || int.Parse(first[1]) > 1000 ||
                int.Parse(first[2]) < 20 || int.Parse(first[2]) > 50) {
                first = Console.ReadLine().Split(" ");
            }
            int N = int.Parse(first[0]);
            int M = int.Parse(first[1]);
            int L = int.Parse(first[2]);


            List<int[]> settlements = new List<int[]>();
            for (int i = 0; i < N; i++) {
                bool test = true;
                int[] T = new int[M];
                while (test)
                {
                    string[] second = Console.ReadLine().Split(" ");
                    bool isValidInput = true;
                    for (int z = 0; z < second.Length; z++)
                    {

                        int checker;
                        if (!int.TryParse(second[z], out checker) || checker < 0 || checker > 50)
                        {
                           // Console.WriteLine("this is error " + checker);
                                isValidInput = false;
                           //    test = false; // Exit loop if invalid input
                          //  settlements.Clear(); // Clear previously added invalid input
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


/*            Console.WriteLine("-----------------------------");
            Console.WriteLine(settlements.Count);
            foreach (int[] m in settlements)
            {
                foreach (int x in m)
                { 
                
                Console.Write(x);
                }    
              Console.WriteLine("\n");
            
            
            }*/

           




            /*List<int[]> settlements = new List<int[]>();

            for (int i = 0; i < N; i++)
            {
                string[] second =Console.ReadLine().Split(" ");

                bool shouldbreak = false;
                for (int z = 0; z < second.Length; z++)
                {
                    if (shouldbreak == true) { break; }

                    int checker;
                    if (int.TryParse(second[z],out checker) )
                    {
                    
                        while (int.Parse(second[z]) < 0 || int.Parse(second[z]) > 50 )
                     {
                        second = Console.ReadLine().Split(" ");
                        shouldbreak = true;
                        break;

                     }

                    }
                    else  { second = Console.ReadLine().Split(" "); break; }
                    

                }
                int[] T = new int[M];
                for( int j = 0; j < second.Length; j++ )
                {
                    T[j] = int.Parse(second[j]);
                }    
                settlements.Add(T);
            }*/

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

                int difference = Maximum - minimum;
                differences.Add(difference);
            }

            int maxdifference = differences[0];
            int maxId = 0;
            for(int z = 1; z < differences.Count; z++ )
            {
                if (differences[z] > maxdifference ) { maxdifference = differences[z]; maxId = z; }

            }

            Console.WriteLine(maxId+1);

        }
    }
}