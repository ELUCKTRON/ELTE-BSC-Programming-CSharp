using System.Security.Cryptography.X509Certificates;

namespace Task1and2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////// program 1 :
            //try
            // {
            /* Console.WriteLine("please enter lenght of the rectangle ");
             int l = Int32.Parse(Console.ReadLine());
             Console.WriteLine("please enter width of the rectangle ");
             int w = Int32.Parse(Console.ReadLine());

             Console.WriteLine("the area of your rectangle is : " + (l * w) );
             Console.WriteLine("the perimeter of your rectangle is : " + 2 * (l + w));
            */

            // program 2 : 
            /*
            Console.WriteLine("please enter first number ");
            int a = Int32.Parse(Console.ReadLine());
            Console.WriteLine("please enter second number ");
            int b = Int32.Parse(Console.ReadLine());
            
            Console.WriteLine("(a2+b2)^2 : " + Math.Pow(a+b,2 ));
            Console.WriteLine("(a2+b2)^2 : " + ( (a * a) + (b * b) + (2*a*b) ) ) ;
            */

            // program 3 : 
            /*
            Console.WriteLine("please enter first number ");
            int a = Int32.Parse(Console.ReadLine());
            Console.WriteLine("please enter second number ");
            int b = Int32.Parse(Console.ReadLine());
            Console.WriteLine("please enter third number ");
            int c = Int32.Parse(Console.ReadLine());
            
            

            if (a * a + b * b == c * c || a*a + c*c == b*b || c*c + b*b == a*a) {
                Console.WriteLine("its right angled ");
            }
            else { Console.WriteLine("its NOT right angled "); }
            */

            //program 4
            /*
            Console.WriteLine("please enter liters ");
            float l = float.Parse(Console.ReadLine());
            Console.WriteLine("please enter km ");
            float k = float.Parse(Console.ReadLine());
            float consumption = ( l * 100 / k ) ;
            Console.WriteLine("the consumption is : " +consumption);
            Console.WriteLine("the consumption is : {0} ,consumption);
            Console.WriteLine($"the consumption is : {consumption} ");

            */

            // program 5
            /*
            Console.WriteLine("please enter kids ");
            int n = Int32.Parse(Console.ReadLine());
            Console.WriteLine("please enter apples ");
            int k = Int32.Parse(Console.ReadLine());
            Console.WriteLine("each kid gets "+k/n+" and there are this many left : "+ k % n );
            */

            //program 6
            /*
            
            Console.WriteLine("please enter num1 ");
            int x = Int32.Parse(Console.ReadLine());
            Console.WriteLine("please enter num2 ");
            int y = Int32.Parse(Console.ReadLine());
            if (x < y) { Console.WriteLine(x); } else { Console.WriteLine(y); }

            string[] m = Console.readline().Split(); // {6 , - 17 }
            int[] p = { m[0] , [m1] }
            int[] z = { x, y };
            Array.Sort(z);
            Console.WriteLine(z[0]);

            */
            // program 7
            /*
            Console.WriteLine("please enter num ");
            string x =Console.ReadLine();
            int digits = x.Length;
            if(digits == 3) { Console.WriteLine("its 3 digit "); } else { Console.WriteLine("not 3 digit "); }
            Console.WriteLine(digits);

            // another solution
            int N = Convert.ToInt32(Console.Readline());
            if ( N > 99 && N < 1000) { Console.WriteLine($" it has 3 number ")} 
            else { Console.WriteLine($" it has less than 3 number ") }
         
            */

            // program 8 
            /*
             
            Console.WriteLine("please enter num1 ");
            int x = Int32.Parse(Console.ReadLine());
            Console.WriteLine("please enter num2 ");
            int y = Int32.Parse(Console.ReadLine());
            if(x % 2 != 0 || y % 2 != 0) { Console.WriteLine("there is an odd one "); } else { Console.WriteLine("non of them is odd"); }
            */

            //program 9
            /*
            Console.WriteLine("please enter first str ");
            string a = Console.ReadLine();
            Console.WriteLine("please enter second str ");
            string b = Console.ReadLine();
            Console.WriteLine("please enter third str ");
            string c = Console.ReadLine();

            
            string[] z = { a, b, c };
            Array.Sort(z, (x, y) => x.Length.CompareTo(y.Length));

            Console.WriteLine(z[0] + z[1] + z[2]);
            Console.WriteLine("maximum length : ", z[z.Length-1]);

            string[] l = Console.readLine().Split()
            string longest = l[0]
            foreach (string v in l){
            if( v.Lenght > l.Lengh ){
           lenght = v; 
           }

            
            }
            Console.WriteLine(v);





            */

            //program 10 

            Console.WriteLine("please enter a ");
            double a = double.Parse(Console.ReadLine());
            Console.WriteLine("please enter b ");
            double b = double.Parse(Console.ReadLine());
            Console.WriteLine("please enter c ");
            double c = double.Parse(Console.ReadLine());

            double delta = (b * b) - (4 * a * c);
            if (delta < 0) { Console.WriteLine("there is no real solotion"); }
            else if (delta==0)
            { double sol1 = -b / (2 * a) ;
                Console.WriteLine(sol1);
            } 
           
           else
            { 
            double sol1 = (-b + Math.Sqrt(delta) )/ (2 * a);
            double sol2 = (-b - Math.Sqrt(delta) ) / (2 * a);
                Console.WriteLine(sol1);
                Console.WriteLine(sol2);
            }


            //}catch(Exception ex)
            //{
            //  Console.WriteLine("please only write numbers ");
            //  Console.WriteLine(ex.ToString());

            // }


        }
    }
}