namespace shopfortea
{
    internal class Program
    {

        public struct Tea {
          public string name;
          public int amount;

            public Tea (string Tname , int Tprice ) { 
            
                name = Tname;
                amount = Tprice;
            
            }         
        
        }

        static void Main(string[] args)
        {
           int N = Convert.ToInt32(Console.ReadLine());
           while (N < 1 || N > 100 ) { N = Convert.ToInt32(Console.ReadLine()); }

           List<Tea> list = new List<Tea>();

            for (int i = 0; i < N; i++) {
             Tea tea = new Tea ();
                tea.name = Console.ReadLine();
                tea.amount = Convert.ToInt32 (Console.ReadLine());
                while (tea.amount < 1 || tea.amount > 2000) { tea.amount = Convert.ToInt32(Console.ReadLine()); }

                list.Add(tea);

            }

            int maxind = 0;
            int maxval = list[0].amount;

            for (int i = 0; i < list.Count; i++) {
                if (list[i].amount > maxval) {
                    maxind = i;
                    maxval = list[i].amount;
                }
                
            
            }


            Console.WriteLine(maxind + 1);
        }
    }
}
