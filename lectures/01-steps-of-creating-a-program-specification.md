# 01 - Steps of Creating a Program, Specification

> Summary of lecture 01 of Programming (C#). Not official material.

## From task to working program
Writing a program is more than typing code. The lecture splits it into nine stages, each answering one question:

| Stage | Question it answers | Result |
|---|---|---|
| Specification | What do we get, what must we produce? | formal task description |
| Design | Which data, which steps? | data + algorithm |
| Coding | How does the computer do it? | source code |
| Testing | Does it fail anywhere? | list of failures |
| Debugging | Where and why does it fail? | location + cause |
| Correction | How do we fix it? | correct program |
| Quality / efficiency | Can it be better? | good program |
| Documentation | How is it used and how does it work? | usable program |
| Maintenance | Does it still fit the needs? | long-lived program |

## Specification
The specification states the task precisely, without saying how to solve it.

> **Definition (parts of a specification).** *Input* (names and value sets, maybe units), *Output* (names and value sets), *Precondition* (what we may assume about the input), *Postcondition* (what must hold for the result), plus definitions of helper concepts and any extra requirements or limits.

A good specification is unambiguous, complete, short and readable. It is written with text and mathematical formulas.

> **Rule (specification as a function).** Input = domain, Output = range, Precondition = restriction of the domain, Postcondition = the rule that links input and result.

> **Note.** A specification talks only about inputs and outputs. Helper variables used inside the algorithm (a temporary for swapping, a cached square) never appear in it: the implementation is hidden from its reader.

Notation used throughout the course: $\mathbb{N}$ natural numbers (with 0), $\mathbb{Z}$ integers, $\mathbb{R}$ reals, $\mathbb{L}$ logical values, $\mathbb{T}$ texts.

## Building blocks of algorithms
Every algorithm is composed of four structures:
- **Sequence:** statements run one after another.
- **Branch:** choose between two or more paths by a condition (`If ... else`, or a multi-way conditional).
- **Loop:** repeat statements. *Pre-test* loop checks the condition before each round (may run 0 times); *post-test* loop checks after (runs at least once); *counter* loop runs a variable from a start to an end value.
- **Subprogram:** a named, reusable piece of work (abstraction).

Algorithms can be written as sentences, as pseudocode, or drawn as a flowchart or a structogram (Nassi-Shneiderman diagram, nested boxes instead of arrows).

## Worked examples

> **Example (speed).** Input $s,t \in \mathbb{R}$; Output $v \in \mathbb{R}$; Pre: $s \ge 0,\ t > 0$; Post: $v = s/t$. The algorithm is a single assignment.

> **Example (parity).** Input $a \in \mathbb{N}$; Output $even \in \mathbb{L}$; Pre: $a > 0$; Post: $even = (a \bmod 2 = 0)$. A Boolean output can be assigned the condition directly instead of using an `if`.

> **Example (swap).** Post: $a' = b$ and $b' = a$, where the prime marks the value after the run. Algorithm: `tmp := a; a := b; b := tmp`. The variable `tmp` is not in the specification.

> **Example (right triangle).** Inputs $a,b,c > 0$. If we do not know which side is longest, the postcondition must try all three placements of the hypotenuse. A stronger precondition $0 < a < b < c$ shrinks it to $could = (a^2 + b^2 = c^2)$. Choosing the precondition well simplifies the algorithm.

### Quadratic equation, refined step by step
Task: give one root of $ax^2 + bx + c = 0$. Ask: what does the result depend on, what is it, does it always exist, is it unique?
1. Post $ax^2+bx+c=0$ is correct but gives no hint how to compute $x$.
2. Add Pre $a \ne 0$ and use the formula $x = \frac{-b \pm \sqrt{b^2-4ac}}{2a}$.
3. No real root when the discriminant is negative, so add an output $exists \in \mathbb{L}$:

$$exists = (b^2 - 4ac \ge 0) \quad\text{and}\quad exists \rightarrow x = \frac{-b + \sqrt{b^2-4ac}}{2a}$$

Picking the $+$ sign makes the output unique.

> **Mistake.** Forgetting the "does a solution always exist?" question. If it may not exist, the output needs an extra logical value and the postcondition an implication.

## Data concepts
> **Definition.** A *constant* keeps its value for the whole run; a *variable* can receive new values by *assignment* (`:=`). An *identifier* is the name used to read or change the data. The *initial value* is what the identifier holds when it is created.

> **Definition (type).** A type fixes the value set and the allowed operations of a variable, like a contract. *Elementary* (scalar) types cannot be split; *compound* types are built from elementary ones.

| Type | Values | Operations | Stored as |
|---|---|---|---|
| Integer | $-2^{31} \dots 2^{31}-1$ (4 bytes) | $`+,-,*`$, div, mod, power | two's complement |
| Real | implementation dependent | $`+,-,*,/`$, power | floating point (really rationals) |
| Character | codes 0..255 | code/char conversion | ASCII code |
| Boolean | false, true | not, and, or | 0 / non-zero |

All four types also support the comparisons $=, \ne, <, \le, >, \ge$.

> **Pitfall.** Comparing characters compares their codes, which is not alphabetical order in general (e.g. all capitals come before all lowercase letters).

## In one minute
- Nine stages lead from a task to a maintained program; specification comes first.
- Specification = input, output, precondition, postcondition (+ definitions); it says *what*, not *how*.
- Read it as a function: precondition limits the domain, postcondition is the rule.
- Helper variables belong to the algorithm only, never to the specification.
- Algorithms use sequence, branch, loop and subprogram; draw them as structograms.
- A stronger precondition can make the postcondition and the algorithm much simpler.
- If a result may not exist, add a logical output and use an implication.
- A type is a value set plus operations; character order follows codes.
