# 05 - Records and Structs: Counting by Birth Season

> Summary of the practice class 05 of Programming (C#). Not official material.

## What the exercise asks
Each graduate is one record: birth date (year, month, day), first year of study and year of graduation. Read N such records and print four numbers: how many people were born in spring, summer, autumn and winter.

Only the month matters for the answer. The other fields are read because they are part of the input line, and because the exercise wants you to think in records instead of in loose variables.

## Model the data first
> **Definition.** A record (in C# a `struct`) groups values that belong to one thing under one name. Its parts are called fields and are reached with a dot, for example `date.Month`.

```
struct Birthdate
{
    public int Year, Month, Day;
    public Birthdate(int y, int m, int d) { Year = y; Month = m; Day = d; }
}
```

> **Note.** A constructor makes sure that every field gets a value at the moment the record is made. A struct is copied when it is assigned, so changing the copy leaves the original as it was.

## Which pattern solves it
This is four countings at once. Instead of four counters, use one array of length 4 and let a function turn the month into an index.

> **Method (count into an array).** 1. Set `count[0..3]` to 0. 2. For each record compute `s = Season(month)`. 3. Add 1 to `count[s]`. 4. Print the array.

| Month | Season | Index |
|---|---|---|
| 3 to 5 | spring | 0 |
| 6 to 8 | summer | 1 |
| 9 to 11 | autumn | 2 |
| 12, 1, 2 | winter | 3 |

Winter goes over the end of the year, so it is easiest to handle it in the last `else` branch.

> **Example.** Months 4, 12, 7, 1, 5 give the indexes 0, 3, 1, 3, 0, so the output is `2 1 0 2`.

## Reading a number safely
The number of people must lie between 1 and 100. Put the check into its own function with the two limits as parameters, so the same function can be used for every bounded number.

```
static int ReadBetween(int low, int high)
{
    int v;
    while (!int.TryParse(Console.ReadLine(), out v) || v < low || v > high)
        Console.WriteLine($"Give a whole number from {low} to {high}");
    return v;
}
```

> **Mistake.** `Convert.ToInt32` stops the program with an exception when the input is not a number. `int.TryParse` returns `false` instead, so the loop can ask again.

## Methods
- Record: collect the fields of one item in a `struct`.
- Function: turn a month into an index and hide the limits in one place.
- Counting into an array: one pass over the data for several counters.
- Input check: repeat the question until the value is in the range.
