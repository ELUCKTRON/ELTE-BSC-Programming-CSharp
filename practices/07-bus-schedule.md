# 07 - Bus Schedule: Patterns on Input Data

> Summary of practice class 07 of Programming (C#). Not official material.

A practice class in judge-style tasks: read a count and $N$ data lines from standard input, answer with a fixed output format. The main task was a bus timetable; warm-up tasks used counting, sequence calculation and maximum selection on simple input.

## Reading judge-style input
> **Method.** 1) Read the first line and parse the count(s). 2) Read exactly $N$ lines; `Split()` each one and parse the fields. 3) Store them in an array or `List` of a `struct`. 4) Apply the pattern. 5) Print exactly what the format asks, nothing more.

```
string[] first = Console.ReadLine().Split();
int n = int.Parse(first[0]);
int limit = int.Parse(first[1]);
```

Two numbers on one line must be split; reading them with two `ReadLine()` calls fails on the judge.

## Warm-up tasks
| Task | Pattern | Core |
|---|---|---|
| days with wind above 100 | counting | `if (w[i] > 100) cnt++;` |
| sum of cubes of $N$ lengths | sequence calculation | `s += l[i] * l[i] * l[i];` |
| population of the farthest town | maximum selection | best index by distance, print its population |

> **Example.** Lengths `2, 3, 1` give $8 + 27 + 1 = 36$. Integer multiplication is safer than `Math.Pow`, which works with `double` and needs a cast back.

For the maximum, store the *index* of the best element; then any other field of that record can be printed. Starting the maximum at 0 only works because distances are positive; starting from element 0 always works.

## The bus schedule task
Each input line holds a town name, an arrival time and a departure time, in minutes after midnight. A missing arrival is marked with `-1` (the bus starts there), a missing departure with `9999` (the bus ends there). Lines are ordered by departure. Question: does any bus **start** its route in a given town?

> **Definition (the property).** $A(line)$ = town is the target town **and** arrival is $-1$. The answer is the **decision** pattern: $\exists i: A(line_i)$.

```
struct Stop { public string town; public int arr; public int dep; }

int i = 0;
while (i < n && !(stops[i].town == target && stops[i].arr == -1)) i++;
Console.WriteLine(i < n ? "YES" : "NO");
```

> **Example (made-up data).** Lines `Alpha -1 400`, `Beta 450 455`, `Gamma -1 470`, `Gamma 520 9999`. For target `Gamma` the third line has arrival $-1$, so the answer is `YES`; for `Beta` it is `NO`, since the bus only passes through.

### Why decision and not counting
Counting all matching lines and testing `cnt > 0` gives the same answer but always reads to the end. The decision loop stops at the first hit, and its output (`YES`/`NO`) is exactly what is asked.

## Common mistakes
> **Mistake.** Filtering lines on a condition that the task does not state (e.g. dropping lines whose arrival is larger than a day). The special values `-1` and `9999` are part of the data, not errors.

> **Mistake.** Using `&` instead of `&&`. Both work on `bool`, but `&` always evaluates both sides; with conditions like `i < n && a[i] ...` only `&&` prevents the out-of-range access.

> **Mistake.** Validation loops that read a new line but test an old variable (`while (c.D < 1) x = ReadLine().Split();`) never end. Either re-parse inside the loop or, for judge tasks, trust the stated limits.

> **Pitfall.** Wrong output words or extra text: the judge compares the output exactly. Print only `YES` or `NO`.

## In one minute
- Judge tasks: parse the first line, read $N$ lines, `Split()` and parse each, store in a struct list.
- Counting, sequence calculation and maximum selection cover the warm-ups.
- "Does a bus start in town T?" = decision with $A$ = (town is T and arrival is $-1$).
- Stop at the first hit; use `&&`; print exactly the required output.
