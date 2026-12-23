# 09 - Generalized Patterns of Algorithms and Sorting

> Summary of lecture 09 of Programming (C#). Not official material.

## Patterns on an interval
So far patterns ran over an array $X[1..n]$. The generalised form runs over an integer interval $[b, e]$ and a function $F: \mathbb{Z} \to \mathbb{S}$ that gives "the $i$-th element". The original is the special case $b = 1$, $e = n$, $F(i) = X[i]$.

Why: the property may involve several elements (is $X[i] > X[i-1]$?), the range may not start at 1, and each pattern becomes one reusable function with parameters instead of a rewritten program.

> **Rule.** Write the pattern once as a function of $(b, e)$; to solve a task, substitute the formula for $F(i)$ (and $A$) and call it with the right bounds.

## Sequence calculation and conditional sum
$$Sum = \sum_{i=b}^{e} F(i) \qquad CondSum = \sum_{i=b,\ A(i)}^{e} F(i)$$

```
Sum(b, e):  s := F0
            Loop from i = b to e:  s := f(s, F(i))
            return s
```

> **Example.** $\sum_{i=2}^{10} X[i]\cdot X[i-1]$: $F(i) = X[i]\cdot X[i-1]$, call `Sum(2, 10)`. The property or the term may look at neighbours, which an element-wise pattern cannot express.

> **Example (local maxima).** Sum of the values strictly bigger than both neighbours: $A(i) = X[i-1] < X[i] \wedge X[i] > X[i+1]$, call `CondSum(2, n-1)` so that both neighbours exist.

## Counting
$$Cnt = \sum_{i=b,\ A(F(i))}^{e} 1 \quad\text{or, with an index-based property,}\quad Cnt = \sum_{i=b,\ A(i)}^{e} 1$$

> **Example.** Number of descents ($X[i] > X[i+1]$): `Count(1, n-1)` with $A(i) = X[i] > X[i+1]$.

## Maximum selection
Pre: $b \le e$. Post: $b \le MaxInd \le e$, $MaxVal = F(MaxInd)$, $\forall i \in [b,e]: F(i) \le MaxVal$.

```
MaxInd := b; MaxVal := F(b)
Loop from i = b+1 to e
  y := F(i)                     -- compute F only once per i
  If y > MaxVal then MaxInd := i; MaxVal := y
```

- If only one of index/value is needed, return that. If both, return one and give the other as an *output parameter* (or both as output parameters).
- The comparison can be a parameter too: passing a relation $\prec$ turns the same function into "earliest birthday" with $\prec$ on $(month, day)$ records.

### Conditional maximum
Largest $F(i)$ among indices with $A$; may not exist. Start from $MaxVal := -\infty$, update when `A(i) and F(i) > MaxVal`, finally $exists := (MaxVal \ne -\infty)$.

> **Tip.** Callers usually write `if (CondMax(...))`, so return `exists` as the function value and give index and value as output parameters.

## Selection and search
Selection (Pre: some $i \in [b,e]$ has $A$): `i := b; while not A(i): i := i+1`.

Search (no guarantee):
```
i := b
Loop while i <= e and not A(F(i))
  i := i + 1
exists := (i <= e)        -- if true, Ind := i, Val := F(i)
```

Returning only `exists` gives the decision pattern. In C#: `static bool Search(int b, int e, out int ind)`.

## Sorting
> **Definition.** Input $`X \in \mathbb{S}^*`$ with a total order $\le$ (reflexive, antisymmetric, transitive, and any two elements comparable). Output $X'$ with $Sorted(X')$ and $X' \in Perm(X)$, where $Sorted(Z) \iff \forall i < length(Z): Z[i] \le Z[i+1]$.

> **Notation.** A prime ($X'$) marks the value of a variable at the end, when the same variable is both input and output.

### Comparison-based sorts
- **Simple exchange:** for each position $i$, compare $X[i]$ with every later $X[j]$ and swap if $X[i] > X[j]$. After round $i$ the $i$-th smallest is in place.
- **Selection sort:** for each $i$, find the index of the minimum of $X[i..n]$ (minimum selection), then one swap. Few moves.
- **Bubble sort:** compare neighbours left to right, swapping when out of order; the largest bubbles to the end, so each pass can stop one position earlier.
- **Improved bubble:** remember the position of the last swap; everything after it is sorted, so the next pass ends there. No swap at all means done.
- **Insertion sort:** the prefix $X[1..i-1]$ is sorted; move $X[i]$ left by swaps until it fits.
- **Improved insertion:** save $X[i]$, shift larger elements one place right, drop the saved value into the gap. Shifts instead of swaps (1 move instead of 3).

> **Example (selection sort).** $(4, 1, 3, 2)$: min of all is 1, swap: $(1, 4, 3, 2)$; min of rest is 2: $(1, 2, 3, 4)$; min of $(3, 4)$ is 3, no change.

| Algorithm | Comparisons | Moves (1 swap = 3) |
|---|---|---|
| simple exchange | $\frac{N(N-1)}{2}$ | $0 \dots \frac{3N(N-1)}{2}$ |
| selection | $\frac{N(N-1)}{2}$ | $3(N-1)$ |
| bubble | $\frac{N(N-1)}{2}$ | $0 \dots \frac{3N(N-1)}{2}$ |
| insertion | $N-1 \dots \frac{N(N-1)}{2}$ | $0 \dots \frac{3N(N-1)}{2}$ |
| improved insertion | $N-1 \dots \frac{N(N-1)}{2}$ | about $2(N-1) \dots \frac{N^2}{2}$ |

### Special sorts (using extra knowledge)
- **Distribution:** if $X$ is a permutation of $1..N$ (or records with such a unique key), put each element straight into its slot: `Y[X[i].key] := X[i]`. $N$ moves, no comparisons.
- **Distribution with counting:** values in $1..M$, repeats allowed. (1) Count each value in $Cnt[1..M]$. (2) First position of value $v$: $First[1] = 1$, $First[v] = First[v-1] + Cnt[v-1]$. (3) Copy each $X[i]$ to $Y[First[X[i]]]$ and increase that $First$. About $M + 3N$ moves, linear time.
- **Counting sort (comparison-based):** for every pair $i < j$ increase the counter of the larger one; then $Cnt[i] + 1$ is the final position of $X[i]$. $\frac{N(N-1)}{2}$ comparisons but only $N$ moves.

> **Example (distribution with counting).** $X = (3, 1, 3, 2)$, $M = 3$: $Cnt = (1, 1, 2)$, $First = (1, 2, 3)$; copying gives $Y = (1, 2, 3, 3)$.

> **Pitfall.** In counting sort the comparison must send ties to the *later* element (`if X[i] > X[j] then Cnt[i]++ else Cnt[j]++`). Counting only strict "greater" in both directions would give equal values the same target position.

## In one minute
- Generalised patterns work on an interval $[b,e]$ with an element function $F(i)$.
- The property may use neighbours or the index itself; set the bounds so all indices exist.
- Each pattern becomes one function; extra results go into output parameters.
- Conditional maximum starts from $-\infty$ and reports whether anything qualified.
- Sorting output = sorted permutation of the input under a total order.
- Simple exchange, selection, bubble and insertion all need about $N^2/2$ comparisons; selection sort moves least.
- With a known small value range, distribution with counting sorts in linear time.
