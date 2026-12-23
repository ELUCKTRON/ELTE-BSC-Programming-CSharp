using System.Diagnostics.Metrics;

namespace candyshop
{
    internal class Program
    {
        struct Factory {
           public int idfactory;
           public int idcandy;
           public int price;

        
        
        }

        static void Main(string[] args)
        {
            string[] firstline = Console.ReadLine().Split();
            while (firstline.Length < 3) { firstline = Console.ReadLine().Split(); }
                int N = Convert.ToInt32(firstline[0]);
                int M = Convert.ToInt32(firstline[1]);
                int K = Convert.ToInt32(firstline[2]);
                while (N < 2 || N > 10000 || M < 1 || M > 100 || K < 1 || K > 100)
                {
                    firstline = Console.ReadLine().Split();
                    N = Convert.ToInt32(firstline[0]);
                    M = Convert.ToInt32(firstline[1]);
                    K = Convert.ToInt32(firstline[2]);
                }
            

            List<Factory> list = new List<Factory>();
            for (int i = 0; i < N; i++)
            {
                string[] lines = Console.ReadLine().Split();
                while (lines.Length < 3) { lines = Console.ReadLine().Split(); }

                Factory factory = new Factory();
                factory.idfactory = Convert.ToInt32(lines[0]);
                factory.idcandy = Convert.ToInt32(lines[1]);
                factory.price = Convert.ToInt32(lines[2]);

                if ( factory.idfactory >= 1 & factory.idfactory <= M & factory.idcandy >= 1 & factory.idcandy <= K
                    & factory.price >= 1 & factory.price <= 10000
                    ) { list.Add(factory); }

            }


            ////1 
            List<Factory> list2 = new List<Factory>();
            int cheapest = list[0].price;
            int id = list[0].idfactory;
            int idcandy = list[0].idcandy;

            foreach ( Factory factory in list )
            {
                if (factory.price < cheapest) { cheapest = factory.price; id = factory.idfactory; idcandy = factory.idcandy; }

            }

          /*  foreach ( Factory factory in list )
            {
                if (factory.price == cheapest) { list2.Add(factory); }
            }*/

            /*int lowestid = list2[0].idfactory;
            foreach (Factory factory in list2) {
                if (factory.idfactory < lowestid) {  lowestid = factory.idfactory; }
            
            }*/

            Console.WriteLine(id + " " + idcandy );
            ///2
            List <Factory> maximums = new List<Factory>();
            List<int> counters = new List<int>();

            int maxid = list[0].idfactory;
            int correntmaxcounter = 0;

            for (int i = 0; i < list.Count ; i++) {

                int counterid = 0;
                for (int j = 0; j < list.Count ; j++)
                {
                    if (list[i].idfactory == list[j].idfactory) { counterid++; }

                }
                counters.Add(counterid);
                /*if (counterid > correntmaxcounter) { correntmaxcounter = counterid; 
                    maxid = list[i].idfactory;
                    }*/
            }
           
            int max = counters[0];
            for (int i = 0; i < counters.Count; i++) {
                if (max < counters[i]) { max = counters[i];   }
            }

            List<int> indexes = new List<int>();
            for (int i = 0; i < counters.Count; i++) {
                if (max == counters[i]) { indexes.Add(i); }
            }

            List<int> ids = new List<int>();
            foreach (int x in indexes)
            {
                ids.Add(list[x].idfactory);
            
            }

            int min = ids[0];
            for (int i = 0; i < ids.Count; i++) {
                if (min > ids[i]) { min = ids[i]; }
            }
            


            Console.WriteLine (min);

            ///3
            List<Factory> list3 = new List<Factory>();
          
                for (int i = 0; i < list.Count; i++)
                {
                if (list3.Count == 0) { list3.Add(list[0]); }
                else {

                    int j = 0;
                    while (j < list3.Count && list3[j].idfactory != list[i].idfactory)
                    {
                        j++;
                    }

                    if (j == list3.Count) { list3.Add(list[i]); }
                    else
                    {
                        if (list3[j].price < list[i].price)
                        {
                            Factory modified = new Factory();
                            modified.idfactory = list[i].idfactory;
                            modified.price = list[i].price;
                            modified.idcandy = list[i].idcandy;
                            list3[j] = modified;
                        }

                    }

                }
                    

                }

            // list3.Sort((x, y) => x.idfactory.CompareTo(y.idfactory));

            for (int i = 0; i < list3.Count; i++) {
                int minindex = i;
                int minid = list3[i].idfactory;
                for (int j = i; j < list3.Count; j++)
                {
                    if ( list3[j].idfactory < minid ) {
                    minid = list3[j].idfactory;
                        minindex = j;
                    
                    }
                }
                Factory temp = new Factory();
                temp = list3[i];
                list3[i] = list3[minindex] ;
                list3[minindex] = temp ;
              
            
            }

            
            string sol = "";
                foreach (Factory factory in list3)
            {
                sol = sol + " " + factory.idfactory + " " + factory.price;

            }

            Console.WriteLine(list3.Count + sol);


            /// 4 

            
            List<int> candy = new List<int>();
            for (int i = 0;i < list.Count;i++) {
                if ( !candy.Contains(list[i].idcandy) ) { candy.Add(list[i].idcandy); }
              
            
            }
            Console.WriteLine(candy.Count);

            // 5 

            List<int> uniqcandytypes = new List<int>();
            for (int i = 0; i < list.Count; i++)
            {
                int counter = 0;
                for (int j = 0; j < list.Count; j++)
                {
                    if (list[i].idcandy == list[j].idcandy) { counter++; }

                }
                if (counter == 1) { uniqcandytypes.Add(list[i].idcandy); }

            }

            uniqcandytypes.Sort();
            string s = "";
            foreach( int x in uniqcandytypes )
            {
            s = s + " " +  x ;
            }

            Console.WriteLine(uniqcandytypes.Count + s);

        }
    }
}
