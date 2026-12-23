namespace ConsoleApp6
{
    internal class Program
    {
       public struct Winery
        {
            public string name;
            public Wine wine;
           
       }
        public struct Wine { 
          public string name;
           public int value;
            public int price;


        
        }


        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            List<Winery> list = new List<Winery>();

            for (int i = 0; i < n; i++) { 
            
             string[] line = Console.ReadLine().Split(";");
               
             Winery winery = new Winery();
            
                winery.name = line[0];
                Wine wine = new Wine();
                wine.name = line[1];
                wine.value = int.Parse(line[2]);
                wine.price = int.Parse(line[3]);
                winery.wine = wine;

                bool exist = false;
                for (int j = 0; j < list.Count; j++)
                {

                    
                    if (winery.name == list[j].name && list[j].wine.name == wine.name)
                    {

                        Wine modifiedWine = new Wine();

                        modifiedWine.name = list[j].wine.name;
                        modifiedWine.value = list[j].wine.value + wine.value;
                        modifiedWine.price = list[j].wine.price + wine.price;

                        list[j] = new Winery { name = winery.name, wine = modifiedWine };

                        exist = true;
                        break;

                    }
                    
                }
                if (!exist) { list.Add(winery); }
                



            }

            //Console.WriteLine("--------------");

            //foreach (Winery winery in list)
            //{
                
             //   Console.WriteLine(winery.name + " " + winery.wine.name + " " + winery.wine.value + " " + winery.wine.price);
            //}


            int max = list[0].wine.price;
            string maxname = list[0].name;
            int maxvalue = list[0].wine.value;
            string maxwinename = list[0].wine.name;

            for (int i = 0; i < list.Count ; i++)
            {

                if (max < list[i].wine.price)
                { 
                max = list[i].wine.price;
                maxname = list[i].name;
                maxvalue = list[i].wine.value;
                maxwinename = list[i].wine.name;
                }


            }
           // Console.WriteLine("ANSW");
            Console.WriteLine(maxname + " " + maxwinename + " " + maxvalue );

        }
    }
}