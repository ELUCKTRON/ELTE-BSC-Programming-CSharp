using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design.Serialization;

namespace Rain
{
    internal class Program
    {

        public struct week
        {
            public  int day1;
            public  int day2;
            public  int day3;
            public  int day4;
            public  int day5;
            public  int day6;
            public  int day7;
            public int sum;

        }


        static void Main(string[] args)
        {
            int N = Convert.ToInt32(Console.ReadLine());
            while (N < 2 || N > 2000)
            {
                N = Convert.ToInt32(Console.ReadLine());

            }

            List<week> weeks = new List<week>();
            for (int i = 0; i < N; i++)
            {
                week z = new week();

                string[] days = Console.ReadLine().Split();
                z.day1 = Convert.ToInt32(days[0]);
                z.day2 = Convert.ToInt32(days[1]);
                z.day3 = Convert.ToInt32(days[2]);
                z.day4 = Convert.ToInt32(days[3]);
                z.day5 = Convert.ToInt32(days[4]);
                z.day6 = Convert.ToInt32(days[5]);
                z.day7 = Convert.ToInt32(days[6]);
                z.sum = z.day1 + z.day2 + z.day3 + z.day4 + z.day5 + z.day6 + z.day7;
                weeks.Add(z);

            }

            /// FIRST ANS

            
            foreach (week x in weeks) {
                Console.Write(x.sum + " ");
            }
            Console.WriteLine();

            /// second ans
            int maxrain = 0;
            int maxindex = 0;

            for (int i = 0; i < weeks.Count ; i++)
            {
                if ( weeks[i].sum > maxrain ) { 
                 
                    maxrain= weeks[i].sum;
                    maxindex= i;
                }

            }
            
            Console.WriteLine(maxindex + 1);
            

            //// third ans
            
            bool checkincrease (week z ) {

                if (z.day1 < z.day2 && z.day2 < z.day3 && z.day3 < z.day4 && z.day4 < z.day5 && z.day5 < z.day6 && z.day6 < z.day7)
                {
                    return true;
                }
                else {

                    return false;
                }
         
            }

            int countM = 0;
            List<int> m = new List<int>();

            for (int i = 0; i < weeks.Count; i++)
            {

                if ( checkincrease(weeks[i]) ) {
                    countM++;
                    m.Add(i);
                }

            }

            
            Console.Write (countM);
            foreach (int x in m) { Console.Write(" " + (x+1)); }
            Console.WriteLine();

            ////////// 4th ans

            int period = N / 2;

            // looks at every period of N/2 weeks and counts the days with rain
            int rainyDays (week x)
            {
                int[] d = { x.day1, x.day2, x.day3, x.day4, x.day5, x.day6, x.day7 };
                int c = 0;
                foreach (int r in d) { if (r > 0) { c++; } }
                return c;
            }

            int minValue = int.MaxValue;
            int minIndex = 0;

            for (int i=0; i + period <= N ; i++ )
            {
                int sumDays = 0;
                for (int j = i; j < i + period; j++) { sumDays += rainyDays(weeks[j]); }

                if ( sumDays < minValue )
                {
                    minValue = sumDays;
                    minIndex = i;

                }
            }

            
            Console.WriteLine(minIndex + 1);

            ////////////////////// 5th ans
            
            bool checker10mm (week x)
            {
                if ( x.sum <= 10 ) { return true; } else { return false; }
            }

            // finds the longest period without a gap, and prints 0 if there is no such week
            int start = 0;
            int bestStart = 0;
            int bestLength = 0;

            for (int i = 0; i < weeks.Count; i++)
            {
                if (checker10mm(weeks[i]))
                {
                    if (i - start + 1 > bestLength) { bestLength = i - start + 1; bestStart = start; }
                }
                else { start = i + 1; }
            }

            if (bestLength == 0) { Console.WriteLine(0); }
            else { Console.WriteLine((bestStart + 1) + " " + (bestStart + bestLength)); }

        }
    }
}