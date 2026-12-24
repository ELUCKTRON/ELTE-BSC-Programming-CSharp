# 04 - Patterns of Algorithms: Sequence to Sequence

> Summary of lecture 04 of Programming (C#). Not official material.

## 7. Copy (mapping)
Apply one function to every element; the result has the same length and order, but the element type may change.

> **Definition.** Input $`X \in \mathbb{S}_1^*`$, $`f: \mathbb{S}_1 \to \mathbb{S}_2`$. Post: $`\forall i\,(1 \le i \le length(X)): Y[i] = f(X[i])`$.

```
Loop from i = 1 to length(X)
  Y[i] := f(X[i])
```

Variants:
- **Different target index:** $Y[p(i)] = f(X[i])$, e.g. $p(i) = length(X) - i + 1$ reverses the sequence.
- **Conditional change:** $f(x) = g(x)$ if $A(x)$, else $x$ (e.g. take absolute value only of negatives). The loop body becomes an `if`.
- **Identity:** $f(x) = x$ is a plain copy; with equal sizes this is just `Y := X`.

> **Example.** Vector sum: $R[i] = P[i] + Q[i]$. The "element" is a pair from two arrays, $f$ is addition.

## 8. Multiple item selection (filter)
Collect *all* elements with property $A$.

> **Definition.** Output $cnt$ and $Y[1..cnt]$. Post: $cnt = \sum_{A(X[i])} 1$, $\forall i \le cnt: A(X[Y[i]])$, and $Y$ is a subsequence of $(1, 2, \dots, length(X))$ (indices in increasing order).

```
cnt := 0
Loop from i = 1 to length(X)
  If A(X[i]) then
    cnt := cnt + 1
    Y[cnt] := i          (or X[i] to collect values)
```

It is the counting pattern with a store added. Collecting indices is more general than collecting values.

> **Example.** Days with noon temperature above 0: $A(x) = x > 0$, $Y \to NF$. For $T = (-2, 3, 0, 5)$ we get $cnt = 2$, $NF = (2, 4)$.

> **Pitfall.** $Y$ must be allocated large enough for the worst case ($`length(X)`$), but only its first $cnt$ cells are meaningful.

### In-place version
If $X$ itself may be overwritten, write each selected element to position `cnt` of $X$. Since $cnt \le i$, we only overwrite cells we have already read.

## 9. Partitioning
Split all elements into those with $A$ and those without; every input element lands in exactly one output.

> **Definition.** Output $cnt$, $Y[1..cnt]$ with $A$, $Z[1..length(X)-cnt]$ without $A$, both subsequences of the indices.

```
cntY := 0; cntZ := 0
Loop from i = 1 to length(X)
  If A(X[i]) then cntY := cntY + 1; Y[cntY] := i
  else            cntZ := cntZ + 1; Z[cntZ] := i
```

**One output array:** put $A$-elements from the front and the others from the back of one array of length $length(X)$, using a second counter that moves backward. The result is then a permutation of the indices.

### Local (in-place) partitioning
Rearrange $X$ itself so that the $A$-elements come first. Idea with a "hole":
1. Take out the first element (the hole is at the front).
2. From the back, search an element with $A$; move it into the hole (the hole jumps back).
3. From the front, search an element without $A$; move it into the hole (the hole jumps forward).
4. Repeat until the two searches meet; put the saved element into the final hole.

> **Example.** $X = (5, 2, 7, 4, 1)$, $A$ = even. Save 5. From the back: 4 is even, move it to position 1: $`(4, 2, 7, \_, 1)`$. From the front: 7 is odd, move it to position 4: $`(4, 2, \_, 7, 1)`$. From the back nothing even before the hole, so 5 goes to position 3: $(4, 2, 5, 7, 1)$, $cnt = 2$.

Invariant: everything left of the front pointer has $A$, everything right of the back pointer does not.

## 10. Intersection
Two *sets* (sequences without repeats) of the same type; list the elements present in both.

> **Definition.** $IsSet(X) \iff \forall i \ne j: X[i] \ne X[j]$. Pre: $IsSet(X)$, $IsSet(Y)$. Post: $cnt = \sum_{X[i] \in Y} 1$, every $Z[k]$ is in both $X$ and $Y$, and $IsSet(Z)$.

Algorithm = multiple item selection over $X$, where the property "$`X[i] \in Y`$" is a decision (inner search loop over $Y$).

```
cnt := 0
Loop from i = 1 to length(X)
  j := 1
  Loop while j <= length(Y) and X[i] <> Y[j]
    j := j + 1
  If j <= length(Y) then cnt := cnt + 1; Z[cnt] := X[i]
```

The output size is at most $\min(length(X), length(Y))$. Variants: count only, decide only (stop at the first common element), give one common element.

## 11. Union
List every element that is in at least one set: $cnt = length(X) + \sum_{Y[j] \notin X} 1$.

Algorithm = copy all of $X$, then multiple item selection over $Y$ with the property "not in $X$" (a decision). The output size is at most $length(X) + length(Y)$.

> **Example.** $`X = \{1, 3, 5\}`$, $`Y = \{3, 4\}`$: copy 1, 3, 5, then add 4. Result $`\{1, 3, 5, 4\}`$, $cnt = 4$.

Variants: count of the union, difference $X \setminus Y$ (selection over $X$ of "not in $Y$"), symmetric difference $(X \setminus Y) \cup (Y \setminus X)$.

> **Mistake.** Running intersection or union on inputs with repeated values breaks the $IsSet$ precondition and produces duplicates; turn the sequence into a set first.

## In one minute
- Copy: same length and order, $Y[i] = f(X[i])$; index maps like $n-i+1$ reverse it.
- Multiple item selection = counting + storing; keep indices for generality.
- In-place selection overwrites already-read cells only.
- Partitioning sends each element to the "has $A$" or "lacks $A$" output.
- Local partitioning moves a hole back and forth, saving the first element.
- Intersection = selection over $X$ with a decision "in $Y$".
- Union = copy $X$ + selection over $Y$ with "not in $X$".
- Both need real sets as inputs.
