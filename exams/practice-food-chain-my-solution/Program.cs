namespace foodchain
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = Convert.ToInt32 (Console.ReadLine());
            while (N < 1 || N > 30) { N = Convert.ToInt32(Console.ReadLine()); }

            string[] eater = new string[N];
            string[] eaten = new string[N];

            for (int i = 0; i < N; i++) { 
            
             string[] line = Console.ReadLine().Split();
                eater[i] = line[0];
                eaten[i] = line[1];
            }
            
            List<string> list = new List<string>();
            for (int i = 0;i < N; i++)
            {
                if (!list.Contains(eater[i]) & eater.Contains(eaten[i])  ) {

                    list.Add(eater[i]);
                }
            }
            Console.WriteLine(list.Count);

            foreach(string s in list) { Console.WriteLine(s);  }
        }
    }
}
