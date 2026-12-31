# Exam Analysis: Arrays — Exam Questions Solution

## Document classification

This is a **solved-question compilation**, not a standalone exam. It contains 17 pages of prompts plus worked C# solutions, arranged as a set of school-level practice items. It is not a complete examination paper and has no verifiable exam header, original exam year, or paper/session citation.

The source is `docs/exams_samples/Arrays - Exam Questions Solution.pdf`.

## Pages inspected

Exact PDF pages inspected: **1–17**.

All pages were inspected as rendered images with `tools/pdf_page.py` at 130 dpi. Arabic prompt extraction was visually checked because embedded Arabic text may reorder or corrupt characters. No original year or question citation was identified. Several headings use **“XX”** instead of a real question number.

## Individual exam-like items

### 1. String-array trace: first Secret variant

- **Source page:** 1
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** Trace a supplied C# method over a string array, track the resulting integer array and loop variables, and answer several output/count questions.
- **Main concepts:** One-dimensional arrays, nested loops, string normalization, character checks, first/last-character conditions, and counting classified strings.

### 2. String-array trace: second Secret variant

- **Source page:** 2
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** A second trace variant using a different string array and a slightly different counting condition.
- **Main concepts:** Arrays, strings, parity of string length, boundary character comparisons, nested loops, and accumulation.

### 3. Odd/even alternating array check

- **Source page:** 3
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Parts:**
  - Write an external C# method that determines whether adjacent array elements alternate odd and even.
  - Write the even/odd variant beginning with an even element.
  - Combine the two variants into a general alternating check.
- **Main concepts:** Integer arrays, external/static methods, modulo operations, boolean return values, array indexing, and short-circuit logic.
- **Uncertainty:** Some prompt labels and the exact Arabic wording of the combined section are partially unclear, but the three method concepts are identifiable.

### 4. Zig-zag alternating array check

- **Source page:** 4
- **Item/citation:** The item continues from the preceding odd/even section; no year or original paper citation is identifiable.
- **Nature:** A further exercise states that the array length must exceed two and returns true if either accepted parity pattern is valid.
- **Main concepts:** Reuse/composition of boolean methods, modulo parity, and array-length assumptions.

### 5. Goldbach-prime pair

- **Source page:** 5
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** Apply Goldbach’s claim to positive even integers by using a supplied prime-test method and printing a qualifying pair of primes.
- **Main concepts:** Prime testing, nested loops, divisibility, square-root optimization, external/static methods, and even-number iteration.

### 6. Print Goldbach pairs for an array

- **Source page:** 6
- **Item/citation:** Continuation of the Goldbach item; no year or original paper citation is identifiable.
- **Nature:** Apply the pair-printing operation to every even integer in an array.
- **Main concepts:** Integer arrays, filtering, method reuse, and iteration.

### 7. Sum of squared digits and simple-number array

- **Source page:** 7
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Parts:**
  - Compute the sum of the squares of an integer’s decimal digits.
  - Identify integers whose digit-square sum is one-digit.
  - Print the qualifying values from an array.
- **Main concepts:** Integer division and remainder, digit decomposition, loops, filtering arrays, and method reuse.

### 8. Build an array of simple integers

- **Source page:** 8
- **Item/citation:** Continuation of the simple-number item; no year or original paper citation is identifiable.
- **Nature:** Construct a new integer array containing only array elements that satisfy the one-digit digit-square-sum rule.
- **Main concepts:** Dynamic array sizing, counting passes, a second fill pass, and reuse of a helper method.

### 9. Sum of cubed digits

- **Source page:** 9
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** Compute the sum of the cubes of an integer’s digits, then filter an array for values whose result is one-digit.
- **Main concepts:** Digit decomposition, exponent-like multiplication, integer loops, counting, array construction, and helper-method reuse.

### 10. Split-half array membership

- **Source page:** 10
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** Determine whether every value in the first half of an array has a matching member in the second half, without regard to order.
- **Main concepts:** Integer arrays, half-length partitioning, range searches, membership testing, and boolean logic.

### 11. Three-way array membership

- **Source page:** 11
- **Item/citation:** Heading says “Question 5 (35 marks)”; no year or original paper citation is identifiable.
- **Nature:** Determine whether the first-third values are also represented in the other two thirds of an array whose length is divisible by three.
- **Main concepts:** Array thirds, nested membership checks, divisibility of length, range boundaries, and boolean logic.

