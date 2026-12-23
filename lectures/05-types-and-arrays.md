# 05 - Types, Arrays, Records, Functions and Text

> Summary of lecture 05 of Programming (C#). Not official material.

## A type = value set + operations
Every type is described by what values it can hold and what we may do with them. Compound types are built from simpler ones.

### Array
> **Definition.** `Type TA: Array[i1..in : Titem]` fixes the index range (and index type) and the element type. Operations: assignment of the whole array (`:=`) and element access (`X[i]`).

| | Specification | Algorithm | C# |
|---|---|---|---|
| declare | $X[1..n] \in \mathbb{N}^n$ | `X: Array[1..n: Integer]` | `int[] x = new int[n];` |
| element | $X[i]$ | `X[i]` | `x[i]` (0-based) |

### Record (struct)
> **Definition.** A *record* groups fields of possibly different types, accessed by field name instead of index. Its value set is the direct product of the field sets: $TR = F_1 \times \dots \times F_k$. Access: `a.field`.

```csharp
struct Payment { public int income; public int expense; }
Payment[] month = new Payment[12];
month[0].income = 2500;
```

> **Example.** Yearly balance with records: $sum = \sum_{i=1}^{n} (X[i].in - X[i].out)$, a sequence calculation over the fields.

> **Example (custom order).** Birthdays as records $(month, day)$. Define $d_1 \preceq d_2 \iff d_1.month < d_2.month \lor (d_1.month = d_2.month \wedge d_1.day \le d_2.day)$. "Who has the earliest birthday in the year?" is then a minimum selection with $\preceq$ as the comparison.

## Functions (subprograms)
Helper definitions in a specification, such as $odd(x) = (x \bmod 2 = 1)$, become functions in the program. A function is a small task of its own: its *input* is the parameter list (domain), its *output* is the return value (range), its *postcondition* the relation between them.

> **Definition.** *Formal parameters* are the names in the function's header; *actual parameters* are the values or variables given at the call.

```csharp
static bool IsOdd(int x) { return x % 2 == 1; }
...
int count = 0;
for (int i = 1; i <= n; i++)
    if (n % i == 0 && IsOdd(i)) count++;   // odd divisors of n
```

A helper like `IsVowel(c)` can itself use a pattern: a decision over a constant array of vowels.

### Scope
> **Definition.** The *scope* of an identifier is the part of the program text where it can be used: from just after its declaration to the end of the enclosing block, minus inner blocks that declare the same name again. An identifier is *local* in the smallest block that declares it, *global* elsewhere.

Variables declared inside a function (its loop counter, a helper array) are local and vanish when it returns.

### Parameter passing
> **Rule.** *By value*: the formal parameter is a new local copy; changing it does not affect the caller. *By reference*: the formal parameter refers to the caller's variable; changes are visible outside.

In C#:
- `ref int x`: by reference, the caller's variable must already have a value.
- `out int x`: by reference, the function must assign it before returning; the caller need not initialise it.
- Arrays are reference types: a function receiving `int[] x` can change the caller's elements even without `ref`.
- `void` functions return nothing; extra results go through `out`/`ref` parameters or arrays.

> **Example.** A filter written as a function: `static int KeepEven(int[] x, int[] y)` fills `y` with the even elements of `x` and returns how many it stored. The caller allocates `y` with the length of `x`.

> **Pitfall.** Expecting `x = 5;` inside a function to change the caller's `int` variable. Without `ref`/`out` only the local copy changes.

## Text (string) type
Text is like an array of characters, with differences:

| Array | Text |
|---|---|
| any element type | characters only |
| start index from the declaration | algorithm index starts at 1 (C#: 0) |
| fixed length | length can change, `+` concatenates |
| elements freely assignable | changing one character is awkward (C# strings are immutable) |

Common operations: empty text `""`, `length()`, `+`, `s[i]`, finding a character, substring, case conversion, character tests (letter, digit, lower-case ...).

> **Example (reverse).** Post: $length(R) = length(O)$ and $R[i] = O[length(O) - i + 1]$. Since $R[i]$ does not exist yet, build it with `+`: start with `R := ""`, then for $i$ from $length(O)$ down to 1 do `R := R + O[i]`. This is a sequence calculation with $F_0 =$ "" and $f = +$.

> **Example (initials).** "John Doe" gives "JD": a multiple item selection of capital letters, appended with `+`. In languages with two-letter initials (like *Sz*, *Cs*), keep a constant table of such digraphs and check every two-character window against it before falling back to a single capital.

> **Example (alphabetical order).** To compare letters ignoring code order, store them in the wanted order, `"aAbB...zZ"`, find the positions $i, j$ of the two letters (two selections), and compare. If capital and small forms should count as equal, compare $(i-1)\ \mathrm{div}\ 2$ and $(j-1)\ \mathrm{div}\ 2$.

## In one minute
- A type is a value set plus its operations; arrays and records are compound types.
- Arrays: same-type elements by index; records: mixed-type fields by name.
- A custom comparison on records lets maximum selection work on them.
- Functions are mini-specifications: parameters in, return value out.
- Scope runs from the declaration to the end of the block; locals die with the function.
- By value copies; by reference (`ref`, `out`, arrays) shares the caller's data.
- Strings grow with `+`; build new text instead of editing characters.
