using System.Xml.Linq;

namespace reqAgancy
{
    internal class Program
    {

        public struct Person
        {
            public int salary;
            public int month;
            public string name;
            public int sumSalary;

            public Person()
            {
                this.salary = 0;
                this.month = 0;
                this.name = "";
                this.sumSalary = 0;
            }
            public Person(int salary, int month, string name, int sumSalary)
            {
                this.salary = salary;
                this.month = month;
                this.name = name;
                this.sumSalary = sumSalary;
            }
        }


        static void Main(string[] args)
        {

            string[] fline = Console.ReadLine().Split();
            int N = Convert.ToInt32(fline[0]);
            int C = Convert.ToInt32(fline[1]);
            while (1 > N || N > 50 || C < 1 || C > 10)
            {

                N = Convert.ToInt32(Console.ReadLine());
            }

            List<Person> list = new List<Person>();
            for (int i = 0; i < N; i++)
            {

                string[] line = Console.ReadLine().Split();



                while (Convert.ToInt32(line[0]) < 1 || Convert.ToInt32(line[0]) > 10 || Convert.ToInt32(line[1]) < 1 || line[2].Length == 0)
                {



                    line = Console.ReadLine().Split();

                }

                Person person = new Person();

                person.salary = Convert.ToInt32(line[0]);

                person.month = Convert.ToInt32(line[1]);
                person.name = line[2]; // the name without the space in front
                for (int j = 3; j < line.Length; j++)
                {
                    person.name = person.name + " " + line[j];
                }
                person.sumSalary = person.salary * person.month * 100000; // the unit is hundred-thousand

                list.Add(person);

            }




            List<Person> uniqPeople = new List<Person>();
            for (int i = 0; i < list.Count; i++)
            {
                if (uniqPeople.Count == 0)
                    uniqPeople.Add(list[i]);
                else
                {
                    int j = 0;
                    while (j < uniqPeople.Count && uniqPeople[j].name != list[i].name) j++;

                    if (j == uniqPeople.Count)
                        uniqPeople.Add(list[i]);
                    else
                        uniqPeople[j] = new Person(uniqPeople[j].salary + list[i].salary, uniqPeople[j].month + list[i].month, list[i].name, uniqPeople[j].sumSalary + list[i].sumSalary);
                }
            }

            /*foreach (Person x in list)
            {
                Console.WriteLine(x.name);

            }*/

            /* foreach (Person p in uniqPeople)
             {
                 Console.WriteLine (p.name+" "+p.salary);

             }
            */

            ////////////////// q1
            int maxsal1 = list[0].salary;
            string maxname1 = list[0].name;
            foreach (Person x in list)
            {

                if (x.salary > maxsal1)
                {

                    maxsal1 = x.salary;
                    maxname1 = x.name;

                }
            }

                Console.WriteLine("#");
                Console.WriteLine(maxname1);
                Console.WriteLine("#");

                ////////////////// q2

                Console.WriteLine(uniqPeople.Count);
                foreach (Person person in uniqPeople)
                {

                    
                    Console.WriteLine(person.name+" "+person.sumSalary);

                }
            //q3
            // every job must pay more than the one before
            string monName = "NONE";

            foreach (Person z in uniqPeople) {

                int jobs = 0;
                int lastSalary = 0;
                bool growing = true;
                foreach (Person person in list)
                {
                    if (z.name == person.name)
                    {
                        if (person.salary <= lastSalary) { growing = false; }
                        lastSalary = person.salary;
                        jobs++;
                    }
                }
                if (growing && jobs > 1) { monName = z.name; break; }
            }

            Console.WriteLine("#");
            Console.WriteLine(monName);
            Console.WriteLine("#");
            /////// q4
            string[] m = new string[list.Count];
            int count = 0;
            string names = "";
            foreach (Person z in list)
            {
                
                if (z.salary > C) // the limit is C from the first line
                {
                    
                    if (!m.Contains(z.name)) {
                        m[count] = z.name;
                        names += z.name +"\n";
                        count++;
                        
                    }
                    
                
                }


            }

            Console.WriteLine(count);
            Console.WriteLine(names);
            
        }
        }
    }
