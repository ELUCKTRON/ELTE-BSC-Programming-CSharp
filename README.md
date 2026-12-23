# 🎯 Programming (C#) — Course Materials

<p align="center">
  <img alt="University: ELTE" src="https://img.shields.io/badge/University-ELTE-1F4E79?style=for-the-badge">
  <img alt="Program: BSc Computer Science" src="https://img.shields.io/badge/Program-BSc%20Computer%20Science-1F4E79?style=for-the-badge">
  <img alt="Semester: 1" src="https://img.shields.io/badge/Semester-1-6A1B9A?style=for-the-badge">
  <img alt="Summaries: 16" src="https://img.shields.io/badge/Summaries-16-B26A00?style=for-the-badge">
  <img alt="Status: Completed" src="https://img.shields.io/badge/Status-Completed-2E7D32?style=for-the-badge">
</p>

<p align="center">
  <img alt="C#" src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&amp;logo=dotnet&amp;logoColor=white">
</p>

> **Lecture summaries, practice summaries, homework and exam practice for the course Programming (C#), sorted class by class.** Made for students who take this course now, prepare for the exam, or want to learn the topic on their own.

---

## 📖 Table of Contents

- [📚 About the Course](#-about-the-course)
- [🧠 Topics Covered](#-topics-covered)
- [📅 Class by Class](#-class-by-class)
- [📂 Repository Structure](#-repository-structure)
- [🚀 Getting Started](#-getting-started)
- [📌 Notes](#-notes)
- [🔗 External Resources](#-external-resources)
- [📜 Disclaimer](#-disclaimer)
- [🌟 Star This Repo](#-star-this-repo)

---

## 📚 About the Course

| Detail | Info |
|---|---|
| **🏫 University** | Eötvös Loránd University (ELTE), Budapest |
| **🎓 Program** | BSc Computer Science |
| **📆 Semester** | 1 |
| **📘 Lectures** | 8 summaries (PDF and Markdown) |
| **📝 Practices** | 8 summaries (PDF and Markdown) |
| **🏠 Homework** | 21 files in [`homework/`](homework) |
| **🧾 Exams** | 41 files in [`exams/`](exams) |
| **🧰 Tools** | C#, .NET |

Semester 1 introduction to programming in C#. The focus is on solving problems methodically: writing a specification first, then applying patterns of algorithms (summation, counting, maximum search, linear search, selection, copy, multiple item selection and their combinations), with arrays, records, matrices and sorting.

🎯 In this course we learned to describe a problem exactly first, and then solve it with a known pattern in C#.

---

## 🧠 Topics Covered

- **Specification first** — input, output, precondition and postcondition
- **Loops** — while, do-while and for
- **Patterns of algorithms** — summation, counting, maximum, search, decision and selection
- **Sequence to sequence** — copy, multiple item selection, partitioning, intersection and union
- **Data types** — arrays, records, sets, matrices and text
- **Combining patterns** — program transformation and nested problems
- **Sorting** — generalized patterns and simple sorts

---

## 📅 Class by Class

The number of a class is also the number at the start of the file names, so every file with `01-` belongs to class 1.

| Class | Lecture | Practice |
|:---:|---|---|
| **01** | [Steps of Creating a Program, Specification](<lectures/01-steps-of-creating-a-program-specification.pdf>) | [Introduction to C#: Variables, Input and Conditions](<practices/01-introduction-to-csharp.pdf>) |
| **02** | [Loops](<lectures/02-loops.pdf>) | [Loops in C#](<practices/02-loops.pdf>) |
| **03** | [Patterns of Algorithms: Introduction](<lectures/03-patterns-of-algorithms-intro.pdf>) | [Patterns of Algorithms: Introduction](<practices/03-patterns-of-algorithms-intro.pdf>) |
| **04** | [Patterns of Algorithms: Sequence to Sequence](<lectures/04-patterns-of-algorithms-sequence-to-sequence.pdf>) | [Patterns of Algorithms: Sequence to Sequence](<practices/04-patterns-of-algorithms-sequence-to-sequence.pdf>) |
| **05** | [Types, Arrays, Records, Functions and Text](<lectures/05-types-and-arrays.pdf>) | [Records and Structs: Counting by Birth Season](<practices/05-records-and-structs.pdf>) |
| **06** | [Program Transformation and Combining Patterns](<lectures/06-program-transformation.pdf>) | [Program Transformation and Combined Patterns](<practices/06-combined-patterns.pdf>) |
| **07** | – | [Bus Schedule: Patterns on Input Data](<practices/07-bus-schedule.pdf>) |
| **08** | [Static and Dynamic Arrays, Sets, Matrices](<lectures/08-static-and-dynamic-arrays.pdf>) | [Static and Dynamic Arrays: the Rain Matrix](<practices/08-rain-matrix.pdf>) |
| **09** | [Generalized Patterns of Algorithms and Sorting](<lectures/09-generalized-patterns-of-algorithms.pdf>) | – |

---

## 📂 Repository Structure

Click a name to open it. ✅ is in this repository, 🔒 is not included.

<details>
<summary><b>Open the file tree</b> (124 lines)</summary>

<pre>
<b>Programming (C#)/</b>
│
├── ✅ <a href="README.md">README.md</a>
│
├── <b>lectures/</b>  <i>8 summaries (PDF + md)</i>
│   ├── ✅ <a href="lectures/01-steps-of-creating-a-program-specification.pdf">01-steps-of-creating-a-program-specification</a>  (<a href="lectures/01-steps-of-creating-a-program-specification.md">md</a>)
│   ├── ✅ <a href="lectures/02-loops.pdf">02-loops</a>  (<a href="lectures/02-loops.md">md</a>)
│   ├── ✅ <a href="lectures/03-patterns-of-algorithms-intro.pdf">03-patterns-of-algorithms-intro</a>  (<a href="lectures/03-patterns-of-algorithms-intro.md">md</a>)
│   ├── ✅ <a href="lectures/04-patterns-of-algorithms-sequence-to-sequence.pdf">04-patterns-of-algorithms-sequence-to-sequence</a>  (<a href="lectures/04-patterns-of-algorithms-sequence-to-sequence.md">md</a>)
│   ├── ✅ <a href="lectures/05-types-and-arrays.pdf">05-types-and-arrays</a>  (<a href="lectures/05-types-and-arrays.md">md</a>)
│   ├── ✅ <a href="lectures/06-program-transformation.pdf">06-program-transformation</a>  (<a href="lectures/06-program-transformation.md">md</a>)
│   ├── ✅ <a href="lectures/08-static-and-dynamic-arrays.pdf">08-static-and-dynamic-arrays</a>  (<a href="lectures/08-static-and-dynamic-arrays.md">md</a>)
│   └── ✅ <a href="lectures/09-generalized-patterns-of-algorithms.pdf">09-generalized-patterns-of-algorithms</a>  (<a href="lectures/09-generalized-patterns-of-algorithms.md">md</a>)
│
├── <b>practices/</b>  <i>8 summaries (PDF + md) + notes and code</i>
│   ├── ✅ <a href="practices/01-introduction-to-csharp.pdf">01-introduction-to-csharp</a>  (<a href="practices/01-introduction-to-csharp.md">md</a>)
│   ├── ✅ <a href="practices/01-introduction-to-csharp-code/IntroductionToC%23">01-introduction-to-csharp-code/IntroductionToC#/</a>
│   │   ├── ✅ <a href="practices/01-introduction-to-csharp-code/IntroductionToC%23/IntroductionToC%23.csproj">IntroductionToC#.csproj</a>
│   │   ├── ✅ <a href="practices/01-introduction-to-csharp-code/IntroductionToC%23/IntroductionToC%23.sln">IntroductionToC#.sln</a>
│   │   └── ✅ <a href="practices/01-introduction-to-csharp-code/IntroductionToC%23/Program.cs">Program.cs</a>
│   ├── ✅ <a href="practices/02-loops.pdf">02-loops</a>  (<a href="practices/02-loops.md">md</a>)
│   ├── ✅ <a href="practices/02-loops-code/first-calculations-and-conditions">02-loops-code/first-calculations-and-conditions/</a>
│   │   ├── ✅ <a href="practices/02-loops-code/first-calculations-and-conditions/Program.cs">Program.cs</a>
│   │   ├── ✅ <a href="practices/02-loops-code/first-calculations-and-conditions/Task1and2.csproj">Task1and2.csproj</a>
│   │   └── ✅ <a href="practices/02-loops-code/first-calculations-and-conditions/Task1and2.sln">Task1and2.sln</a>
│   ├── ✅ <a href="practices/03-patterns-of-algorithms-intro.pdf">03-patterns-of-algorithms-intro</a>  (<a href="practices/03-patterns-of-algorithms-intro.md">md</a>)
│   ├── ✅ <a href="practices/03-patterns-of-algorithms-intro-code/factorial-divisors-and-star-patterns">03-patterns-of-algorithms-intro-code/factorial-divisors-and-star-patterns/</a>
│   │   ├── ✅ <a href="practices/03-patterns-of-algorithms-intro-code/factorial-divisors-and-star-patterns/class03.csproj">class03.csproj</a>
│   │   ├── ✅ <a href="practices/03-patterns-of-algorithms-intro-code/factorial-divisors-and-star-patterns/class03.sln">class03.sln</a>
│   │   └── ✅ <a href="practices/03-patterns-of-algorithms-intro-code/factorial-divisors-and-star-patterns/Program.cs">Program.cs</a>
│   ├── ✅ <a href="practices/04-patterns-of-algorithms-sequence-to-sequence.pdf">04-patterns-of-algorithms-sequence-to-sequence</a>  (<a href="practices/04-patterns-of-algorithms-sequence-to-sequence.md">md</a>)
│   ├── ✅ <a href="practices/04-patterns-of-algorithms-sequence-to-sequence-code/months-text-and-array-exercises">04-patterns-of-algorithms-sequence-to-sequence-code/months-text-and-array-exercises/</a>
│   │   ├── ✅ <a href="practices/04-patterns-of-algorithms-sequence-to-sequence-code/months-text-and-array-exercises/Class04.csproj">Class04.csproj</a>
│   │   ├── ✅ <a href="practices/04-patterns-of-algorithms-sequence-to-sequence-code/months-text-and-array-exercises/Class04.sln">Class04.sln</a>
│   │   └── ✅ <a href="practices/04-patterns-of-algorithms-sequence-to-sequence-code/months-text-and-array-exercises/Program.cs">Program.cs</a>
│   ├── ✅ <a href="practices/04-patterns-of-algorithms-sequence-to-sequence-specification-notes-frozen-lake-counting-and-average.pdf">04-patterns-of-algorithms-sequence-to-sequence-specification-notes-frozen-lake-counting-and-average.pdf</a>
│   ├── ✅ <a href="practices/05-records-and-structs.pdf">05-records-and-structs</a>  (<a href="practices/05-records-and-structs.md">md</a>)
│   ├── ✅ <a href="practices/05-records-and-structs-code">05-records-and-structs-code/</a>  <i>6 files</i>
│   ├── ✅ <a href="practices/06-combined-patterns.pdf">06-combined-patterns</a>  (<a href="practices/06-combined-patterns.md">md</a>)
│   ├── ✅ <a href="practices/06-combined-patterns-code/recruiting-agency">06-combined-patterns-code/recruiting-agency/</a>
│   │   ├── ✅ <a href="practices/06-combined-patterns-code/recruiting-agency/Program.cs">Program.cs</a>
│   │   ├── ✅ <a href="practices/06-combined-patterns-code/recruiting-agency/reqAgancy.csproj">reqAgancy.csproj</a>
│   │   └── ✅ <a href="practices/06-combined-patterns-code/recruiting-agency/reqAgancy.sln">reqAgancy.sln</a>
│   ├── ✅ <a href="practices/07-bus-schedule.pdf">07-bus-schedule</a>  (<a href="practices/07-bus-schedule.md">md</a>)
│   ├── ✅ <a href="practices/07-bus-schedule-code">07-bus-schedule-code/</a>  <i>6 files</i>
│   ├── ✅ <a href="practices/08-rain-matrix.pdf">08-rain-matrix</a>  (<a href="practices/08-rain-matrix.md">md</a>)
│   └── ✅ <a href="practices/08-rain-matrix-code/Rain">08-rain-matrix-code/Rain/</a>
│       ├── ✅ <a href="practices/08-rain-matrix-code/Rain/Program.cs">Program.cs</a>
│       ├── ✅ <a href="practices/08-rain-matrix-code/Rain/Rain.csproj">Rain.csproj</a>
│       └── ✅ <a href="practices/08-rain-matrix-code/Rain/Rain.sln">Rain.sln</a>
│
├── <b>homework/</b>  <i>homework and projects</i>
│   ├── ✅ <a href="homework/B3-algorithm.pdf">B3-algorithm.pdf</a>
│   ├── ✅ <a href="homework/B3-biggest-temperature-difference-version-1">B3-biggest-temperature-difference-version-1/</a>  <i>5 files</i>
│   ├── ✅ <a href="homework/B3-biggest-temperature-difference-version-2">B3-biggest-temperature-difference-version-2/</a>  <i>10 files</i>
│   ├── ✅ <a href="homework/B3-documentation.docx">B3-documentation.docx</a>
│   ├── ✅ <a href="homework/B3-documentation.pdf">B3-documentation.pdf</a>
│   └── ✅ <a href="homework/own-project-apartment-sorter">own-project-apartment-sorter/</a>
│       ├── ✅ <a href="homework/own-project-apartment-sorter/Program.cs">Program.cs</a>
│       ├── ✅ <a href="homework/own-project-apartment-sorter/rentalSorter.csproj">rentalSorter.csproj</a>
│       └── ✅ <a href="homework/own-project-apartment-sorter/rentalSorter.sln">rentalSorter.sln</a>
│
├── <b>exams/</b>  <i>exam papers and solutions</i>
│   ├── ✅ <a href="exams/algorithm-test-2023-12-practice-notes.pdf">algorithm-test-2023-12-practice-notes.pdf</a>
│   ├── ✅ <a href="exams/algorithm-test-a2-2019-tasks.pdf">algorithm-test-a2-2019-tasks.pdf</a>
│   ├── ✅ <a href="exams/b1-rain-total-algorithm.pdf">b1-rain-total-algorithm.pdf</a>
│   ├── ✅ <a href="exams/b1-rain-total-my-solution">b1-rain-total-my-solution/</a>
│   │   ├── ✅ <a href="exams/b1-rain-total-my-solution/b1.csproj">b1.csproj</a>
│   │   ├── ✅ <a href="exams/b1-rain-total-my-solution/b1.sln">b1.sln</a>
│   │   └── ✅ <a href="exams/b1-rain-total-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/b2-skiing-resort-algorithm.pdf">b2-skiing-resort-algorithm.pdf</a>
│   ├── ✅ <a href="exams/b2-skiing-resort-my-solution">b2-skiing-resort-my-solution/</a>
│   │   ├── ✅ <a href="exams/b2-skiing-resort-my-solution/b2-task7.csproj">b2-task7.csproj</a>
│   │   ├── ✅ <a href="exams/b2-skiing-resort-my-solution/b2-task7.sln">b2-task7.sln</a>
│   │   └── ✅ <a href="exams/b2-skiing-resort-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/b3-winery-income-solution">b3-winery-income-solution/</a>
│   │   ├── ✅ <a href="exams/b3-winery-income-solution/ConsoleApp6.csproj">ConsoleApp6.csproj</a>
│   │   ├── ✅ <a href="exams/b3-winery-income-solution/ConsoleApp6.sln">ConsoleApp6.sln</a>
│   │   └── ✅ <a href="exams/b3-winery-income-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/c2-christmas-presents-my-solution">c2-christmas-presents-my-solution/</a>
│   │   ├── ✅ <a href="exams/c2-christmas-presents-my-solution/C2test.csproj">C2test.csproj</a>
│   │   ├── ✅ <a href="exams/c2-christmas-presents-my-solution/C2test.sln">C2test.sln</a>
│   │   └── ✅ <a href="exams/c2-christmas-presents-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/c2-christmas-presents-second-solution">c2-christmas-presents-second-solution/</a>
│   │   ├── ✅ <a href="exams/c2-christmas-presents-second-solution/C2.csproj">C2.csproj</a>
│   │   ├── ✅ <a href="exams/c2-christmas-presents-second-solution/C2.sln">C2.sln</a>
│   │   └── ✅ <a href="exams/c2-christmas-presents-second-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/c2-practice-gladiators-my-solution">c2-practice-gladiators-my-solution/</a>
│   │   ├── ✅ <a href="exams/c2-practice-gladiators-my-solution/Gladiator.csproj">Gladiator.csproj</a>
│   │   ├── ✅ <a href="exams/c2-practice-gladiators-my-solution/Gladiator.sln">Gladiator.sln</a>
│   │   └── ✅ <a href="exams/c2-practice-gladiators-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/practice-candy-shop-my-solution">practice-candy-shop-my-solution/</a>
│   │   ├── ✅ <a href="exams/practice-candy-shop-my-solution/candyshop.csproj">candyshop.csproj</a>
│   │   ├── ✅ <a href="exams/practice-candy-shop-my-solution/candyshop.sln">candyshop.sln</a>
│   │   └── ✅ <a href="exams/practice-candy-shop-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/practice-food-chain-my-solution">practice-food-chain-my-solution/</a>
│   │   ├── ✅ <a href="exams/practice-food-chain-my-solution/foodchain.csproj">foodchain.csproj</a>
│   │   ├── ✅ <a href="exams/practice-food-chain-my-solution/foodchain.sln">foodchain.sln</a>
│   │   └── ✅ <a href="exams/practice-food-chain-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/practice-food-chain-task.pdf">practice-food-chain-task.pdf</a>
│   ├── ✅ <a href="exams/practice-no-bite-my-solution">practice-no-bite-my-solution/</a>
│   │   ├── ✅ <a href="exams/practice-no-bite-my-solution/NoBite.csproj">NoBite.csproj</a>
│   │   ├── ✅ <a href="exams/practice-no-bite-my-solution/NoBite.sln">NoBite.sln</a>
│   │   └── ✅ <a href="exams/practice-no-bite-my-solution/Program.cs">Program.cs</a>
│   ├── ✅ <a href="exams/practice-shopping-for-tea-my-solution">practice-shopping-for-tea-my-solution/</a>
│   │   ├── ✅ <a href="exams/practice-shopping-for-tea-my-solution/Program.cs">Program.cs</a>
│   │   ├── ✅ <a href="exams/practice-shopping-for-tea-my-solution/shopfortea.csproj">shopfortea.csproj</a>
│   │   └── ✅ <a href="exams/practice-shopping-for-tea-my-solution/shopfortea.sln">shopfortea.sln</a>
│   ├── ✅ <a href="exams/practice-shortest-road-my-solution">practice-shortest-road-my-solution/</a>
│   │   ├── ✅ <a href="exams/practice-shortest-road-my-solution/Program.cs">Program.cs</a>
│   │   ├── ✅ <a href="exams/practice-shortest-road-my-solution/shortestroad.csproj">shortestroad.csproj</a>
│   │   └── ✅ <a href="exams/practice-shortest-road-my-solution/shortestroad.sln">shortestroad.sln</a>
│   ├── ✅ <a href="exams/practice-three-sorting-algorithms">practice-three-sorting-algorithms/</a>
│   │   ├── ✅ <a href="exams/practice-three-sorting-algorithms/Program.cs">Program.cs</a>
│   │   ├── ✅ <a href="exams/practice-three-sorting-algorithms/sorting.csproj">sorting.csproj</a>
│   │   └── ✅ <a href="exams/practice-three-sorting-algorithms/sorting.sln">sorting.sln</a>
│   └── 🔒 <i>8 files not included</i>
│
└── <b>university/</b>  <i>course sheets and class notes</i>
    ├── <b>practices/</b>
    │   ├── ✅ <a href="university/practices/06-combined-patterns-recruiting-agency-task.pdf">06-combined-patterns-recruiting-agency-task.pdf</a>
    │   ├── ✅ <a href="university/practices/08-rain-matrix.pdf">08-rain-matrix.pdf</a>
    │   └── 🔒 <i>48 files not included</i>
    └── 🔒 <i>other folders: 15 files not included</i>
</pre>

</details>

---

## 🚀 Getting Started

```bash
# go to a folder that has a .csproj file, for example
cd exams/practice-no-bite-my-solution
dotnet run
# type how many numbers there are, then one number (0 to 30) per line

# most projects are made for .NET 6; if only a newer .NET is installed:
DOTNET_ROLL_FORWARD=Major dotnet run                        # Bash
$env:DOTNET_ROLL_FORWARD = "Major"; dotnet run              # PowerShell
```

---

## 📌 Notes

B3 in `homework/` (temperature difference) and b3 in `exams/` (winery income) are two different tasks.

The code folder of practice 05 has two more record exercises: `Elves` and the biggest daily temperature difference.

In `exams/practice-three-sorting-algorithms` all three sorts are inside comments. Remove the comment marks around one of them to run it.

---

## 🔗 External Resources

| Resource | What it is good for |
|---|---|
| [C# Documentation](https://learn.microsoft.com/en-us/dotnet/csharp/) | Official tour and reference |
| [.NET Download](https://dotnet.microsoft.com/en-us/download) | SDK for Windows, Linux and macOS |
| [W3Schools C#](https://www.w3schools.com/cs/) | Short examples to try in the browser |

---

## 📜 Disclaimer

This repository is for learning only. It is a student project, not an official page of ELTE, and not connected to it.

- Slides, exercise sheets, official solutions and exam papers belong to the university and their authors.
- There can be mistakes. Check important things with the official course material.
- Use this material to learn, not to submit it as homework.

---

## 🌟 Star This Repo

If these materials help you, please give this repository a ⭐. It costs one click and helps other students to find it.

Found a mistake? Open an issue, every correction is welcome.

---

<p align="center">
  Made with 🎯 by <a href="https://github.com/ELUCKTRON">ELUCKTRON</a> for computer science students
</p>
