# 06 - Program Transformation and Combined Patterns

> Summary of practice class 06 of Programming (C#). Not official material.

The class combined patterns in one task and showed how a solution built from two separate loops can be *transformed* into a single, faster loop. The second half was a complex input/output task (a recruiting agency's records) solved with a struct, a list and several patterns.

## Combining two patterns
> **Idea.** A real task rarely matches one pattern. Solve it as a sequence of known patterns first (correct by construction), then merge loops where the second one only continues what the first one did.

> **Example (sorted data, search + copy).** Books are stored sorted by publication year; list those published before a year $Y_0$. A plain multiple item selection works, but sorting gives a shortcut: **search** for the first book with year $\ge Y_0$ at index $k$, then **copy** the books $0..k-1$. Since the order is known, the selection condition is true exactly for a prefix.

Versions of the same solution:
1. Multiple item selection over all books (ignores the order, always $N$ steps).
2. Search for the first index $k$, then copy the prefix (two loops).
3. Search and copy fused: copy while the condition holds and stop at the first failure (one loop, at most $k + 1$ steps).

```
int cnt = 0;
while (cnt < n && books[cnt].year < y0)
{
    result[cnt] = books[cnt];
    cnt++;
}
```

> **Rule.** A merged loop is only correct if it computes the same postcondition as the two-step version. Write the simple version first, then check the merged one against it on small inputs.

## Records in C#: struct and List
A data line with several fields becomes a `struct`:
```
struct Hire
{
    public int salary;   // per month, in units
    public int months;
    public string name;
}
```
Reading a line such as `3 4 Ann Lee`: `Split()` it, parse the first two parts, and join the rest back into the name with `string.Join(" ", parts, 2, parts.Length - 2)`, because a name can contain spaces.

A `List<Hire>` grows as lines are read; `Count` gives its length.

## The recruiting task, pattern by pattern
Each record says: a person earned `salary` per month for `months` months. Several records can belong to the same person.

| Subtask | Pattern(s) |
|---|---|
| a) who earned the most | maximum selection (first one wins with `>`) |
| b) total income per person | sequence to **set** of names + sum per name |
| c) first person whose salaries rose every time | for each name: decision "all consecutive salaries increase"; then search for the first such name |
| d) people with any salary above $C$, listed once | multiple item selection + set (skip names already listed) |

### b) Grouping by name
Build a list of distinct names in order of first appearance and a parallel list of totals:
```
int j = 0;
while (j < names.Count && names[j] != h.name) j++;   // search
if (j == names.Count) { names.Add(h.name); totals.Add(0); }
totals[j] += h.salary * h.months;
```
Printing the totals in the order of `names` matches "order of first appearance".

> **Example.** Records `(2, 3, P)`, `(5, 1, Q)`, `(4, 2, P)` give `P: 2*3 + 4*2 = 14`, `Q: 5`.

### c) Monotone salaries
For a name, walk its records in input order and remember the previous salary; the decision fails as soon as a salary is not larger than the previous one. Search over the distinct names for the first that passes; print `NONE` if no name passes.

## Common mistakes
> **Mistake.** Checking "salary rose at least once" instead of "rose every time". Monotonicity is a decision over *all* consecutive pairs: look for a counterexample, not for one example.

> **Mistake.** Comparing with the wrong threshold: subtask d) must use the input constant $C$, not a value left over from a previous subtask.

> **Mistake.** Building the name with `name = name + " " + part` from an empty string leaves a leading space, so `"Ann"` and `" Ann"` never compare equal and the output format is off.

> **Pitfall.** Units: if salaries are given in a larger unit, multiply only when printing, and use `long` if the product can exceed `int`.

> **Pitfall.** Re-reading input in a validation loop without re-parsing it (`while (bad) line = ReadLine();` but the checked variable never changes) loops forever.

## In one minute
- Solve combined tasks as a chain of patterns first, then fuse loops.
- Sorted input turns "select all with $A$" into "search the border, copy the prefix".
- A data line becomes a `struct`; a `List<T>` stores a variable number of them.
- Grouping by key = search in the list of keys, add when missing, update the total.
- "Every time" means decision over all pairs; "listed once" means a set.
