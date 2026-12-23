# 08 - Static and Dynamic Arrays: the Rain Matrix

> Summary of practice class 08 of Programming (C#). Not official material.

One complex task on a **matrix**: daily rain amounts for $N$ weeks, one row per week and 7 columns for the days. Five subtasks, each a known pattern applied to rows, to row sums, or to windows of rows.

## Storing the data
Static two-dimensional array (size known after the first line):
```
int n = int.Parse(Console.ReadLine());
int[,] rain = new int[n, 7];
for (int w = 0; w < n; w++)
{
    string[] p = Console.ReadLine().Split();
    for (int d = 0; d < 7; d++) rain[w, d] = int.Parse(p[d]);
}
```
Alternatives: a jagged array `int[][]`, or a `List` of a struct per week (dynamic size). A struct with seven separate fields `day1..day7` works but prevents looping over the days; an array field `int[] days` keeps loops possible.

> **Rule.** Compute the row sums once into `int[] sum = new int[n]` (sequence calculation per row). Most subtasks only need these sums.

## The subtasks
| Subtask | Pattern | Works on |
|---|---|---|
| a) rain per week | copy (row $\to$ row sum) | rows |
| b) week with the most rain | maximum selection | `sum` |
| c) weeks with rain rising day by day | multiple item selection, $A$ = decision per row | rows |
| d) $N/2$-week period with the fewest rainy days | minimum over sliding windows | count of rainy days per week |
| e) longest run of weeks with at most 10 mm | longest run of consecutive $A$ | `sum` |

### c) Increasing within a week
$A(w)$: $\forall d \in [1..6]: rain[w,d-1] < rain[w,d]$. Code it as a decision that looks for a counterexample:
```
int d = 1;
while (d < 7 && rain[w, d - 1] < rain[w, d]) d++;
bool rising = d == 7;
```
Collect the matching week numbers (1-based for output) and print their count first.

### d) Sliding window
Let `wet[w]` = number of days in week $w$ with rain $> 0$ (counting per row). For every start $s = 0..N - N/2$, the window total is $\sum_{w=s}^{s+N/2-1} wet[w]$. Take the minimum over all $s$; with `<` the smallest start index wins ties.

> **Tip.** Instead of re-adding each window, update it: `total = total - wet[s - 1] + wet[s + N/2 - 1]`. This is a program transformation from $O(N^2)$ to $O(N)$.

### e) Longest run
Walk the weeks once with a current run length and the best run found so far:
```
int len = 0, best = 0, bestEnd = -1;
for (int w = 0; w < n; w++)
{
    len = sum[w] <= 10 ? len + 1 : 0;
    if (len > best) { best = len; bestEnd = w; }
}
```
The run is weeks `bestEnd - best + 1 .. bestEnd` (add 1 for 1-based output); if `best == 0` print `0`.

> **Example (made-up data).** Weekly sums `{4, 30, 8, 2, 10, 25}`: the runs of $\le 10$ are week 1 alone and weeks 3-5, so the answer is `3 5`. The week with the most rain (b) is week 2.

## Common mistakes
> **Mistake.** In c), skipping one comparison when writing seven fields by hand (e.g. leaving out day 2 vs day 3). A loop over the days cannot forget a pair.

> **Mistake.** In d), searching only the first $N/2$ weeks for the smallest *weekly sum*. The task wants every window of length $N/2$, and it counts rainy *days*, not millimetres.

> **Mistake.** In e), printing the first and last week that satisfy the condition anywhere in the data. That is not a run: weeks in between may break it. Track consecutive weeks.

> **Pitfall.** Maximum selection starting from 0 works for rain (never negative), but starting from the first element is always safe. Also print 1-based indices.

> **Pitfall.** Accessing `list[0]` when the list may be empty (no week qualifies) throws; handle the "none" case before printing.

## In one minute
- Matrix `int[n, 7]`, row sums first.
- a) copy to sums, b) maximum, c) selection of rows whose decision "strictly rising" holds.
- d) minimum over all windows of length $N/2$ of rainy-day counts; slide the window.
- e) longest run: current length, best length, best end.
- Loop over days instead of naming seven fields; print 1-based indices.
