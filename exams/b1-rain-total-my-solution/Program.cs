namespace b1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          //  Console.WriteLine("Please Enter Number Of Days from 1 to 100 : ");
            int N = Convert.ToInt32(Console.ReadLine());// count of days

            while (N < 1 || N > 100)
            {
             //   Console.WriteLine("Please Enter Number Of Days (from 1 to 100) :  ");
                N = Convert.ToInt32(Console.ReadLine());
            }
             int[] M = new int[N]; // daily measurement data

             for (int i = 0; i < N; i++)
                {
              //  Console.WriteLine($"Please Enter Day {i + 1} measurement ");
                M[i] = Convert.ToInt32(Console.ReadLine());
                while (M[i] < 0 || M[i] > 1000 )
                {
                  //  Console.WriteLine($"Please Enter Day {i + 1} measurement between 0 and 1000 mm ");
                    M[i] = Convert.ToInt32(Console.ReadLine());
                }
                }
            int total = 0; // total amount of rain

            for (int i = 0;i < N; i++)
            {

                total = total + M[i];

            }
            Console.WriteLine(total);
        }
    }
}