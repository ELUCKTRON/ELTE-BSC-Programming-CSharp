using System.Diagnostics.CodeAnalysis;

namespace Elves
{
    internal class Program
    {
        struct Elf {
            public int id;
            public int rack;
            public int[] gift;
            public int sum;
            public int min;
            
        }

        
        static void Main(string[] args)
        {



            string[] firstline = Console.ReadLine().Split(" ");
            while ( Convert.ToInt32(firstline[0]) < 0 || Convert.ToInt32(firstline[0]) > 1000 ||
                Convert.ToInt32(firstline[1]) < 0 || Convert.ToInt32(firstline[1]) > 2000 ) { firstline = Console.ReadLine().Split(" "); }
            int N = Convert.ToInt32(firstline[0]);
            int K = Convert.ToInt32(firstline[1]);

            List<Elf> elves = new List<Elf>();
            for (int i = 0; i < N ; i++)
            {
                Elf elf = new Elf();
               string[] line = Console.ReadLine().Split(" ");
                elf.id = i;
                elf.rack = Convert.ToInt32(line[0]);
                int[] temp = new int[elf.rack];
                for (int j = 0; j < elf.rack; j++)
                {
                    
                    temp[j] = Convert.ToInt32(line[j+1]);
                    
                }
                elf.gift = temp;

                int sum = 0;
                foreach (int x in temp)
                {
                    sum += x; 
                }
                elf.sum = sum;

                int min = temp[0];
                foreach (int x in temp)
                {
                    if (min > x) { min = x; }
                }
                elf.min = min;


                elves.Add(elf);
            }
            ///1
            int count = 0;
            foreach (Elf elf in elves)
            {
                foreach (int y in elf.gift) {
                    if (y == 10) { count++; } 
                        }
            }
            //Console.WriteLine(count);

            /////2
            int maxsum = 0;
            int maxid = 0;
            foreach (Elf elf in elves)
            {
                if ( elf.sum > maxsum ) { maxsum = elf.sum ; maxid =elf.id;  }

            }

           // Console.WriteLine(maxid+1);
            //3
            
            List<int> packers = new List<int>();
            int count2 = 0;
            foreach (Elf elf in elves)
            { 
             if( elf.sum > K ) { count2++; packers.Add(elf.id);  }
            }
         //   Console.Write(count2);
          //  foreach (int x in packers) { Console.Write(" "+(x+1)); }
            //4
            int maxMin = elves[0].min;
            foreach (Elf elf1 in elves) {
                if( elf1.min > maxMin ) {  maxMin = elf1.min ;}
            }

            string solution= "NO";
            foreach (Elf elf2 in elves)
            {
                if (elf2.sum < maxMin) { solution = "YES"; }
            }
            //Console.WriteLine();
            Console.WriteLine(solution);
        }
    }
}