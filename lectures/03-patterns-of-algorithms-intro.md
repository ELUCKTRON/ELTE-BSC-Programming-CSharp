# 03 - Patterns of Algorithms: Introduction

> Summary of lecture 03 of Programming (C#). Not official material.

## What a pattern of algorithm is
A *pattern of algorithm* (PoA) is a ready-made, proven solution of a typical task: an abstract specification plus an abstract algorithm. Reusing it makes new programs faster to write and less error-prone.

> **Method (using a PoA).**
> 1. Specify the concrete task.
> 2. Recognise the pattern from the specification.
> 3. Map the task's names onto the pattern's parameters.
> 4. Substitute them into the pattern's algorithm.
> 5. Optionally speed it up with program transformations.

Patterns are grouped by shape: sequence to one value (this lecture), sequence to sequence, sequence to several sequences, several sequences to one sequence.

> **Notation.** $\mathbb{S}$ is any set, $`\mathbb{S}^*`$ the finite sequences over it, $X[1..]$ a sequence indexed from 1 to $length(X)$, $A: \mathbb{S} \to \mathbb{L}$ an *attribute* (a yes/no property of an element).

## 1. Sequence calculation
Used when one value is computed from all elements: total, product, joined text, union of sets.

> **Rule.** An $n$-ary operation $F$ is built from a binary operation $f$ and a start (neutral) value $F_0$: $F() = F_0$ and $F(X_1..X_n) = f(F(X_1..X_{n-1}), X_n)$.

| Task | $f$ | $F_0$ |
|---|---|---|
| sum | $+$ | 0 |
| product | $\cdot$ | 1 |
| concatenation | $`\&`$ | empty text |
| union | $\cup$ | $\emptyset$ |

```
s := F0
Loop from i = 1 to length(X)
  s := f(s, X[i])
```

> **Example.** Yearly change of savings with monthly income $Inc$ and expenses $Out$: $sum = \sum_{i=1}^{n} (Inc[i] - Out[i])$. Mapping: $X[i] \to Inc[i]-Out[i]$, $F_0 \to 0$, $f \to +$. The "element" can be any expression of $i$, not only an array cell.

Lessons: a task may have a stronger precondition and a weaker postcondition than the pattern; indices can run over any range $b..e$.

## 2. Counting
How many elements have property $A$?

$$cnt = \sum_{i=1,\ A(X[i])}^{length(X)} 1$$

```
cnt := 0
Loop from i = 1 to length(X)
  If A(X[i]) then cnt := cnt + 1
```

> **Example.** Birth months $Mon[1..n]$, $Winter(x) = (x < 3 \lor x = 12)$; count winter birthdays. Precondition $1 \le Mon[i] \le 12$ is stricter than the pattern's (none); if broken, the program still runs but the count is meaningless.

## 3. Maximum selection
Pick the largest (or smallest) element. Needs an order on $\mathbb{S}$ and at least one element, so a maximum surely exists.

> **Definition.** Pre: $length(X) > 0$. Post: $1 \le maxInd \le length(X)$, $\forall i: X[maxInd] \ge X[i]$, $maxVal = X[maxInd]$.

```
maxInd := 1; maxVal := X[1]
Loop from i = 2 to length(X)
  If X[i] > maxVal then maxInd := i; maxVal := X[i]
```

Returning the index is more general than the value: the value can always be read back from it.

> **Pitfall.** With strict `>` the *first* maximum wins; use `>=` for the last one. For a minimum, flip the comparison.

## 4. Search (linear search)
Find an element with property $A$ when we do not know whether one exists.

> **Definition.** Post: $`exists = \exists i\,(1 \le i \le length(X)): A(X[i])`$ and $exists \rightarrow (1 \le ind \le length(X) \wedge A(X[ind]))$.

```
i := 1
Loop while i <= length(X) and not A(X[i])
  i := i + 1
exists := (i <= length(X))
If exists then ind := i
```

> **Mistake.** Swapping the two conditions reads $X[i]$ past the end. Short-circuit `and` must test the bound first. With 0-based C# arrays the bound becomes `i < n`.

> **Example.** Marks $Mark[1..n]$ with $1..5$; is there a failed course ($Mark[i] = 1$) and which? $A(X[i]) \to Mark[i] = 1$, $exists \to fails$, $ind \to ci$.

## 5. Decision
Only the yes/no part of search: $exists = \exists i: A(X[i])$. Same loop, output just `exists`.

> **Rule (all elements).** $\forall i: A(X[i]) \iff \neg \exists i: \neg A(X[i])$. So "are all marks 5?" is a decision searching for a counterexample: loop while `A(X[i])` holds, then `all := (i > length(X))`.

## 6. Selection
Like search, but the precondition guarantees that a suitable element exists, so no bound check is needed.

```
i := 1
Loop while not A(X[i])
  i := i + 1
ind := i
```

It returns the first such element, which is more than the postcondition asks.

> **Example.** First vowel of a word known to contain one: $A(c) =$ upper-case of $c$ is in $`\{A,E,I,O,U\}`$. The helper `isVowel` is itself a decision over a constant vowel list.

## Choosing the pattern
| Question in the task | Pattern | Output |
|---|---|---|
| total / product / joined value | sequence calculation | one value |
| how many have $A$? | counting | number |
| largest / smallest | maximum selection | index, value |
| is there one, and which? | search | logical, index |
| is there one? / are all? | decision | logical |
| which one (surely exists)? | selection | index |

## In one minute
- A PoA = abstract specification + algorithm; map the task's parameters onto it.
- Sequence calculation: start value $F_0$, then fold with a binary operation.
- Counting = conditional sum of 1s.
- Maximum selection needs a non-empty sequence; strict `>` keeps the first maximum.
- Search: unknown existence, check the bound before the element.
- Decision = search without the index; "all" = no counterexample.
- Selection: existence guaranteed, no bound check.
