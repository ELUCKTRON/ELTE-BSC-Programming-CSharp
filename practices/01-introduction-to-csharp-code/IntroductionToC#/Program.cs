using System.Collections;

namespace IntroductionToC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /////////////////////////////////////// console set value and how to write in console \\\\\\\\\\\\\\\\\\\\\\\

            /*Console.WriteLine("what is your name : !");
            string i = Console.ReadLine();
            Console.WriteLine("how old are you : !");
            int b = Convert.ToInt32(Console.ReadLine());
            string c = "My Name is : " + i + " and I am : " + b;
            Console.WriteLine(c);
            */

            ////////////////////////////////////////// IF , ELSE IF , ELSE \\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
            /*
            Console.WriteLine(" Please write your number to be checked : ");
            string i = Console.ReadLine();

            if (int.TryParse(i, out int result))
            {
                if(result % 2 == 0)
                {
                    Console.WriteLine("its even !");
                }
                else if (result % 2 != 0)
                {
                    Console.WriteLine("its odd !");
                }

            }

            else
            {
                Console.WriteLine("its not a number !");
            }
            */
            ///////////////////////////// short hand if else syntax  \\\\\\\\\\\\\\\\\\
            //////////////// var  = (condition) ? expression true : expression false ;
            /*
                        Console.WriteLine("Whats the time ? ");
                        int time = Convert.ToInt32( Console.ReadLine());

                        string daytime = (time >= 12) ? "good afternoon" : "good morning ";
                        Console.WriteLine(daytime);

                        */

            ////////////////////////////// Switch  SCASE BREAK \\\\\\\\\\\\\\\\\\\\\\\\

            /*
            Console.WriteLine(" day of the week by number ??? ");
            int day = int.Parse(Console.ReadLine());
            switch (day)
            {

                case 1:
                    {
                        Console.WriteLine("monday");
                        break;
                    }

                case 2:
                    {
                        Console.WriteLine("tuesday");

                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("wednesday");
                        break;
                    }

                case 4:
                    {
                        Console.WriteLine("thursday");

                        break;
                    }
                case 5:
                    {
                        Console.WriteLine("friday");
                        break;
                    }

                case 6:
                    {
                        Console.WriteLine("saturday");

                        break;
                    }
                case 7:
                    {
                        Console.WriteLine("sunday");
                        break;
                    }

            }
            */
            /////////////////////////////// LOOOOOPS ( FOR , FOR EACH , while  , do while \\\\\\\\\\\\\\\\\\\\\\\\\\
            ///
            /*
        for (int i = 0;i <= 10; i++)
         {
             Console.WriteLine(i);
         }

         string[] names = {"saeed","aria","peter","amir"};
         foreach (string x in names)
         {
             Console.WriteLine(x);
         }
         /////////// while syntax is : while ( condition ) {} \\\\\\\\\\\\\\\\\\\\\
         int c = 10;
         while(c > 0)
         {
             Console.WriteLine(c);
             c--;

         }
            

            ////////////////// IN do while  do is doing things and while is just condition and called atleast once\\\\\\\\\\\\\
            int z = 5;
            do
            {
                Console.WriteLine(z);
                z--;
            }
            while (z > 0);
          */
            /////////////////////////////////////// ARRAY LIST \\\\\\\\\\\\\\\\\\\\\\\\\\\\

            // ArrayList x = new ArrayList();
            // x.Add(1);
            // x.Add("s");
           // Console.WriteLine(x[0]);
           // Console.WriteLine(x[1]);

           //  string[] names = new string[5]; /////////// you can make empty but you have to give number of elements
            // string[] names2 = new string[] { "saeed", "amir" }; //////// if you dont specify size you have to  elements
            // string[] name3 = { "peter", " aria" };  ///////////// array of 2 
             
            ////// reading an array list \\\\\\\\\\\\\\
            /*
            //1
            for (int i = 0; i < x.Count; i++) {
                Console.WriteLine(x[i]);
                Console.WriteLine(" count number " + x.Count);

            }
            Console.WriteLine("............");
            //2
            foreach(var b in x) {  Console.WriteLine(b); }

            
            Console.WriteLine("............");
            //3
            foreach (string name in names2)
            {

            Console.WriteLine(name);
             Console.WriteLine(names2.Length);
            }

            */
















        }
    }
}