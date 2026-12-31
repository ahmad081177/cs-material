# Grade 10 Computer Science Exam Sample 2024 #3

## Scope and source

- Exam: `docs/exams_samples/امتحان علم الحاسوب عاشر 2024#3.pdf`
- Pages read completely: PDF pages 1–4, including the instructions page.
- Gaps: none in page coverage. The question about thirds does not define how to divide an array whose length is not divisible by three; see Question 5.
- The exam is in Arabic and specifies C# only. This report summarizes concepts and requirements; it does not reproduce exam text, code, diagrams, or examples.

## Question 1 — string-array tracing

- PDF page: 2
- Topic: Basics — arrays, strings, loops, conditionals, and tracing.
- Items:
  - 1.1 — Trace the supplied operation on a given string array, including the evolving auxiliary array and the first loop's relevant values and conditions. The second loop need not be traced.
  - 1.2.a–c — Explain the operation's purpose and the roles of the auxiliary array and accumulator.
  - 1.3 — Give size-four input arrays producing each of two specified return totals.
- Core behavior: Convert each string to lowercase and count entries that have odd length, matching first and last characters, and a decimal digit in the middle; return the total count.
- Constraints: The tracing input is supplied; the auxiliary integer array has the same length and starts at zero. The requested constructed arrays have exactly four elements.

## Question 2 — `School` class

- PDF page: 3
- Topic: Classes and OOP — class interface, properties, accessors, object creation, and reference/object tracing.
- Items:
  - 2.1 — Specify the class interface for a school represented by a name, class count, and government-status flag.
  - 2.2 — Provide Get and Set operations for all three properties.
  - 2.3.a–b — Create one specified government-school object and another whose values are obtained from the user.
  - 2.4 — Trace a short sequence of object assignments and property accesses, reporting the final values of two references.
- Constraints: The first requested school has 12 classes. The exam's general instruction says input validation is unnecessary unless explicitly requested.
- Ambiguity: In item 2.4, one setter call for the second reference appears before that reference is declared and initialized. As printed, this is not valid C#; the intended target/reference is unclear.

## Question 3 — predicates over integers and groups of three

- PDF page: 3
- Topic: Basics — integer predicates, decimal digits, arrays, and composing helper methods.
- Items:
  - 3.1 — Return whether three integers are pairwise different.
  - 3.2 — Return whether all three integers are single-digit values.
  - 3.3 — Check whether an integer array consists of groups of three single-digit, pairwise-different values whose sum has at least two digits.
- Constraints: Array values are assumed non-negative. Item 3.3 must use the methods from items 3.1 and 3.2. The wording describes consecutive triples, but does not separately spell out the array-length divisibility requirement.

## Question 4 — sum of digit cubes and filtering

- PDF page: 4
- Topic: Basics — integer digit processing, arithmetic, arrays, and method reuse.
- Items:
  - 4.1 — Return the sum of the cubes of an integer's digits.
  - 4.2 — Return an array containing the input values whose digit-cube sum is a single-digit number.
- Constraints: Item 4.2 must use the method from item 4.1. No explicit sign-handling rule is given for negative inputs.

## Question 5 — membership across array thirds

- PDF page: 4
- Topic: Basics — array indexing, partitioning, membership comparisons, and Boolean results.
- Item:
  - 5 — Return true when the values in the first third are also present in both the second and third thirds; ordering is irrelevant.
- Constraints: Input is an integer array; the examples include both positive and negative values. The wording emphasizes presence rather than ordering. It does not clarify whether repeated values require matching multiplicities or how unequal third lengths are split; one example has length not divisible by three.

## Coverage summary

- Basics: Questions 1, 3, 4, and 5
- Classes/OOP: Question 2
- Recursion: no explicit recursive requirement
- Stack: absent
- Queue: absent
- Node: absent
- BinNode: absent
- No linked-list, tree, inheritance, or polymorphism task identified.

## Exam-wide instructions

- PDF page: 1
- The paper has two sections: answer both first-section questions; in the second section, answer two of three questions, or all three for the stated alternative scoring. It specifies C# and says input checks are unnecessary unless requested.
