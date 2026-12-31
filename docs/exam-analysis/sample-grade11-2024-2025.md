# Exam Analysis: Grade 11 Sample, 2024–2025

## Document and coverage

- Exam: `docs/exams_samples/امتحان علم الحاسوب صف 11 2024-2025.pdf`
- Exam pages read: 1-7, in full
- Method: PDF text extraction was cross-checked by visual rendering of pages 1-7 at 130 dpi.
- Gaps: none; all 7 pages were checked. Page 1 contains cover/instruction content and pages 2-7 contain Questions 1-6.
- Exam structure: Section 1 has 40 points and requires two of Questions 1-3; Section 2 has 60 points and requires two of Questions 4-6.

## Question 1

- PDF page: 2
- Topic: Basics — arrays, loops, variables, integer modulo, and execution tracing
- Original concept:
  - Analyze a loop that processes a five-element array of positive integers and accumulates a value derived from the element remainder or divisibility condition.
- Subparts:
  - 1.a — Complete an execution-trace table for `sod`, `i`, and `d`, and report the final accumulator value.
  - 1.b — Construct a five-element positive-integer array for which the final accumulator equals 10.
  - 1.c — Construct a five-element positive-integer array for which the final accumulator equals 0.
- Important constraints:
  - The supplied array has 5 elements and is fixed in subpart 1.a.
  - Subparts 1.b and 1.c require arrays of length 5 containing positive integers.
  - The trace must include separate columns for `sod`, `i`, and `d`.
- Classification: in-scope
- Unclear: none

## Question 2

- PDF page: 3
- Topic: Basics — integer digits, arrays, loops, and frequency counting
- Original concept:
  - For a positive integer, build a ten-element frequency array whose index represents a decimal digit and whose value represents that digit's occurrence count.
- Subparts:
  - 2.a — Write external function `DisplayNumber` to return the frequency array for an integer.
- Important constraints:
  - The frequency array is one-dimensional with exactly 10 integer positions indexed 0 through 9.
  - Every digit in the input must be counted according to its position in the array.
- Classification: in-scope
- Unclear: none

## Question 3

- PDF page: 4
- Topic: Basics — positive integers, decimal digits, external-function reuse, arrays, and boolean predicates
- Original concept:
  - Use a supplied digit-frequency operation as a building block to classify positive integers and filter arrays.
- Subparts:
  - 3.a — Write external function `Sum`, accepting a positive integer and returning the sum of its decimal digits; reuse the supplied `DigCount` operation.
  - 3.b — Write external function `PureEven`, accepting a positive integer and returning whether every digit is even; reuse `DigCount`.
  - 3.c — Choose instead of 3.d: write external function `OnlyPureEven`, accepting an array of positive integers and returning the subarray containing only values satisfying the pure-even predicate.
  - 3.d — Choose instead of 3.c: define a balanced-even number as one whose digits are all even and occur the same number of times. Write external function `BalancedEven`, accepting a positive integer and returning a boolean result for this predicate.
- Important constraints:
  - `DigCount` may be called but need not be implemented.
  - Subparts 3.a and 3.b require use of `DigCount`.
  - Subpart 3.c returns a filtered array rather than printing or modifying the input.
  - Subpart 3.d also requires use of digit-frequency information and considers only even digits.
  - The candidate answers to 3.c and 3.d are alternatives; only one is required.
- Classification: in-scope
- Unclear: none

## Question 4

- PDF page: 5
- Topic: Classes and OOP — object properties, instance methods, external functions, object arrays, and aggregation
- Original concept:
  - Model books with identity, title, price, and writer; compare and filter them, and aggregate prices for the writer associated with the most expensive book.
- Subparts:
  - 4.a — Add instance method `isExpensive` to `Book`, comparing the current book's price with another `Book`.
  - 4.b — Write external function `MostExpensiveBook`, accepting a book array and writer name and returning the highest-priced matching book.
  - 4.c — Write external function `BooksByWriter`, accepting a book array and writer name and returning a subarray of matching books.
  - 4.d — Write external function `SumPrice`, accepting a book array and returning the sum of prices for all books written by the writer of the array's overall most expensive book.
- Important constraints:
  - `Book` is assumed to provide Get/Set operations for all four properties.
  - Subpart 4.d must reuse operations from earlier subparts.
  - One writer may have more than one book.
  - Subpart 4.b considers only books matching the requested writer.
- Classification: in-scope
- Unclear: none

## Question 5

- PDF page: 6
- Topic: Classes and OOP — class declaration, fields, constructor, instance methods, and array filtering
- Original concept:
  - Model a telecommunications customer record and compute usage charges and excess-minute arrays.
- Subparts:
  - 5.a — Declare `Record` with integer fields for customer ID, actual airtime, and package airtime, plus a constructor receiving all three values.
  - 5.b — Add instance method `TotalPrice`, which computes the total charge using the package-minute rate and a higher outside-package-minute rate.
  - 5.c — Write external function `ExtraTime`, accepting a `Record` array and returning an array containing only positive excess-minute values for records where usage exceeds package allowance.
- Important constraints:
  - Get/Set operations are assumed for all fields.
  - `Record` values in the package and excess portions are combined according to their respective rates.
  - Negative or zero excess usage must not add an element to the result array.
  - The resulting array is expected to contain only excess-minute amounts.
- Classification: in-scope
- Unclear: none

## Question 6

- PDF page: 7
- Topic: Basics — digit counting, frequency ties, prime digits, and external-function reuse
- Original concept:
  - Analyze decimal digits of one or two integers by frequency and primality.
- Subparts:
  - 6.a — Write external function `MostFrequentDigit`, accepting an integer and returning the digit with the greatest frequency; choose the smaller digit if frequencies tie.
  - 6.b — Write external function `PrimeFrequencyCount`, accepting an integer and returning how many digit occurrences in it are prime digits.
  - 6.c — Write external function `CommonPrimeDigits`, accepting two integers and returning whether at least one prime digit occurs in both numbers.
- Important constraints:
  - `CountDigits`, `IsPrime`, and `DigitExists` are supplied external operations and may be reused.
  - Subparts 6.a and 6.b should be used as needed for 6.c.
  - Digit 0 and 1 are not prime-digit candidates; the prime digits are 2, 3, 5, and 7.
  - Subpart 6.c reports existence of a common qualifying digit, not the count or the digit itself.
- Classification: in-scope
- Unclear: none

## Coverage by requested topic

- Basics: Questions 1, 2, 3, 5.b, 5.c, and 6
- Classes: Questions 4 and 5
- OOP: Questions 4 and 5
- Recursion: out-of-scope; no question or subpart requires recursion
- Stack: out-of-scope; no Stack content
- Queue: out-of-scope; no Queue content
- Node: out-of-scope; no linked-node content
- BinNode: out-of-scope; no binary-node or binary-tree content

## Pages examined and uncertainties

- Pages read visually: 1-7.
- Pages with extracted Arabic text also cross-checked visually: 1-7.
- No unreadable or missing question regions were found.
- Page 1 contains administrative and exam-instruction content; no additional Questions 1-6 appear there.
