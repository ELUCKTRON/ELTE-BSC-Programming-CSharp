# 01 - Introduction to C#: Variables, Input and Conditions

> Summary of practice class 01 of Programming (C#). Not official material.

The first class covers what every small program needs: store values in typed variables, read from the console, calculate, decide with conditions, and print the result.

## Variables and types
> **Definition.** A variable is a named place in memory with a fixed type. Declare it as `type name = value;`.

| Type | Holds | Example |
|---|---|---|
| `int` | whole number, 4 bytes, about $\pm 2.1 \cdot 10^9$ | `int n = 5;` |
| `long` | whole number, 8 bytes | `long big = 9000000000;` |
| `double` | fraction, 15-16 digits | `double d = 5.99;` |
| `float` | fraction, 6-7 digits, needs `f` | `float f = 1.5f;` |
| `decimal` | fraction, 28-29 digits, needs `m` | `decimal m = 9.90m;` |
| `bool` | `true` or `false` | `bool ok = true;` |
| `char` | one character, single quotes | `char c = 'D';` |
| `string` | text, double quotes | `string s = "Hi";` |

- Names use letters, digits and `_`, do not start with a digit, and are case sensitive. Keywords are not allowed.
- `var x = 11;` lets the compiler choose the type from the value, so `var x;` alone is an error.

> **Mistake.** Values that do not fit the type: `int z = 4.3;` (fraction), `short h = 950000;` (too big), `float f = 4.3;` (a `double` without the `f`). None of these compile.

## Reading and printing
`Console.ReadLine()` always gives text, so numbers must be converted:

```
int n = Convert.ToInt32(Console.ReadLine());
string[] parts = Console.ReadLine().Split(' ');   // two numbers in one line
int a = Convert.ToInt32(parts[0]);
int b = Convert.ToInt32(parts[1]);
```

`WriteLine` ends the line, `Write` stays in it. Three ways to print the same thing:

```
Console.WriteLine(a + " + " + b + " = " + (a + b));
Console.WriteLine("{0} + {1} = {2}", a, b, a + b);
Console.WriteLine($"{a} + {b} = {a + b}");
```

> **Pitfall.** In the first version the brackets around `a + b` matter. Without them, both numbers are glued on as text: `2 + 3 = 23`.

## Operators
- Arithmetic: `+ - * / %`, where `%` is the remainder. `x++` and `x--` change a variable by 1.
- Comparison: `== != < > <= >=`, the result is a `bool`.
- Logical: `&&` (both), `||` (at least one), `!` (not).

> **Rule (integer division).** With two `int` values, `/` drops the fraction: `7 / 2` is `3` and `7 % 2` is `1`. If one side is a `double`, the result is exact: `7.0 / 2` is `3.5`.

## Conditions
```
if (t < 10) Console.WriteLine("cold");
else if (t < 25) Console.WriteLine("fine");
else Console.WriteLine("hot");
```
The branches are tested from top to bottom and only the first true one runs. An `if` without `{ }` controls just one statement.

A short choice between two values: `string s = (n % 2 == 0) ? "even" : "odd";`

`switch` compares one value with several cases. Each case ends with `break`, and `default` runs when nothing matches:

```
switch (day)
{
    case 6:
    case 7: Console.WriteLine("weekend"); break;
    default: Console.WriteLine("weekday"); break;
}
```

> **Pitfall.** A case can have a condition (`case int v when v < 15:`), but the order counts. A later case for `v < 0` is never reached, because the earlier one already takes those values.

## The exercises
| Task | Idea |
|---|---|
| area and perimeter of a rectangle | `l * w` and `2 * (l + w)` |
| check $(a+b)^2 = a^2 + 2ab + b^2$ | print both sides |
| is a triangle right-angled? | test $a^2 + b^2 = c^2$ for each side as the longest |
| fuel use per 100 km | `liter / km * 100` with `liter` as `double` |
| share apples between kids | `/` for each kid, `%` for the rest |
| smaller of two numbers | `a < b ? a : b` |
| does $N$ have 3 digits? | `n >= 100 && n <= 999` |
| is one of two numbers odd? | `a % 2 != 0` or `b % 2 != 0` |
| longest of three words | `Split`, then keep the index of the best |
| solve $ax^2 + bx + c = 0$ | look at $d = b^2 - 4ac$ first |

> **Example (right triangle).** For sides 5, 13, 12 the longest is 13, and $5^2 + 12^2 = 169 = 13^2$, so it is right-angled. The test needs three parts joined with `||`, because the longest side can come in any position.

> **Example (quadratic equation).** For $x^2 - 5x + 6 = 0$ we get $d = 25 - 24 = 1 > 0$, so $x = \frac{5 \pm 1}{2}$, which is 3 and 2.

```
double d = b * b - 4 * a * c;
if (d > 0)
{
    double x1 = (-b + Math.Sqrt(d)) / (2 * a);
    double x2 = (-b - Math.Sqrt(d)) / (2 * a);
    Console.WriteLine($"{x1} and {x2}");
}
else if (d == 0) Console.WriteLine(-b / (2 * a));
else Console.WriteLine("no real solution");
```

> **Mistake.** Rounding on the way: with `Convert.ToInt32(...)` around the root, $x^2 - 2 = 0$ gives 1.5 instead of 1.414. Keep everything `double`, also $a$, $b$ and $c$. The formula also needs $a \neq 0$.

## Methods
- Input: `ReadLine`, `Split` if needed, convert.
- Whole parts and the rest: `/` and `%` on `int`; use `double` when the fraction matters.
- Several cases: `if / else if / else` in the right order, or `switch` for fixed values.
- Conditions with ranges: join two comparisons with `&&`; `100 <= n <= 999` does not exist in C#.
