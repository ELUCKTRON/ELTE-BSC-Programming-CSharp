# 06 - Program Transformation and Combining Patterns

> Summary of lecture 06 of Programming (C#). Not official material.

## Program transformation
> **Definition.** A *program transformation* rewrites an algorithm into another one that is *semantically equivalent*: for every input satisfying the precondition, both end in a state satisfying the postcondition. Goals: faster, simpler, or easier to implement.

### Catalogue of transformations
- **Drop a monotone function.** Farthest point from the origin: since $\sqrt{\ }$ is increasing, compare $x^2 + y^2$ instead of the distance.
- **Avoid recomputation.** Store an expression used twice in a helper variable (`d := x*x + y*y`, then compare and assign `d`).
- **Split a parallel assignment.** `a, b, c := f(x), g(x), h(x)` becomes three sequential assignments if no right side reads a variable changed earlier. With a cycle, like `a, b, c := b, c, a`, a helper is needed: `t := a; a := b; b := c; c := t`.
- **Loop fusion.** Two loops over the same range can merge if they do not depend on each other (sum and product in one pass). If the second loop uses what the first one writes in the *same* iteration, order inside the body must be kept.
- **Merge conditionals.** Two `if`s with the same (or complementary) condition and independent bodies become one `if ... else` (set max and min of two numbers together).
- **Fuse loops with exclusive conditions.** Max and min search in one loop: `if X[i] > X[max] then max := i else if X[i] < X[min] then min := i`.
- **Inline a function.** Replace a call of a tiny function with its body (`f(x) = x*x` becomes `X[i]*X[i]`).
- **Hoist loop invariants.** Compute an expression that does not change inside the loop once, before it ($r^2\pi$ for a sum of cylinder volumes).
- **Sentinel.** For search/decision, put an element with property $A$ at position $length(X)+1$; the loop then needs no bound check, and `exists := (i <= length(X))`.

> **Mistake.** Fusing loops or splitting assignments when there is a dependency. Always check that no step reads a value a previous step has already changed.

## Building new patterns from old ones
Patterns can be viewed as functions on a sequence. Two general constructions:
- **Construction by copy:** any pattern can be run on $f(X[i])$ instead of $X[i]$ (e.g. $`\sum f(X[i])`$).
- **Reversed copy:** with $p(i) = length(X) - i + 1$ a pattern runs backwards; "search" then finds the *last* element with $A$, by letting $j$ go from $length(X)$ down to 1.

The usual recipe: first write the two patterns one after the other (obviously correct), then fuse them with the transformations above.

### Selection + sum = conditional sum
$sum = \sum_{A(X[i])} X[i]$. Naive: filter into $Y$, then sum $Y$. Fused: add $X[i]$ directly under `if A(X[i])`; no array $Y$, no counter.

### Selection + maximum = conditional maximum
Largest element among those with $A$; may not exist. Ideas:
1. Filter, then maximum if $cnt > 0$ (extra array).
2. Search the first element with $A$, then continue a maximum selection from there, considering only $A$-elements.
3. One loop with a fictive start value smaller than everything ($-\infty$): `if A(X[i]) and X[i] > maxVal then ...`; at the end `exists := (maxVal > -inf)`.

### Maximum + selection = all positions of the maximum
Naive: find the maximum, then collect indices with that value. Fused: keep a list of positions of the *current* maximum; when a strictly bigger value appears, restart the list with that position; when an equal one appears, append.

> **Example.** $X = (3, 7, 2, 7)$: after 3 list (1); 7 > 3, list (2); 2 skipped; 7 equal, list (2, 4). Result $cnt = 2$.

### Counting + decision: at least $K$ with $A$?
Count everything then compare with $K$ works, but is not a real decision. Better: count while scanning and stop as soon as the counter reaches $K$:

$$exists = \exists i: \sum_{j=1,\ A(X[j])}^{i} 1 = K$$

### Counting + search: the $K$-th element with $A$
Same early-stopping loop, and record the index where the counter hits $K$.

### Search + copy: prefix before the first $A$
Copy elements while scanning for the first $A$; stop there. One pass instead of search, then copy.

### Decision + decision: common element of two sequences
$`exists = \exists i\,\exists j: X[i] = Y[j]`$. Instead of building the whole intersection, nest two decisions and stop at the first match.

## Worked task: two competitions
Data: two arrays of records $(name, score)$. Each question maps to a pattern and becomes its own C# function.

| Question | Pattern |
|---|---|
| how many scored above $K$ in each contest? | counting (twice) |
| average score of each contest | sequence calculation, then divide |
| names present in both contests | multiple item selection with a decision "is in the other" |
| everyone once with their average | union-like: copy + selection, new record type with a real average |

```csharp
struct Entry { public string name; public int score; }

static int CountAbove(int k, Entry[] e) {
    int c = 0;
    foreach (var x in e) if (x.score > k) c++;
    return c;
}

static bool Contains(string who, Entry[] e) {
    int i = 0;
    while (i < e.Length && e[i].name != who) i++;
    return i < e.Length;
}
```

An `out` array parameter lets a reading function allocate the array itself and return its length. A `List<string>` collects names of unknown count.

> **Note.** The average needs its own record type because the averaged score is real, not integer.

## In one minute
- A transformation keeps the specification satisfied while making the code faster or simpler.
- Key moves: cache values, hoist invariants, fuse loops, merge conditionals, inline, sentinel.
- Only fuse or reorder when steps do not depend on each other.
- Combine patterns: write them in sequence first, then fuse into one loop.
- Conditional sum and conditional maximum avoid a temporary array.
- "At least $K$" and "$`K`$-th" stop as soon as the counter reaches $K$.
- In a real task, map each question to a pattern and give it its own function.
