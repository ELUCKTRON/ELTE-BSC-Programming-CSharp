namespace Class04
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //// program 1
            /*
            string[] months = { "jan", "feb", "march", "april", "may", "jun", "july", "augost", "september", "october", "november", "december" };

            Console.WriteLine("type the name of the month : ");
            string monthName = Console.ReadLine();

            int monthNumber = Array.IndexOf(months, monthName) + 1;
            Console.WriteLine(monthNumber);

            int N = 0;
            for(int i = 0; i < months.Length; i++)
            {
                if (months[i] == monthName)
                {
                    monthNumber = i + 1;
                    break;
                }

            }
            Console.WriteLine(monthNumber);
            */

            /// program 3
            /*
            string x = Console.ReadLine();
            char[] s = Console.ReadLine().ToCharArray();
           // s.Reverse();

            Console.WriteLine("reverce\n ");
            for (int i = s.Length - 1; i >= 0; i--)
            {
                Console.Write(s[i]);
            }
            Console.WriteLine("every second\n");
            for (int i = 1 ; i < s.Length ; i+=2)
            {

                Console.Write(s[i]);
            }
            // print Without syllables 

            string result = "";
            foreach (char c in s)
            {
                if ("AEIOUaeiou".IndexOf(c) == -1) {
                    result += c;
                }

            }
           Console.WriteLine(result);

            result = "";
            char[] syllables = { };
            foreach (char c in s)
            {
                bool found = false;
                char loerChar = char.ToLower(c);

                foreach (char lc in syllables) { if (loerChar == lc) { 
                        found = true; break; 
                    } }

            }
            */
            /// program 5 
            /*
            Console.WriteLine("enter length : ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"enter number {i + 1}:");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            int ans = 0;
                for (int i = 0; i < n; i++)
            {
                if (numbers[i] % 2 == 0)
                {
                    ans++;
                }
            }
            Console.WriteLine($"{ans} number of even");
            */

            ///////// many days its freezing
            /*
            Console.WriteLine("enter length : ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"enter degree {i + 1} : ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            int ans = 0;
            for (int i = 0; i < n; i++)
            {
                if (numbers[i] < 0 )
                {
                    ans++;
                }
            }
            Console.WriteLine($"{ans} number of freezing days");
            */
            ///////
            /*
            Console.WriteLine("enter length : ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"enter degree {i + 1} : ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            bool ans = true;
            for (int i = 1;i < numbers.Length;i++)
            {
                if (numbers[i] <= numbers[i -1 ])
                {
                    ans = false;
                    break;


                }

            }
            Console.WriteLine(ans);
            */
            ///////////  We have the result of N students on an exam. Give the first student who has the same result as one of his neighbors.

            Console.WriteLine("enter length : ");
            int n = Convert.ToInt32(Console.ReadLine());

            int[] numbers = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"enter degree {i + 1} : ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            int ans = 0;

            // one loop that also works for the first and the last student, and the answer is printed
            for (int i = 0; i < numbers.Length; i++)
            {

                if ((i > 0 && numbers[i] == numbers[i - 1]) || (i < numbers.Length - 1 && numbers[i] == numbers[i + 1]))
                {
                    ans = i + 1;

                    break;

                }

            }

            if (ans == 0) { Console.WriteLine("no such student"); }
            else { Console.WriteLine(ans); }



        }
    }
}