# 02 - Loops

> Summary of lecture 02 of Programming (C#). Not official material.

## Loops from specifications
Divisor problems are a good playground: the postcondition usually contains a quantifier or a sum, and that tells us which loop to write.

> **Notation.** $d \mid n$: $d$ divides $n$; $d \nmid n$: it does not.

### Smallest divisor greater than 1
Input $n \in \mathbb{N}$, Pre $n > 1$, Output $d$.

```math
1 < d \le n \;\wedge\; d \mid n \;\wedge\; \forall i\,(2 \le i < d): i \nmid n
```

Idea: try 2, 3, 4, ... and stop at the first divisor. It always stops, because $n$ itself divides $n$. The loop variable `i` is a local of the algorithm only.

```
i := 2
Loop while not (n mod i = 0)
  i := i + 1
Loop end
d := i
```

> **Rule.** The smallest divisor $sd$ and the largest proper divisor $gd$ satisfy $sd \cdot gd = n$, so after finding one the other is a single division.

### A proper divisor, if any
Now $2 \le d < n$ is required, which may not exist (primes). Add $exists \in \mathbb{L}$:

```math
exists = \exists i\,(2 \le i < n): i \mid n, \qquad exists \rightarrow (d \mid n \wedge \forall i\,(2\le i<d): i \nmid n)
```

> **Rule (square-root bound).** If $i \mid n$ then $`n \,\mathrm{div}\, i`$ also divides $n$, and one of the pair is at most $\sqrt{n}$. So the search may stop when $i \cdot i > n$.

> **Example.** $n = 91$: test 2..9 only ($9^2 = 81 \le 91 < 100$); 7 divides, so $d = 7$, $exists$ true. For $n = 97$ nothing up to 9 divides, so 97 is prime.

## Conditional sums
Sum of all divisors: $s = \sum_{i=1,\ i \mid n}^{n} i$. The condition under the sum becomes an `if` inside a counter loop.

> **Example.** $n = 12$: divisors 1, 2, 3, 4, 6, 12, so $s = 28$.

Sum of odd divisors: add the helper function $odd(x) = (x \bmod 2 = 1)$ and use the condition $i \mid n \wedge odd(i)$. A smarter loop simply steps $i$ by 2 starting at 1.

> **Pitfall.** Stopping at $\sqrt{n}$ and adding $`i + n \,\mathrm{div}\, i`$ double-counts the root when $n$ is a perfect square ($n = 16$ would add 4 twice).

### Sum of prime divisors
Write $n = p_1^{m_1} \cdots p_k^{m_k}$; we want $p_1 + \dots + p_k$. Trick: the smallest divisor ($>1$) is always prime. Add it, divide it out of $n$ as many times as possible, and continue on the reduced $n$. The outer loop is a *conditional* loop, because $n$ shrinks while we work.

> **Example.** $n = 60$: 2 divides, $60 \to 15$; 3 divides, $15 \to 5$; 5 divides, $5 \to 1$. Sum $2+3+5 = 10$.

## Reading the postcondition
> **Rule (pattern of the solution).** A $\sum$, $\forall$ or $\exists$ in the postcondition means the solution needs a loop.

- $\exists$ or $\forall$ usually gives a conditional (while) loop: we can stop early.
- $\sum$ usually gives a counter (for) loop over the whole range.
- Two nested sums give two nested for loops.
- A condition under the sum gives an `if` inside the loop.

## Sequences and arrays
> **Definition.** A *sequence* is an ordered list of elements of one type; $S[i]$ is its $i$-th element. An *array* is a sequence of fixed, known length, indexed $1..n$ (or $0..n-1$, or $a..b$).

In specifications we write $X[1..n] \in \mathbb{R}^n$; in the algorithm `X: Array[1..n: Real]`. Elements can be read and modified by index.

### Constant arrays as lookup tables
A constant array in the specification is treated as an extra input.
- Number to words (1..99): one table for 0-19, one for tens. If $n < 20$ use the first table, otherwise combine `Tens[n div 10]` with `Ones[n mod 10]`.
- Month name to number: the result $s$ satisfies $MonName[s] = h$; this is a search in the table.
- Day of the year: storing month lengths needs a sum $s = d + \sum_{i=1}^{m-1} Mon[i]$. Storing *days before each month* (0, 31, 59, ...) turns it into one addition, at the cost of a harder precondition for checking $d$.

> **Tip.** What you store in a table decides how much work the algorithm has to do.

## Arrays in C#
C# arrays start at index 0. Two ways to map a $1..n$ array:
1. Allocate $n+1$ cells and ignore index 0.
2. Allocate $n$ cells and shift every index by one (`X[i-1]`).

```csharp
int n = int.Parse(Console.ReadLine());
int[] x = new int[n];
long total = 0;
for (int i = 0; i < n; i++) {
    x[i] = int.Parse(Console.ReadLine());
    total += x[i];
}
double avg = (double)total / n;   // cast, or integer division truncates
```

> **Mistake.** Writing `total / n` with two integers gives integer division; cast one side to `double`.

## In one minute
- Turn the postcondition into a loop: quantifiers suggest while loops, sums suggest for loops.
- Searching from 2 upward finds the smallest divisor; it always terminates because $n \mid n$.
- If a result may not exist, add a logical output; divisor searches can stop at $\sqrt{n}$.
- A condition inside a sum is an `if` inside the loop.
- Prime divisors: repeatedly divide out the smallest divisor (conditional outer loop).
- Arrays are fixed-length indexed sequences; constant arrays act as lookup tables.
- C# indexes from 0: either waste cell 0 or shift indices by one.
