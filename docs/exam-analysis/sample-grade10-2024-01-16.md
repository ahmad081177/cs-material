# Grade 10 sample exam — 2024-01-16

## Scope and sources

- Exam: `docs/exams_samples/grade 10 - 16-01-2024.pdf`
- Matching solution consulted for interpretation: `docs/exams_samples/grade 10 - 16-01-2024 - Sol.pdf`
- Exam PDF pages read and visually inspected completely: 1–5
- Matching solution pages consulted: 2–9
- Gaps: none in the exam; all five pages are accounted for. The solution's separate additional question on page 10 is not part of this exam and is excluded.

The exam has four sections: Question 1 is compulsory; answer one of Questions 2–3; answer both Questions 4–5; and answer one of Questions 6–7. Input validation is generally unnecessary unless explicitly requested.

## Question 1 — digit processing and tracing

- PDF page: 2
- Topic: basic C#; integer division and remainder; loops; conditionals; tracing.
- Subparts:
  - 1(1) — Trace the supplied method for its specified input, recording the variables and the outcomes of both loop and conditional tests.
  - 1(2) — Explain the value returned by the method, which multiplies the decimal digits divisible by 3.
  - 1(3) — Find inputs that make the method return each of three requested values.
- Constraints: the loop continues while the remaining number is positive; each iteration extracts its last decimal digit and removes that digit. The accumulator starts at 1, so that is also the result when no digit meets the condition.

## Question 2 — Person operations

- PDF page: 3
- Topic: basic C#; named `Person` class context; external methods; input; loops; Boolean conditions; minimum selection.
- Subparts:
  - 2(1) — Write `Age`, receiving a person's birth year and returning their age in years.
  - 2(2) — Write `YoungestDriver`, reading n people's names, birth years, and license-status Booleans, then returning the name of the youngest licensed person. It must use `Age`.
- Constraints: n is positive; at least one person has a license. The exam year (used as the current year for the age calculation) is 2024. No tie-breaking rule for equal ages is specified.
- OOP note: methods are requested in the `Person` context, but no constructor, instance state, inheritance, or polymorphism is specified.

## Question 3 — Student averages

- PDF page: 3
- Topic: basic C#; named `Student` class context; external methods; input; loops; arithmetic averages; maximum selection.
- Subparts:
  - 3(1) — Write `Avg`, reading n grades for one student and returning their average.
  - 3(2) — Write `MaxAvg`, reading n tenth-grade students' names and grades across five subjects, and returning the name of the student with the highest average. It must use `Avg`.
- Constraints: n (the number of grades supplied to `Avg`) is positive; `MaxAvg` receives the number of students. No tie-breaking rule for equal averages is specified.
- OOP note: methods are requested in the `Student` context, but no constructor, instance state, inheritance, or polymorphism is specified.

## Question 4 — fastest participants by category

- PDF page: 4
- Topic: basic C#; fixed-count input; loops; conditionals; time conversion; minimum tracking.
- Task: Process 50 race participants and report the identifier of the fastest professional and the identifier of the fastest amateur.
- Constraints: each participant is identified as professional or amateur; identifiers are positive and unique; each participant's time is supplied as two positive integers (hours and minutes). At least one participant of each category is guaranteed. No tie-breaking rule is specified.
- OOP note: participants are described as input records; no class definition or object-oriented operation is requested.

## Question 5 — inserting a digit into a two-digit number

- PDF page: 4
- Topic: basic C#; integer division and remainder; digit positions; conditional input checks.
- Task: Write `Add`, receiving a positive two-digit integer n and a one-digit integer d, and return the number formed by placing d between n's two digits.
- Constraints: n must be in the two-digit positive range and d must be a digit from 0 through 9; return -1 for an invalid input.

## Question 6 — Armstrong numbers

- PDF page: 5
- Topic: basic C#; decimal digits; loops; integer arithmetic; method composition; Boolean predicates; interval search.
- Subparts:
  - 6(1) — Implement `IsArmstrong` for a positive integer, using the supplied `NumOfDigits` operation to determine its digit count.
  - 6(2) — Implement `MaxArmstrong` for two positive integer endpoints, using `IsArmstrong`, and return the greatest Armstrong number in the inclusive interval between them.
- Constraints: `NumOfDigits` is supplied and need not be implemented. The Armstrong test compares the number with the sum of each digit raised to the number's digit count. The exam does not specify a return value for an interval containing no Armstrong number.

## Question 7 — greatest common divisor

- PDF page: 5
- Topic: basic C#; loops; divisibility; remainder; searching for a maximum satisfying a condition.
- Task: Implement `GCD` for two positive integers and return their greatest common divisor.
- Constraints: the answer is positive and cannot exceed the smaller input. No recursion is required.

## Coverage summary

- Basic C#: Questions 1–7 (the student answers according to the section-selection rules above).
- Classes/OOP: Questions 2 and 3 name `Person` and `Student` contexts, but only external operations are requested; no constructor, object state, inheritance, or polymorphism task appears.
- Recursion: no explicit recursion requirement.
- Stack: absent.
- Queue: absent.
- Node: absent.
- BinNode: absent.
- Other: digit arithmetic, tracing, reading input, averages, time comparison, minimum/maximum selection, divisibility, and a fixed-count participant scan.

## Ambiguities

- No material page/content gap was found.
- The exam does not define tie-breaking for Questions 2, 3, or 4.
- Question 6(2) does not state the result when the interval contains no Armstrong number.
