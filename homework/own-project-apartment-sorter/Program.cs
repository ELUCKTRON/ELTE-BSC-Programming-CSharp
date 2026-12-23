using System.Transactions;
using static System.Net.WebRequestMethods;

namespace rentalSorter
{
    internal class Program
    {
        struct Apartment {
           public string address;
            public string closness;
            public int euro;
            public int room;
            public int metr;
            public string modern;
        
        }

        static void Main(string[] args)
        {
            int N = 0;
            string x = Console.ReadLine();
            while (!x.Equals(""))
            {
                x = Console.ReadLine();
                N++;

            }

            Console.WriteLine("Now give me : ");
           // int N = Convert.ToInt32(Console.ReadLine()) / 2;

            List<Apartment> close = new List<Apartment>();
            List<Apartment> moderate = new List<Apartment>();
            List<Apartment> far = new List<Apartment>();

            for (int i = 0; i < N/2 ; i++) { 

              
              Apartment apartment = new Apartment();
                apartment.address = "https://ingatlan.com/xi-ker/kiado+lakas/tegla-lakas/" + Console.ReadLine().Split("#")[1].Split()[0];
                string[] line = Console.ReadLine().Split();
                apartment.closness = line[0];
                apartment.euro = ( int.Parse(line[1]) * 1000 ) / 383 ;
                apartment.room = int.Parse(line[2]);
                apartment.metr = int.Parse(line[3]);  
                apartment.modern = line[4];

                if (apartment.closness == "Y") { close.Add(apartment); }
                if (apartment.closness == "M") { moderate.Add(apartment); }
                if (apartment.closness == "N") { far.Add(apartment); }

            }
            // list3.Sort((x, y) => x.idfactory.CompareTo(y.idfactory));

            close.Sort((x, y) => x.euro.CompareTo(y.euro));
            moderate.Sort((x, y) => x.euro.CompareTo(y.euro));
            far.Sort((x, y) => x.euro.CompareTo(y.euro));


            Console.WriteLine($"-------------------------TOTAL NUMBER OF APARTMENTS IS {N/2}--------------------------------- ");
            Console.WriteLine("-----------------------------These are THE CLOSEST to UNI ------------------------------------");
            for (int i = 0 ; i < close.Count; i++ ) { 
            
            Console.WriteLine($"{i+1}- webpage : {close[i].address}\n" +
                $"Price : {close[i].euro} EURO , Meter : {close[i].metr} , Room : {close[i].room} , Modern : {close[i].modern}");
            }

            Console.WriteLine("-----------------------------These are Moderatly Close to UNI ------------------------------------");
            for (int i = 0; i < moderate.Count; i++)
            {

                Console.WriteLine($"{i + 1}- webpage : {moderate[i].address}\n" +
                    $"Price : {moderate[i].euro} EURO , Meter : {moderate[i].metr} , Room : {moderate[i].room} , Modern : {moderate[i].modern}");
            }

            Console.WriteLine("-----------------------------These are Far to UNI ------------------------------------");
            for (int i = 0; i < far.Count; i++)
            {

                Console.WriteLine($"{i + 1}- webpage : {far[i].address}\n" +
                    $"Price : {far[i].euro} EURO , Meter : {far[i].metr} , Room : {far[i].room} , Modern : {far[i].modern}");
            }


        }
    }
}
