# 08 - Static and Dynamic Arrays, Sets, Matrices

> Summary of lecture 08 of Programming (C#). Not official material.

## Static vs dynamic arrays
> **Definition.** A *static* array has a size fixed for the whole run: either a maximum $MaxN$ reserved in advance, or a size $N$ read before allocation. A *dynamic* array can grow or shrink while the program runs. The specification notation $`X[1..] \in \mathbb{S}^*`$ with $length(X)$ already describes a dynamic sequence.

In C# the dynamic array is `List<T>`. A new list has length 0, so there is no element to index yet; elements are appended with `Add`, and `Count` gives the current length.

```csharp
var picked = new List<int>();
for (int i = 0; i < x.Length; i++)
    if (x[i] % 2 == 0) picked.Add(i);   // no counter or size guess needed
for (int k = 0; k < picked.Count; k++)
    Console.WriteLine(picked[k]);
```

> **Pitfall.** `picked[0] = 5;` on an empty list throws an exception; indexing only works for positions that already exist.

Multiple item selection becomes simpler with a list: no worst-case allocation, and `Count` replaces the separate counter.

## Sequence to set
Intersection and union assume their inputs are sets (no repeats). Raw data, e.g. the products in a list of purchases, may contain repeats, so we first make a set.

> **Method.** Multiple item selection over the input, where an item is kept only if it is *not yet* in the output collected so far. The "not yet in" test is a decision over the output.

```
cnt := 0
Loop from i = 1 to n
  j := 1
  Loop while j <= cnt and In[i] <> P[j]
    j := j + 1
  If j > cnt then cnt := cnt + 1; P[cnt] := In[i]
```

> **Example.** Purchases (milk, bread, milk, eggs, bread) give the set (milk, bread, eggs).

## Sequence to multiset
Now we also want how often each value occurs: values $P[1..cnt]$ and counts $C[1..cnt]$.

> **Method.** Same search in the output. If not found, append the value with count 1; if found at position $j$, increase $C[j]$. Selection, decision and counting in one loop.

A cleaner representation is one array of records $(p, c)$, so value and count stay together:

```csharp
struct Item { public string p; public int c; }
var bag = new List<Item>();
foreach (var s in purchases) {
    int j = 0;
    while (j < bag.Count && bag[j].p != s) j++;
    if (j == bag.Count) bag.Add(new Item { p = s, c = 1 });
    else { var it = bag[j]; it.c++; bag[j] = it; }   // struct: copy, change, write back
}
```

> **Example.** The purchases above give (milk, 2), (bread, 2), (eggs, 1).

> **Mistake.** `bag[j].c++` does not compile for a list of structs, because the indexer returns a copy; read, modify, write back (or use a class).

## Matrices
> **Definition.** A *matrix* is a finite sequence of elements of one type addressed with two indices: $S[i, j]$, $i \in 1..rows$, $j \in 1..cols$. In specifications $X[1..n, 1..m] \in \mathbb{S}^{n \times m}$; in C# `int[,] x = new int[n, m];`, both indices from 0.

Typical examples: a chess board ($8 \times 8$ cells, each a piece code), temperatures of $M$ places over $N$ days.

> **Example (chess pieces).** Encode pawn 1 ... king 6, white positive, black negative, empty 0. Then black pieces $= \sum_{i=1}^{8}\sum_{j=1}^{8} [Pos[i,j] < 0]$ and white pieces $= \sum\sum [Pos[i,j] > 0]$: counting with two nested loops.

### Patterns on matrices
> **Rule.** Patterns that visit every element (sum, counting, copy, maximum) become two nested for loops: $s = \sum_{i=1}^{n}\sum_{j=1}^{m} X[i,j]$.

Patterns that may stop early (decision, search, selection) need an explicit walk order, typically row by row, left to right. Either keep two indices and advance $j$, wrapping to the next row, or run a decision on rows whose inner step is a decision on columns:

```math
Exists = \exists i\,(1 \le i \le n)\ \exists j\,(1 \le j \le m): A(X[i,j])
```

```
i := 1; found := false
Loop while i <= n and not found
  j := 1
  Loop while j <= m and not A(X[i,j])
    j := j + 1
  found := (j <= m)
  i := i + 1
```

### Mapping questions to patterns
With $T[place, day]$ temperatures:

| Question | Pattern |
|---|---|
| overall average | sum over the whole matrix, divide |
| average per place | sum of each row (copy of summations) |
| place with the highest average | maximum selection over row sums |
| was there a day without frost anywhere? | decision |
| last place with average above $K$ | search, backwards |
| first place that never froze | search whose property is a decision "all days above 0" |

## In one minute
- Static arrays have fixed size; `List<T>` grows with `Add` and reports `Count`.
- An empty list has no elements to index.
- Sequence to set: keep an item only if it is not already in the output.
- Sequence to multiset: same, plus a counter per distinct value (best as records).
- A matrix is indexed by row and column; full-scan patterns become nested loops.
- Early-stopping patterns on matrices need a chosen walk order and nested conditional loops.
- Row-wise questions combine an outer pattern with an inner one per row.
