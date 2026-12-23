# 04 - Patterns of Algorithms: Sequence to Sequence

> Summary of practice class 04 of Programming (C#). Not official material.

This class moves from "one sequence gives one value" to patterns whose output is again a sequence: **copy**, **multiple item selection**, **partitioning**, **intersection** and **union**. The first group (counting, decision, search) is practised further on arrays and strings.

## Copy (mapping)
Every element is transformed by the same function $f$; output length = input length.

> **Definition.** Postcondition: $\forall i \in [1..N]: Y_i = f(X_i)$.

| Task | $f(x)$ |
|---|---|
| absolute values | $\lvert x \rvert$ |
| keep evens, negate odds | $x$ if $2 \mid x$, else $-x$ |
| replace negatives by 0 | $0$ if $x < 0$, else $x$ |

```
for (int i = 0; i < n; i++)
    y[i] = x[i] % 2 == 0 ? x[i] : -x[i];
```
When the input may be overwritten, copy in place: `if (a[i] < 0) a[i] = 0;`. Then $f$ is "change only when needed".

> **Example.** `{-4, 3, 0, -1}` with "negatives to 0" becomes `{0, 3, 0, 0}`.

## Multiple item selection (filter)
Collect **all** elements with property $A$, plus their count.

> **Definition.** Output $Cnt$ and $Y[1..Cnt]$ with $Cnt = \sum_{A(X_i)} 1$, every $Y_j$ has $A$, and $Y$ keeps the original order.

```
int cnt = 0;
int[] y = new int[n];            // worst case: all selected
for (int i = 0; i < n; i++)
    if (x[i] % 3 == 0) { y[cnt] = x[i]; cnt++; }
```
Only `y[0..cnt-1]` is meaningful afterwards. Storing the index `i` instead of the value keeps more information.

> **Example.** From `{9, 4, -6, 7, 3}` the multiples of 3 are `{9, -6, 3}`, $Cnt = 3$. The negatives would be `{-6}`.

## Partitioning
Every element goes to exactly one of two outputs: those with $A$ and those without.

**Two output arrays.** One counter for each; the second counter can be computed as `i - cnt`:
```
if (t[i] < 0) { fr[cnt] = i; cnt++; }
else          { notFr[i - cnt] = i; }
```

**One output array.** Fill elements with $A$ from the front (`cnt++`) and the others from the back (`back--`, starting at `n - 1`). The second group then appears in reverse order.

**In place.** Take out the first element to make a "hole", then alternately search from the back for an element with $A$ and move it into the hole, and from the front for one without $A$ and move it to the back hole. When the two indices meet, put the saved element there. No extra array is needed.

> **Example.** Days with temperatures `{3, -2, 5, -7}`: freezing days are 2 and 4, the others 1 and 3. With one output array: `{-2, -7, 5, 3}`.

A text version: split a list of names by "ends with the letter a" using `name[name.Length - 1] == 'a'` as $A$.

## Intersection and union
Both assume the inputs are **sets** (no repeated elements).
- **Intersection:** multiple item selection over $X$ with $A(x) = x \in Y$, where "$`x \in Y`$" is a decision loop over $Y$. Output size at most $\min(N, M)$.
- **Union:** copy all of $X$, then select from $Y$ the elements *not* in $X$. Output size at most $N + M$.

> **Example.** $`X = \{2, 5, 8\}`$, $`Y = \{5, 9, 2\}`$: intersection $`\{2, 5\}`$, union $`\{2, 5, 8, 9\}`$.

## First-group patterns in exercises
- **Search:** month name $\to$ month number by walking the name array until it matches (`Array.IndexOf` does the same and returns -1 if absent).
- **Counting:** even numbers, or freezing days (`t[i] < 0`).
- **Decision:** "is the sequence strictly increasing?" - search for a counterexample `a[i] <= a[i-1]` and stop at the first one.
- **Search with neighbours:** first position whose value equals the previous one.
- **Strings as sequences:** print reversed (loop from `Length - 1` down), every second character (`i += 2`), or without vowels (copy only characters not in `"aeiouAEIOU"`).

## Common mistakes
> **Mistake.** Reading `a[i + 1]` in a loop that runs to `i < n`: the last step is out of range. Compare with the previous element (`a[i - 1]`, loop from 1) or stop at `n - 1`.

> **Mistake.** Incrementing the counter *before* storing in a 0-based array (`cnt++; y[cnt] = ...`) skips index 0 and overflows at the end. Store first, then increment.

> **Pitfall.** Allocating the selection output with the expected size instead of the worst case $N$.

> **Pitfall.** Union and intersection on inputs with duplicates give duplicates in the output; the set precondition matters.

## In one minute
- Copy: $Y_i = f(X_i)$, same length; may be in place.
- Multiple selection: counting + storing, output array of size $N$, valid up to $Cnt$.
- Partitioning: two arrays, one array filled from both ends, or in place with a hole.
- Intersection = selection with "is in $Y$"; union = $X$ plus the new elements of $Y$.
- 0-based C# arrays: store, then `cnt++`; watch `i + 1` at the end.
