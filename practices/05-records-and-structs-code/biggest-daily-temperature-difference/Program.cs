using System.Linq.Expressions;

namespace c1ex
{
    internal class Program
    {
        public struct Days {

           public int maxt;
           public  int mint;

        }



        static void Main(string[] args)
        {

            Console.WriteLine("Please Type Number of Days : ");
            int N = Convert.ToInt32(Console.ReadLine()); // number of days
            while (N<=0) {
                Console.WriteLine("Please Type CORRECT Number of Days ( N >= 0 ) : ");
                 N = Convert.ToInt32(Console.ReadLine());
            }
           

            Days[] days = new Days[N];

            for (int i = 0; i < N; i++)
            {
                Console.WriteLine($"Please Enter Max Temp For Day {i + 1} ");
                days[i].maxt= Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Please Enter Min Temp For Day {i + 1} ");
                days[i].mint = Convert.ToInt32(Console.ReadLine());
                while (days[i].maxt < days[i].mint ) {
                    Console.WriteLine($"MAX TEMP NEEDS TO BE HIGHER THAN MIN TEMP maxt > mint ");
                    Console.WriteLine($"Please Enter Max Temp For Day {i + 1} ");
                    days[i].maxt = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine($"Please Enter Min Temp For Day {i + 1} ");
                    days[i].mint = Convert.ToInt32(Console.ReadLine());
                }
                 
                }

            int MaxDif = days[0].maxt - days[0].mint;
            int NCnt = 1; // the first day counts too
            int[] OutDays = new int[N];
            OutDays[0] = 0;

            for (int i = 1 ; i< N; i++ ) {
                if (days[i].maxt - days[i].mint == MaxDif) {
                    OutDays[NCnt] = i ;
                    NCnt = NCnt + 1;
                }

                else if (days[i].maxt - days[i].mint > MaxDif) {
                    OutDays[0] = i;
                    NCnt = 1;
                    MaxDif = days[i].maxt - days[i].mint;

                }
            }


            Console.WriteLine(NCnt);
            // only the days that were found, not the empty places; day 1 is the first day, as in the questions above
            for (int i = 0; i < NCnt; i++)
            {
                Console.WriteLine(OutDays[i] + 1);

            }
        }


           
        }
    }

