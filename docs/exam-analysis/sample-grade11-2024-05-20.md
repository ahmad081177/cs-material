# Exam analysis: Grade 11 sample, 2024-05-20

## Document status

- Source: `docs/exams_samples/grade 11 - 20-05-2024.pdf`
- PDF pages: 7
- Pages read: 1–7 (text extraction and visual rendering)
- Rendering: pages 1–7 were rendered at 130 dpi with `tools/pdf_page.py` and inspected.
- Gaps:
  - Questions 3, 5, 6, and 7 are headed on PDF pages 4 and 6, but no question text or subparts are present on those pages.
  - No evidence of additional basics, recursion, Stack, Node, or BinNode problems is present beyond the items recorded below.
  - This report does not supply answers or solutions.

## Exam structure

- PDF page 1:
  - Duration: 3 hours.
  - Part 1: mandatory Question 1 (10 marks), and one of Questions 2–3 (15 marks).
  - Parts 2 and 3: answer three questions together (75 marks).
  - Part 2: Questions 4–7, each worth 25 marks.
  - Part 3: Questions 8–9, each worth 25 marks.
  - General constraint: input-validation checks are unnecessary unless explicitly requested.

## Question 1 — arrays / basics

- PDF page: 2
- Marks: 10
- Concept: determine whether a one-dimensional array is “special.”
- Original definition: positive entries form ascending sequences of amounts, and each ascending sequence ends in a negative entry. The absolute value of that negative entry equals the sum of the positive entries preceding it since the previous negative entry or the array start.
- Required operation: external `IsSpecial`.
- Input: a one-dimensional array of positive and negative integers, in the setting described by the exam.
- Output: `true` if the entire array satisfies the special-array rule; `false` otherwise.
- Constraint: a negative entry is recognized as the terminator of the sequence it closes.

## Question 2 — classes and OOP

- PDF page: 3
- Marks: 15
- Concept: define and use two classes, `Actor` and `Show`.

### 2(a) — class declaration

- 2 marks.
- Define the `Show` class header and declare:
  - `name`: text;
  - `len`: integer duration in minutes;
  - `actors`: one-dimensional array of `Actor` objects.
- Reuse the assumed `Get/Set` operations for `Show` properties.
- Do not add extra properties to `Show`.

### 2(b) — constructor

- 2 marks.
- Constructor accepts the show name and duration.
- It initializes an `Actor` array of size 10.

### 2(c) — add an actor

- 4 marks.
- Method `AddActor` accepts an `Actor`.
- Add it only if the actor is at least 45 years old and has participated in at least 5 shows.
- Return `true` when the actor is added; return `false` otherwise.
- It may be assumed that an empty array slot is available when addition is successful.

### 2(d) — experienced actors

- 4 marks.
- Method `NumOfExperiencedActors` counts actors in the show.
- An actor is experienced if their `numOfShows` is at least 10.

### 2(e) — shortest qualifying show

- 4 marks.
- External operation `ShortestShow` receives an array of shows.
- Find the shortest show containing at least 3 experienced actors, using the count method from 2(d).
- Return the show name, or `"None"` if no show qualifies.

## Question 3

- PDF page: 4
- Status: the page contains only the question heading. No actual text or subparts are present in the provided PDF.

## Question 4 — Queue

- PDF page: 5
- Marks: 25

### 4(a) — sum-sequence queue

- 20 marks.
- Concept: a non-empty queue of positive integers is “a sums queue” if, from left to right, an entry is the sum of a following contiguous block of entries.
- The next entry after the summed block may introduce a new sum-and-block pattern.
- Examples illustrate that a boundary entry must equal the sum of the entries in the sequence that follows it.
- Required external operation: `IsSumsQueue`.
- Input: a non-empty queue `q` of positive integers.
- Output: `true` if `q` is a sums queue; `false` otherwise.
- Constraints:
  - Preserve the original queue.
  - The queue contains at least two entries.
  - Every entry is positive.

### 4(b) — time complexity

- 5 marks.
- Explain the running-time complexity of the algorithm from 4(a).

## Question 5

- PDF page: 6
- Status: the page contains only the question heading. No question text or subparts are present.

## Question 6

- PDF page: 6
- Status: the page contains only the question heading. No question text or subparts are present.

## Question 7

- PDF page: 6
- Status: the page contains only the question heading. No question text or subparts are present.

## Questions 8–9 — out-of-scope track

- PDF page: 7
- Questions 8–9 were inspected and excluded from this report because they concern formal languages and automata, outside the agreed review scope.
