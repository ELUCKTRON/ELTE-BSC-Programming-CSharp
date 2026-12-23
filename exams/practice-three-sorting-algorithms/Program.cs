using System.Collections.Immutable;

namespace sorting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] numbers= {1,5,8,67,2,6,9,10};

            //simple exchange sorting

            /*    for (int i = 0; i < numbers.Length; i++) {

                    for (int j = 0; j < numbers.Length; j++) {

                        if (numbers[i] < numbers[j]) {

                            int temp = numbers[i];
                            numbers[i] = numbers[j];
                            numbers[j] = temp;
                        }

                    }

                }
               foreach (int i in numbers) { Console.WriteLine(i); }*/

            // selection sorting 

            /*         for (int i = 0;i < numbers.Length; i++)
                     {
                         int minI = i;
                         for (int j = i;j < numbers.Length; j++)
                         {
                             if (numbers[minI] > numbers[j]) {

                             minI = j;

                             }

                         }
                         int temp = numbers[i];
                         numbers[i] = numbers[minI];
                         numbers[minI] = temp;

                     }

                     foreach (int i in numbers) { Console.WriteLine(i); }*/
          
            // Bubble sort
            /*for (int i = numbers.Length -1 ; i >= 0 ; i--)
            {
                for (int j = 0; j < i ; j++)
                {
                    if (numbers[j] > numbers[j+1]) {
                        int temp = numbers[j];
                        numbers[j] = numbers[j+1];
                        numbers[j+1] = temp;
                    }

                }

            }
            foreach (int i in numbers) { Console.WriteLine(i); }*/

            ///


        }
    }
}