### 12. Are-different and single-digit triple checks

- **Source page:** 12
- **Item/citation:** The heading says “Question XX (35 marks)”; no year or original paper citation is identifiable.
- **Parts:**
  - Check whether three supplied integers are pairwise distinct.
  - Check whether all three are single-digit numbers.
  - Determine whether a three-element arrangement contains three parts that are each all single-digit and where all three parts are pairwise distinct.
- **Main concepts:** Scalar boolean methods, range checks, array partitioning, method reuse, and compound conditions.

### 13. Most frequent two-digit value

- **Source page:** 13
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** Given positive integers below 100, with at least one two-digit value, return the two-digit value having the greatest frequency.
- **Main concepts:** Frequency counting, two-digit range detection, loops, comparison, helper counting methods, and tie handling.

### 14. Alternate frequency-count implementations

- **Source page:** 14
- **Item/citation:** Continuation of the appearance/frequency item; no year or original paper citation is identifiable.
- **Nature:** Present two frequency-array approaches for finding the most common applicable value.
- **Main concepts:** Frequency tables, indexed counting, maximum selection, range limits, and direct array-element filtering.

### 15. Maximum digit sum

- **Source page:** 15
- **Item/citation:** Heading says “Question XX”; no year or original paper citation is identifiable.
- **Nature:** Return the first array value having the greatest sum of decimal digits.
- **Main concepts:** Digit-sum calculation, positive integer arrays, maximum selection, and first-occurrence tie behavior.

### 16. Student class

- **Source page:** 16
- **Item/citation:** The page is labeled “Chapter III” and “Question XX (20 marks)”; no year or original paper citation is identifiable.
- **Parts:**
  - Design the `Student` class interface.
  - Add getters and setters for identifier, name, and average.
  - Construct objects and assign or retrieve values.
- **Main concepts:** C# basic classes, fields/properties, encapsulation, constructors, getters/setters, object creation, and method calls.

### 17. Rational class

- **Source page:** 16
- **Item/citation:** Same page, second 20-mark question; no year or original paper citation is identifiable.
- **Nature:** Define a rational-number class with numerator and denominator, accessors, and arithmetic setup, and write a small program that compares or prints related fractions.
- **Main concepts:** OOP, class interface design, constructors, private fields, getter/setter use, fraction representation, and object interactions.

### 18. School class

- **Source page:** 17
- **Item/citation:** Heading says “Question XX (10 marks)”; no year or original paper citation is identifiable.
- **Nature:** Define and use a school class for name, number of classes, and government status.
- **Main concepts:** C# classes, boolean and string fields, getters/setters, constructors or object initialization, derived values, and object copying or relationship setup.

## Concept summary

- **Basic arrays:** One-dimensional integer and string arrays, indexing, length, counting passes, filtering, range boundaries, and construction of result arrays.
- **C# methods:** External/static helper methods, boolean and integer return values, parameters, method reuse, and simple console output.
- **Loops and control flow:** Nested loops, modulo parity checks, short-circuit conditions, and first-match or maximum-selection logic.
- **Strings:** Lowercase normalization and inspection of first and final characters.
- **Classes and OOP:** Encapsulation, fields, constructors, getters/setters, object construction, and interaction among class objects.
- **Digit algorithms:** Integer remainder/division, digit sums, cubed-digit sums, and two-digit range checks.
- **Membership and frequency:** Partition membership, occurrence counting, frequency arrays, and maximum-frequency selection.
- **Number theory:** Prime testing and Goldbach pair construction.
- **Recursion:** No recursion is presented in this compilation.
- **Queue and Stack:** No Queue or Stack usage or implementation is presented.
- **Nodes and trees:** No `Node` or `BinNode` structure or tree algorithm is presented.

## Uncertain or unreadable portions

- The document uses a placeholder **“XX”** in several question headings; exact question numbers are unreadable or never printed.
- No original year, department, exam paper, session, or country-specific citation is visible or reliably identifiable.
- Arabic labels, prompts, and explanatory prose may be visually difficult or extraction-corrupted; the item classifications above are based on the rendered page images and clearly identifiable C# or numerical structures.
- Small Arabic connective words and some rubric wording are uncertain, but no key task or method name is judged to be missing.
