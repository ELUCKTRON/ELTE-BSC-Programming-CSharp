using System.Diagnostics.Metrics;

namespace Gladiator
{
    /*<SAEED FATHALLAH KHANLOOBRISE>, <XXXXXX>
This solution was prepared and submitted by the student stated above for the assignment of the Programming course.
    I declare that this solution is my own work. I have not copied or used third party solutions.
    I have not passed my solution to my classmates, neither made it public.
Students’ regulation of Eötvös Loránd University (ELTE Regulations Vol. II. 74/C.§)
    states that as long as a student presents another student’s work - or at least the
    significant part of it - as his/her own performance, it will count as a disciplinary fault.
    The most serious consequence of a disciplinary fault can be dismissal of the student from the University.*/
    internal class Program
    {

        struct Gladiator {
            public string name;
            public int arrive;
            public string ADBC;
            public int battles;
            public int won;


        }
        static void Main(string[] args)
        {
            string[] firstline = Console.ReadLine().Split(";");
            int N;
            int W;
            while (firstline.Length != 2 || !int.TryParse(firstline[0],out N) || N < 1 || N > 200 
                || !int.TryParse(firstline[1],out W) || W < 1 || W > 30 ) { firstline = Console.ReadLine().Split(";"); }



            List<Gladiator> list = new List<Gladiator>();
            for (int i = 0; i < N; i++)
            {

                string[] lines = Console.ReadLine().Split(";");
                
                int arrive;
                int battles;
                int won;

                if (lines.Length == 5 && int.TryParse(lines[1], out arrive) && int.TryParse(lines[3], out battles)
                    && int.TryParse(lines[4], out won) && lines[0].Length >= 1 && lines[0].Length <= 50
                    && lines[2].Length == 2
                    && arrive >= 0 && arrive <= 500 && battles >= 0 && battles <= 100 && won >= 0 && won <= 100
                    ) {
                    Gladiator gladiator = new Gladiator();
                    gladiator.name = lines[0];
                    gladiator.arrive = arrive;
                    gladiator.ADBC = lines[2];
                    gladiator.battles = battles;
                    gladiator.won = won;


                    list.Add( gladiator );
                }

            }

            //1 

            List<Gladiator> wonMoreW = new List<Gladiator>();
            int count = 0;
            for (int i = 0;i < list.Count;i++) {

                if (list[i].won > W) {

                    count++;
                    wonMoreW.Add(list[i]);
                
                }
            }

            
            // Console.WriteLine(count);
            Console.WriteLine(wonMoreW.Count);

            // 2

            List<Gladiator> arriveBC = new List<Gladiator>();
            for (int i = 0; i < list.Count; i++)
            {

                if (list[i].ADBC.Equals("BC") && list[i].battles > 14 )
                {

                   
                    arriveBC.Add(list[i]);

                }
            }

            if (arriveBC.Count == 0) { 
                Console.WriteLine("NONE"); 
            }
            else {

                foreach (Gladiator a in arriveBC) { 
                Console.WriteLine(a.name);
                
                }
            
            }

            


            // 3
            List<Gladiator> sorted = new List<Gladiator>();
            foreach (Gladiator a in list)
            {

                sorted.Add(a);

            }



            //sorted.Sort((x,y) => x.won.CompareTo(y.won) );

            for (int i = 0; i < sorted.Count; i++) {
                int minIndex = i;
                int minWon = sorted[i].won;

                for (int j = i; j < sorted.Count; j++) {

                    if (sorted[j].won < minWon ) { minWon = sorted[j].won; minIndex = j; }
                
                }
            
                Gladiator temp = new Gladiator();
                temp = sorted[i];
                sorted[i] = sorted[minIndex];
                sorted[minIndex] = temp;
            
            }



             int battlecounter = 0;
             int times = 3;
             for (int i = sorted.Count - 1 ; times > 0 && i >= 0 ; i-- ) { // i >= 0: works also with fewer than 3 gladiators

                 battlecounter += sorted[i].won;
                times--;
             }


             // the task wants only the sum
             Console.WriteLine(battlecounter);

            // 4

             double winRate (Gladiator g) {

                if (g.battles == 0) { return 0; } // no battles: 0 / 0 is not a number
                double result = Convert.ToDouble(g.won) / Convert.ToDouble(g.battles);
                return result;
            
            }

            Gladiator theBest = new Gladiator();
            theBest = list[0];
            double BestWinRate = winRate(list[0]);

            foreach (Gladiator g in list)
            {
                if (winRate(g) > BestWinRate ) { BestWinRate = winRate(g); theBest = g; }

            }

            /*foreach (Gladiator g in list)
            {
                Console.WriteLine(winRate(g));

            }*/

            Console.WriteLine(theBest.name);
        }
    }
}
