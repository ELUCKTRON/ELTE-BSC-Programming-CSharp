using System.Globalization;

namespace C2test
{
    /* <SAEED FATHALLAH KHANLOOBRISE>, <XXXXXX> This solution was prepared and submitted by the student stated above for the
     * assignment of the 
     * Programming course. I declare that this solution is my own work. I have not copied or used third party solutions.
     * I have not passed my so-lution to my classmates, neither made it public. Students’ regulation of 
     * Eöötvöös Loráánd University (ELTE Regulations Vol. II. 74/C.§) states that as long as a student presents another 
     * student’s work - or at least the significant part of it - as his/her own performance, it will count as a disciplinary
     * fault. The most serious consequence of a disciplinary fault can be dismissal of the student from the University. */



    internal class Program
    {
        struct AgeGroup {
           public int lower;
           public int upper;
        
        
        }

        struct Children {
            public int numberOfGifts;
            public string name;
            public int birthyear;
            public int age;
            public List<string> gifts;
        
        }

        static void Main(string[] args)
        {
            int N = Convert.ToInt32(Console.ReadLine());
            while (N < 1 || N > 10) { N = Convert.ToInt32(Console.ReadLine()); }

            List<AgeGroup> ageGroups = new List<AgeGroup>();
            for (int i = 0; i < N; i++)
            {
                string[] line = Console.ReadLine().Split(";");
                AgeGroup ageGroup = new AgeGroup();
                ageGroup.lower = Convert.ToInt32(line[0]);
                ageGroup.upper = Convert.ToInt32(line[1]);
                ageGroups.Add(ageGroup);
            }

            string[] line2 = Console.ReadLine().Split(";");
            int M = Convert.ToInt32(line2[0]);
            int L = Convert.ToInt32(line2[1]);
            while ( M < 1 || M > 1000 || L < 1 || L > 20) {
                line2 = Console.ReadLine().Split(";");
                 M = Convert.ToInt32(line2[0]);
                 L = Convert.ToInt32(line2[1]);
            }

            List<Children> childrens = new List<Children>();

            for (int i = 0;i < M ; i++)
            {
                string[] childline = Console.ReadLine().Split(";");
                while (childline.Length < 3) { childline = Console.ReadLine().Split(";");  }

                Children child = new Children();
                child.numberOfGifts = Convert.ToInt32(childline[0]);
                child.name = childline[1];
                child.birthyear = Convert.ToInt32(childline[2]);
                child.age = 2023 - child.birthyear;

                bool incorrectgift = false;
                List<string> gifts = new List<string>();
                for (int z = 3; z < childline.Length;z++) {
                    gifts.Add(childline[z]);
                    if (childline[z].Length < 1 || childline[z].Length > 1000 ) { incorrectgift = true; }
                }
                child.gifts = gifts;

                while (child.numberOfGifts < 1 || child.numberOfGifts > 20 || child.name.Length < 1 || child.name.Length > 1000
                    || child.birthyear < 2000 || child.birthyear > 2023 || incorrectgift)
                {

                    childline = Console.ReadLine().Split(";");
                    while (childline.Length < 3) { childline = Console.ReadLine().Split(";"); }
                    child.numberOfGifts = Convert.ToInt32(childline[0]);
                    child.name = childline[1];
                    child.birthyear = Convert.ToInt32(childline[2]);
                    child.age = 2023 - child.birthyear;

                     incorrectgift = false;
                    gifts.Clear();
                    for (int z = 3; z < childline.Length; z++)
                    {
                        gifts.Add(childline[z]);
                        if (childline[z].Length < 1 || childline[z].Length > 1000) { incorrectgift = true; }
                    }
                    child.gifts = gifts;




                }


                childrens.Add(child);

            }

            //1

            string maxName = childrens[0].name;
            int maxAge = childrens[0].age;
            for (int i = 0; i < childrens.Count;i++)
            {
                if ( maxAge < childrens[i].age ) { maxAge = childrens[i].age; maxName = childrens[i].name; }


            }
            Console.WriteLine(maxName);

            //2 

            int counter = 0;
            foreach (Children child in childrens) {

                if (child.age >= 11 & child.age <= 15) { counter++; }
            
            }

            Console.WriteLine(counter);

            //3
            List<Children> groupchildren = new List<Children>();
            for (int i = 0;i < childrens.Count;i++)
            {
                // works also when there is no 2nd age group
                if (ageGroups.Count > 1 && childrens[i].age >= ageGroups[1].lower & childrens[i].age <= ageGroups[1].upper) {

                    groupchildren.Add(childrens[i]);
                }

            }

            List<string> giftsNames = new List<string>();
            int numbergifts = 0;
            foreach (Children child in groupchildren) {
                numbergifts += child.numberOfGifts;

                for (int i = 0; i < child.gifts.Count ; i++) {

                    if (!giftsNames.Contains(child.gifts[i])) { giftsNames.Add(child.gifts[i]);  }
                    
                }
            }

            string giftline = "";
            foreach (string x in giftsNames) {  giftline = giftline + "," + x; }

            Console.WriteLine(giftsNames.Count + giftline);


            /// 4

            string lowestNames = "";

            for (int i = 0; i < ageGroups.Count; i++)
            {

                string low = "-";

                List<Children> uniqs = new List<Children>();
                foreach (Children child in childrens) {

                    if (child.age >= ageGroups[i].lower && child.age <= ageGroups[i].upper && child.numberOfGifts >= L) { uniqs.Add(child);

                     //   if (i == 2) { Console.WriteLine(child.name + "age " + child.age); }// jack is 11 belong to 3rd age groups not empty
                    }
                
                }

                if (uniqs.Count > 0) {

                    int lowestAge = uniqs[0].age;
                    low = uniqs[0].name;
                    foreach (Children x in uniqs)
                    {

                      if (x.age < lowestAge) { lowestAge = x.age; low = x.name; }
                    }

                }

                if (i == 0) { lowestNames = low; }
                else { lowestNames = lowestNames + "," + low; }
                
            }

            Console.WriteLine(lowestNames);

        }




    }
}
