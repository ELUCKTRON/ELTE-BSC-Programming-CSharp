# 03 - Patterns of Algorithms: Introduction

> Summary of practice class 03 of Programming (C#). Not official material.

The class turns the first six patterns of algorithms (sequence calculation, counting, maximum selection, search, decision, selection) into specifications and C# loops. There is one small task per pattern, together with loops, nested loops and a menu program.

## The method for every task
> **Method.** 1) Write the specification: input, output, precondition, postcondition. 2) Recognise which pattern the postcondition looks like. 3) Write the mapping table (pattern name $\to$ task name). 4) Substitute into the pattern's algorithm and code it.

In C# arrays start at index 0, while the specifications count from 1; the loop `for (int i = 0; i < n; i++)` covers the same elements as $i = 1..N$.

## Sequence calculation
One value from all elements with a binary operation $f$ and a start value $F_0$.

> **Example (average of grades).** Input $N$ grades in $[1..5]$, output $AV = \frac{1}{N}\sum_{i=1}^{N} X_i$. Mapping: $F_0 \to 0$, $f \to +$, then divide by $N$ at the end.

> **Example (multiplication by repeated addition).** If only `+` is available, $a \cdot b = \sum_{i=1}^{a} b$: the "sequence" is $a$ copies of $b$, so no array is needed at all.

```
int s = 0;
for (int i = 1; i <= a; i++) s += b;
```

The same pattern solves more tasks: factorial ($F_0 = 1$, $f = \cdot$, use `long` because it grows fast), sum of the divisors of $N$ (add $x$ only when `N % x == 0`), and the sum of the odd divisors (extra condition `x % 2 != 0`).

## Counting
$cnt = \sum_{A(X_i)} 1$: like a sum that adds 1 when the element has property $A$.

> **Example.** Count numbers that are even *and* multiples of 7, i.e. $A(x) = 2 \mid x \wedge 7 \mid x$. In C#: `if (x[i] % 2 == 0 && x[i] % 7 == 0) cnt++;`. For `{14, 7, 28, 3}` the answer is 2.

## Maximum selection
Precondition $N > 0$. Start with the first element as the best so far, then compare the rest.

> **Example (longest word).** Compare by `Length`, store the word or its index:

```
int best = 0;
for (int i = 1; i < n; i++)
    if (words[i].Length > words[best].Length) best = i;
```
With `>` the *first* longest word wins; `>=` would give the last one.

## Search, decision, selection
These three all walk until an element with property $A$ is found, but promise different things:

| Pattern | Precondition | Output |
|---|---|---|
| decision | none | `exists` (bool) |
| search | none | `exists`, and index/value if found |
| selection | an element with $A$ surely exists | index/value |

```
int i = 0;
while (i < n && !A(x[i])) i++;
bool exists = i < n;
```
- **Search, perfect square:** $A(x)$ = `Math.Sqrt(x)` is a whole number, e.g. `(int)Math.Sqrt(x) * (int)Math.Sqrt(x) == x`.
- **Decision, divisible by 3:** same loop, output only `exists`.
- **Selection, first four-digit number:** the precondition guarantees one exists, so the loop is just `while (!(x[i] >= 1000 && x[i] <= 9999)) i++;` with no `i < n` check.

## Loops and control flow practised
- **Nested loops for shapes:** a rectangle of `*` is two nested `for` loops; a triangle lets the inner bound depend on the outer index (`j <= i`); a right-aligned triangle first prints `height - i` spaces.
- **Running row sums:** row $i$ prints $1 + 2 + \dots + i$; reset the row total after each line.
- **Menu program:** `do { ... switch (choice) { case 'a': ... break; } } while (choice != 'e');` repeats until the user chooses exit. Swapping two values needs a temporary variable.
- **Digits of a number:** `n % 10` gives the last digit, `n / 10` drops it; replacing each 0 digit by 5 can be done on the string (`Replace("0", "5")`) or digit by digit, rebuilding the number with a place value `p *= 10`.

## Common mistakes
> **Mistake.** Wrong start value: a product or factorial starting from 0 is always 0; a maximum must start from the first element, not from 0 (all values might be negative).

> **Mistake.** In selection-style loops, a condition that never changes: the digit loop must shrink the same variable it tests (`while (a > 0)` with `a /= 10`), otherwise it runs forever or never runs.

> **Pitfall.** `int` overflows quickly for factorials ($13!$ is already too big); use `long`.

> **Pitfall.** Average of integers: `sum / n` is integer division. Cast first: `(double)sum / n`.

## In one minute
- Specify, recognise the pattern, map names, substitute, code.
- Sequence calculation: $F_0$ and $f$ (0 and $+$, 1 and $\cdot$).
- Counting: add 1 when $A$ holds.
- Maximum: start from element 0, `>` keeps the first best.
- Decision/search/selection share one `while`; selection needs no bound check because existence is guaranteed.
- Watch start values, integer division and overflow.
