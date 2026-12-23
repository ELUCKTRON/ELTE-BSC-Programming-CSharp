# 02 - Loops in C#

> Summary of practice class 02 of Programming (C#). Not official material.

A loop repeats a piece of code. The class compares `while`, `do while` and `for`, and then puts loops inside loops to print tables and shapes.

## Which loop?
| Loop | Condition is tested | Use it when |
|---|---|---|
| `while` | before each round | the number of rounds is not known, maybe zero |
| `do while` | after each round | the body must run at least once |
| `for` | before each round | the number of rounds is known |
| `foreach` | - | every element of an array is needed, without its index |

> **Rule.** `while` can run zero times, `do while` always runs at least once.

```
int x = 4;
while (x < 2) Console.WriteLine(x);           // prints nothing
do { Console.WriteLine(x); } while (x < 2);   // prints 4 once
```

## while and do while
> **Example (read until a negative number).** The number must be read before it can be tested, so `do while` fits:

```
int x;
do
{
    x = Convert.ToInt32(Console.ReadLine());
} while (x >= 0);
```

> **Mistake.** Wrong last value: `int n = 2; while (n < 18) Console.WriteLine(n++);` stops at 17. To print 2 to 18 including 18, write `n <= 18`.

## Changing a variable
`x += 5` means `x = x + 5`; the same works with `-=`, `*=`, `/=` and `%=`.

> **Rule.** `n++` gives the old value and then adds 1. `++n` adds 1 first and gives the new value.

> **Example.** What does this print?

```
int a = 1, b = 6;
while (a++ < b--) Console.WriteLine($"{a} {b}");
```
The test uses the old values, the print sees the new ones: `2 5`, `3 4`, `4 3`. The third test was $3 < 4$, still true. The fourth test, $4 < 3$, is false and the loop ends.

## The for loop
```
for (int i = 0; i < n; i++) { /* n rounds: i = 0 .. n-1 */ }
```

> **Definition (order of the parts).** 1) The start part runs once. 2) The condition is tested. 3) If it is true, the body runs. 4) The step runs, then back to 2.

- Every `for` can be written as a `while`: start before the loop, step at the end of the body.
- The step can be anything: `for (int i = 100; i <= 1000; i += 50)` gives 100, 150, ..., 1000. That is $(1000 - 100) / 50 + 1 = 19$ rounds.
- If the condition is false at the start, the body never runs. `for (;;)` has no condition and runs forever, unless a `break` stops it.

## Maximum of numbers from the user
```
int max = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i < 20; i++)
{
    int v = Convert.ToInt32(Console.ReadLine());
    if (v > max) max = v;
}
```
The first number is the first maximum, so 19 more rounds are enough for 20 numbers. No array is needed.

## Nested loops
The inner loop runs completely for each round of the outer loop: outer = rows, inner = columns, `WriteLine()` after each row.

```
for (int i = 1; i <= 10; i++)
{
    for (int j = 1; j <= 10; j++) Console.Write($"{i * j,4}");
    Console.WriteLine();
}
```
This is the multiplication table. `{value,4}` prints the value in a field 4 characters wide, so the columns line up.

> **Method (shapes).** 1) Count the rows: outer loop. 2) Write how many characters row $i$ has as a formula of $i$: limit of the inner loop. 3) Decide which character is at place $j$, often with `j % 2`.

> **Example (shrinking rows of two characters).** With $n$ rows, row $i$ (from 0) has $n - i$ characters:

```
int n = 4;
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n - i; j++) Console.Write(j % 2 == 0 ? "+" : "-");
    Console.WriteLine();
}
```
Output: `+-+-`, `+-+`, `+-`, `+`.

## Common mistakes
> **Mistake.** The variable in the condition never changes, for example a missing `i++` in a `while`. The loop never ends.

> **Mistake.** A semicolon after the head, as in `for (int i = 0; i < 5; i++);`. The loop repeats an empty statement and the block below runs only once.

> **Pitfall.** One round too many or too few. Test the first and the last value by hand: `i < n` from 0 and `i <= n` from 1 both give $n$ rounds.

## Methods
- Unknown number of rounds: `while`; at least one round: `do while`; known number: `for`.
- Input until a stop value: `do while` with the stop value in the condition.
- Maximum: start with the first value, compare the others.
- Tables and shapes: nested loops, with the inner limit as a formula of the row.
- What does it print? Write a table with one line per round and note the old and new values of `++` and `--`.
