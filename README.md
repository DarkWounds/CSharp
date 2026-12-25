# C# exercises (high school)

My C# work from high school, in the order I learned it: console basics first, then collections, object-oriented programming, Windows Forms, and finally database apps for the *atestat* (the Romanian high-school certificate in computer science).

The folders are numbered in that order. Comments and messages are in Romanian.

## Start here

| Folder | What it is |
|---|---|
| `p54_FourInLine` | Connect Four for two players: a 6×7 board built from buttons, column highlight on hover, win check in a separate `Matrice` class |
| `p51_TestGrila` | Quiz app that loads its questions from a SQL database, with single-answer and multiple-answer questions |
| `BiletAtestat` | A full *atestat* subject: a cinema database app in Windows Forms, the SQL queries, a C++ program and a Word document |
| `p39_BackTracking` | A generic `Backtracking` base class, extended for permutations, arrangements and combinations |
| `p35_Template` | A generic stack `Stiva<T>`, written on top of my own linked nodes |

## Everything else

**Console basics**

| Folders | Topic |
|---|---|
| `P01`, `p02` | First programs, reading and printing |
| `p03`–`p05` | Arrays, matrices, jagged arrays |
| `p07`, `p08` | Strings and `Split` |
| `p09`, `p10` | Text files |
| `p11`, `p19`–`p22` | Practice problems and tests |

**Collections**

| Folders | Topic |
|---|---|
| `p12`–`p14` | `ArrayList` |
| `p15`–`p18` | `Stack` and `Queue` |
| `p23`, `p24` | `HashSet` and `Hashtable` |

**Exceptions and classes**

| Folders | Topic |
|---|---|
| `p25`–`p28` | Exceptions: `try` / `catch` / `finally` |
| `p29`, `p30` | First classes: complex numbers, a resizable array |
| `p31` | Singly linked list |
| `p32`, `p33` | Static members, command-line arguments |
| `p34` | Square matrix class with overloaded operators |
| `p36`–`p38` | My own hash map that counts how often each word appears |

**Windows Forms**

| Folders | Topic |
|---|---|
| `p40`–`p45` | Forms, buttons, pictures, text boxes |
| `p46` | Grade average calculator |
| `p47` | Moving items between two lists |
| `p48` | Small paint app |

**Databases (SQL Server LocalDB)**

| Folders | Topic |
|---|---|
| `p49`, `p50` | First database forms, showing and adding records |
| `p52`, `p53`, `p55`, `p56` | *Atestat* practice subjects: products, apartments, parliament members, population |
| `ComenziSQL.txt` | SQL queries I practised with |

The official subjects are in `2018 atestat subiecte`.

## How to run

1. Open the `.sln` file from a project folder in **Visual Studio** on Windows, with the *.NET desktop development* workload.
2. Press **F5**.

Most projects target .NET Framework 4.5. If Visual Studio asks, let it retarget them to 4.8.

The database projects use the old LocalDB name `(LocalDB)\v11.0`. On a newer version, change it in `Form1.cs` to `(LocalDB)\MSSQLLocalDB`. In `p52`, `p53` and `p56`, the path to the `.mdf` file is also written there and has to be changed to yours. `p43` has the same issue with its pictures.

## Tech

C# · .NET Framework · Windows Forms · SQL Server LocalDB
