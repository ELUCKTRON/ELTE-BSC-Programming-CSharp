namespace class03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ///program 1 
            /*
            int N = Convert.ToInt32(Console.ReadLine());
            long fact = 1;

            for ( int i = N ; i >= 1; i--)
            {
                fact = fact * i;

            }

            Console.WriteLine(fact);
            */


            /// program 2 
            /*
              
              
             
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for ( int x = 1; x <= N; x++ )
            {
                if ( N % x == 0) {
                    sum = sum + x;
                
                }

            }
           Console.WriteLine(sum);
            */

            /// program 3 
            /*
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int x = 1; x <= N; x++)
            {
                if (N % x == 0 && x % 2 != 0)
                {
                    sum += + x;

                }

            }
            Console.WriteLine(sum);
            */
            /// program 5
            /*
            int N = Convert.ToInt32(Console.ReadLine());
            for(int i = 0; i < N; i++) {
                Console.Write(Math.Pow(i, 2));
                Console.Write("   ");

            }
            */
            //program 6
            /*
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            int sumline = 0;




            for (int i = 1; i <= N; i++)
            {
                for(int j = 1; j <= i; j++)
                {
                    sum += j;
                    sumline += j;
                }
                Console.WriteLine(sumline.ToString());
                sumline = 0;
            }
            */

            //// program 8
            /*
            int N = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < N; i++) { Console.Write("*"); }
            */

            ///program 9
            /*
            int width = Convert.ToInt32(Console.ReadLine());
            int length = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= width; i++)
            {
                for (int j = 1; j <= length; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            */






            // program 10
            /*
            int height = Convert.ToInt32(Console.ReadLine());
            
            for (int i = 1; i <= height; i++)
            {
                for (int j = 1; j <= i; j++)
                {

                    Console.Write("*");
                }

                Console.WriteLine();

            }
            for (int i = 1; i <= height; i++)
            {
                for (int j = i; j < height; j++)
                {

                    Console.Write(" ");
                }
                for (int k = 1; k <= i; k++) {
                    
                    Console.Write("*");
                }

                Console.WriteLine();

            }
            */

            /*
            
            char choice;
            do
            {
                Console.WriteLine("choose your program");
                Console.WriteLine("a: adds two numbers");
                Console.WriteLine("m: multiplies two numbers");
                Console.WriteLine("s: swaps two numbers");
                Console.WriteLine("e: exit");
                choice = Console.ReadLine().ToLower()[0];

                double a;
                double b;

                switch (choice)
                {

                    case 'a':
                        {
                            
                            Console.WriteLine("a: adds two numbers");
                            Console.WriteLine("give first number");
                            a = double.Parse(Console.ReadLine());
                            Console.WriteLine("give second number");
                            b = double.Parse(Console.ReadLine());
                            double result = a + b;
                            Console.WriteLine($"result of adding {a} + {b} = {result}");
                            break;
                        }

                    case 'm':
                        {
                            Console.WriteLine("m: multiplies two numbers");

                            a = double.Parse(Console.ReadLine());
                            b = double.Parse(Console.ReadLine());
                            Console.WriteLine(a*b);


                            break;
                        }
                    case 's':
                        {
                            Console.WriteLine("s: swaps two numbers");
                            a = double.Parse(Console.ReadLine());
                            b = double.Parse(Console.ReadLine());
                            double c = a;
                            a = b;
                            b = c;


                            Console.WriteLine( a + " : " + b);

                            break;
                        }
                    case 'e':
                        {
                            Console.WriteLine("exit");

                            break;
                        }


                } 
            } while (choice != 'e');
            */
            //// program 13
            /*
            string x = Console.ReadLine().Replace("0", "5");
            int a = int.Parse(x);
            Console.WriteLine(a);

            // another string method
            int number = int.Parse(x);
            for (int i = 0; i < x.Length; i++)
            {
                if (x[i] == '0')
                {
                    Console.Write(5);

                }
                else { Console.WriteLine(x[i]); }

            }
            /// another int 
            int result = 0;
            int p = 1;
            while (a < 0)
            {
                int digit = a % 10;
                result += (digit == 0 ? 5 : digit) * p;
                p *= 10;
                number /= 10;
            }
            */

            /*
           string s =  Console.ReadLine();
           int y = Int32.Parse(s);
      
          
         int[] digits = new int[s.Length];

            int i = 0;
            while ( y > 0)
            {

                digits[i] = y % 10;
                
                
                Console.WriteLine(digits[i]);

                y  = y / 10;
                i++;
            }
            string x = "";
            
            foreach (int z in digits)
            {
                x = x + z.ToString();
           
            }
            int b = Int32.Parse(x);
              Console.WriteLine(b);
            
            */
            /*
            string x = Console.ReadLine();
            char[] y = x.ToCharArray();
            foreach (char c in y) {

                Console.WriteLine(c);

            };
           */
            
        }
    }
}