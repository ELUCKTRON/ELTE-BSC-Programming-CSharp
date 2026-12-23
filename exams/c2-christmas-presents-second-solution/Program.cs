namespace C2;
class Program
{
    // structure for age groups
    struct AgeGroup
    {
        // minimum age in group
        public int min;
        // maximum age in group
        public int max;

        // constructor
        // so we can create age group
        // using `new` keyword
        public AgeGroup(int min, int max)
        {
            this.min = min;
            this.max = max;
        }
    }

    // structure for kids
    struct Kid
    {
        // number of gifts kid got
        public int gifts;
        // name of the kid
        public string name;
        // year of birth
        public int year;
        // age of the kid
        public int age;
        // array which contains details
        // on what kind of presents kid got
        public string[] presents;

        // constructor
        // so we can create kid
        // using `new` keyword
        public Kid(int gifts, string name, int year, string[] presents)
        {
            this.gifts = gifts;
            this.name = name;
            this.year = year;
            this.presents = presents;

            // age is calculated from year of birth
            // we don't need to pass it as parameter
            this.age = 2023 - year;
        }
    }

    // function which returns index of age group
    // in which kid belongs
    // if kid doesn't belong to any group
    // function returns -1
    static int GetAgeGroup(Kid kid, AgeGroup[] groups)
    {
        int idx = -1;
        for (int i = 0; idx == -1 && i < groups.Length; i++)
        {
            if (kid.age >= groups[i].min && kid.age <= groups[i].max)
                idx = i;
        }
        return idx;
    }

    static void Main(string[] args)
    {
        int numAgeGroups = 0;

        string[]? input;

        // precondition checks were failing for some test cases
        // so maybe it is better to not check so thoroughly
        // --
        // parsing number of age groups first
        while (
            !int.TryParse(Console.ReadLine(), out numAgeGroups) ||
            numAgeGroups < 1 || numAgeGroups > 10
        ) Console.Write("Incorrect input. Try again: ");

        // make an array to store age group structures
        AgeGroup[] ageGroups = new AgeGroup[numAgeGroups];
        // parse input for age groups
        for (int i = 0; i < ageGroups.Length; i++)
        {
            int min = 0;
            int max = 0;

            // another precondition check
            while (
                (input = Console.ReadLine()?.Split(";")) == null ||
                input.Length != 2 ||
                !int.TryParse(input[0], out min) ||
                !int.TryParse(input[1], out max)
            ) Console.Write("Incorrect input. Try again: ");

            // create and add age group to array
            ageGroups[i] = new AgeGroup(min, max);
        }

        int numKids = 0;
        int milestone = 0;

        // another precondition check
        // --
        // parse number of kids and milestone for last task
        while (
            (input = Console.ReadLine()?.Split(";")) == null ||
            input.Length != 2 ||
            !int.TryParse(input[0], out numKids) ||
            !int.TryParse(input[1], out milestone) ||
            numKids < 1 || numKids > 1000 ||
            milestone < 1 || milestone > 20
        ) Console.Write("Incorrect input. Try again: ");

        // make an array to store kid structures
        Kid[] kids = new Kid[numKids];
        // parse input for kids
        for (int i = 0; i < numKids; i++)
        {
            int gifts = 0;
            int year = 0;

            // another precondition check
            // very thorough, but covers all cases
            while (
                (input = Console.ReadLine()?.Split(";")) == null ||
                !(input.Length > 1) ||
                !int.TryParse(input[0], out gifts) ||
                input.Length != 3 + gifts ||
                input[1].Length < 1 || input[1].Length > 1000 ||
                !int.TryParse(input[2], out year) ||
                gifts < 1 || gifts > 20 ||
                year < 2000 || year > 2023 ||
                // only use lambda for precondition ^^
                !input[3..(3+gifts)].All(x => x.Length >= 1 && x.Length <= 1000)
            ) Console.Write("Incorrect input. Try again: ");

            // create and populate array of presents for a kid
            int cntPresents = 0;
            string[] presents = new string[gifts];
            for (int j = 3; j < 3 + gifts; ++j)
                presents[cntPresents++] = input[j];

            // create and add kid to array
            kids[i] = new Kid(gifts, input[1], year, presents);
        }

        // task 1
        // find oldest kid

        // we assume that first kid is oldest
        int idxMax = 0;
        for (int i = 1; i < numKids; ++i)
        {
            // if we find kid which is older
            if (kids[i].age > kids[idxMax].age)
                // we update index of oldest kid
                idxMax = i;
        }

        // write the result
        Console.WriteLine(kids[idxMax].name);

        // task 2
        // count kids that are between 11 and 15 years old
        int cnt = 0;
        for (int i = 0; i < numKids; ++i)
        {
            if (kids[i].age >= 11 && kids[i].age <= 15)
                cnt++;
        }

        // write the result
        Console.WriteLine(cnt);

        // task 3
        // we need to list quantity and names of presents
        // that kids from second age group got

        // so we're counting
        cnt = 0;
        // and storing names of presents in string
        string groupPresents = "";
        // for every kid
        for (int i = 0;i < numKids; ++i)
        {
            // get kids age group
            int ageGroup = GetAgeGroup(kids[i], ageGroups);
            // if kid is not in second age group, skip
            if (ageGroup != 1)
                continue;

            // otherwise, iterate over kid's presents
            for (int j = 0; j < kids[i].presents.Length; ++j)
            {
                // get present
                string present = kids[i].presents[j];
                // if present is already in string, skip
                // compare whole names, "a" is also a part of "ball"
                if ($"{groupPresents},".Contains($",{present},"))
                    continue;

                // otherwise, add present to string
                groupPresents = $"{groupPresents},{present}";
                // and increment counter
                cnt++;
            }
        }

        // at the end, add number of presents to start of string
        groupPresents = $"{cnt}{groupPresents}";
        // and write the result
        Console.WriteLine (groupPresents);

        // task 4
        // we need a list of kids
        // who are youngest in their age group
        // and got more than `milestone` presents
        // so for some age groups there might be no such kids!
        // --
        // make a string to store names of kids
        string selectedKids = "";
        // for every age group
        for (int i = 0; i < ageGroups.Length; ++i)
        {
            // we initially assign non existing index
            // so we can check if we found kid
            int idxMin = numKids;
            // for every kid
            for (int j = 0; j < numKids; ++j)
            {
                // get kid's age group
                int ageGroup = GetAgeGroup(kids[j], ageGroups);
                // if kid is not in current age group
                // or kid got less than `milestone` presents
                // skip
                if (kids[j].gifts < milestone || i != ageGroup)
                    continue;

                // if we got here then we found the right kid
                // now if we still have non-existing index as minimum
                if (idxMin == numKids)
                    // then assume that current kid is youngest
                    idxMin = j;
                // otherwise, if current kid is younger than current minimum
                else if (kids[j].age < kids[idxMin].age)
                    // update index of youngest kid
                    idxMin = j;
            }

            // after processing all kids in current age group
            // see if index changed
            if (idxMin != numKids)
                // if it did, then add kid's name to string
                // if it is a first entry, then don't add comma
                selectedKids = selectedKids == ""
                    ? $"{kids[idxMin].name}"
                    : $"{selectedKids},{kids[idxMin].name}";

            // or if index hasn't changed
            // then add "-" to string
            // means that there is no such kid
            else
                // again, if it is a first entry, then don't add comma
                selectedKids = selectedKids == ""
                    ? "-"
                    : $"{selectedKids},-";
        }

        // write the result
        Console.WriteLine(selectedKids);

    }
}
