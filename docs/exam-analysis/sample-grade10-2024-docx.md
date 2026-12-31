# Grade 10 Computer Science Sample Exam — 2024 DOCX Analysis

## Document scope and limitations

- Source: `docs/exams_samples/امتحان علم الحاسوب عاشر 2024.docx`
- The document contains one section, one document-level section break metadata entry, and four explicit page-break elements.
- Derived page breaks are before: `الفصل الأول` / Question 2, `الفصل الثاني` / Question 3, Question 5, and `الفصل الثالث` / Question 6. Because Word pagination may vary with rendering and fonts, these should be treated as document layout markers rather than guaranteed rendered page numbers.
- All embedded drawings were extracted and visually inspected. No image was unreadable. One decorative image appears near the instructions; five embedded images contain C# implementation snippets associated with later questions; the extra media part is not present in the document body.
- The DOCX contains a `Question 2 (25 points)` entry but no text or subpart for a separate Question 1 in the body. The stated exam construction says that the first section includes Questions 1 and 2, but Question 1 is absent from the readable document content.
- The Rational fraction values and the C# code fragment were checked in the DOCX XML/OMML as well as by text extraction. Two fraction objects that python-docx exposes as blank paragraphs were resolved to 3/4 and -1/7.

## Exam instructions and constraints

- Language: C#.
- Answer selection: first section: both questions; second section: choose two of three questions; third section: choose one of two questions.
- Input-validation note: no separate input-safety check is required unless explicitly requested.
- C# external/static operations are used in the programming items.
- Arrays may be assumed to have length greater than 2 where the document gives that constraint.

## Question 2 — Part of the first section

**Item 2.1 — `IsOddEven`**
- Concept: array traversal and parity pattern validation.
- Constraint: determine whether elements alternate odd, even, odd, even; a length greater than 2 may be assumed.
- Response form: an external C# operation receiving an integer array and returning `true` only when every successive parity position matches odd-even-odd-even.
- The embedded example data is not reproduced.
- One embedded implementation image visually illustrates this operation; no source code is copied here.

**Item 2.2 — `IsEvenOdd`**
- Concept: array traversal and parity pattern validation.
- Constraint: determine whether elements alternate even, odd, even, odd; a length greater than 2 may be assumed.
- Response form: an external C# operation receiving an integer array and returning `true` only for the even-odd pattern.
- The embedded example data is not reproduced.
- One embedded implementation image visually illustrates this operation; no source code is copied here.

**Item 2.3 — `IsZigZag`**
- Concept: combining parity-pattern checks.
- Constraint: return `true` when the array follows either odd-even alternating order or even-odd alternating order, otherwise `false`; length greater than 2 may be assumed.
- Required reuse: use the operations from the first two subparts.
- One embedded implementation image shows the short composition of those checks; no source code is copied here.

## Question 3 — Second section, 20 points

The introduction asks for Goldbach-pair printing for an even integer greater than 2. An external prime-test operation signature is supplied.

**Item 3.1**
- Concept: integer loops and primality checking.
- Constraint: receive one integer and print the first pair of prime numbers whose sum is that integer.
- Required reuse: call the supplied prime-test operation without implementing it.
- One embedded implementation image illustrates a primality or pair-search algorithm, but no code is reproduced.

**Item 3.2**
- Concept: array processing and reuse of a scalar operation.
- Constraint: receive an integer array; for each positive even integer greater than 2 in the array, print two primes that sum to it.
- Required reuse: use the operation from 3.1.
- The document includes an additional embedded implementation image for this process; no code is copied here.

## Question 4 — Second section, 20 points

**Item 4.1 — `SumSquares`**
- Concept: digit extraction and sum of squared digits.
- Constraint: receive an integer and return the sum of the squares of its decimal digits.

**Item 4.2 — `PrintSimple`**
- Concept: array filtering plus repeated digit-sum computation.
- Constraint: define a “simple” integer as one that reaches a single digit by repeatedly summing the squares of its digits; receive an integer array and return a new array containing only its simple elements.
- Required reuse: use the operation from 4.1.

## Question 5 — Second section, 20 points

- Concept: array halves and set-like membership, independent of element order.
- Constraint: receive an integer array and return `true` if every distinct value requirement implied by the first half is represented in the second half, and `false` otherwise.
- The document is ambiguous about duplicates but clearly states that ordering is irrelevant.
- Two one-row array examples illustrate `true` and `false` outcomes; no values or examples are reproduced.

## Question 6 — Third section, 20 points

**Item 6.1 — class interface**
- Concept: C# class design.
- Constraint: define a `Student` class with `id` (integer), `name` (string), and `avg` (double).

**Item 6.2 — accessors**
- Constraint: implement getter and setter operations for all three attributes.

**Item 6.3 — construct first object**
- Constraint: in the main operation, create a student named Musa; assign a random integer ID in the inclusive range 1–10 and an average of 97.

**Item 6.4 — construct second object**
- Constraint: create a student named Avseg; assign ID 33 and read the average from the user.

**Item 6.5 — construct third object and find the maximum**
- Constraint: read the third student's data from the user, construct its object, and print the name of the student with the highest average.
- Subparts 6.3–6.5 are main-operation/OOP construction tasks.

## Question 7 — Third section, 20 points

**Item 7.1 — class interface**
- Concept: C# class design for a rational number.
- Constraint: define a `Rational` class with integer `top` (numerator) and `bottom` (denominator).

**Item 7.2 — accessors**
- Constraint: implement getter and setter operations for both attributes.

**Item 7.3 — construct objects**
- Constraint: in the main operation, construct 3/4, -1/7, and the integer -5 as rational-number objects.

**Item 7.4 — trace and output**
- Concept: object construction, setter/getter sequencing, and console output.
- Constraint: trace the supplied constructor-method-style assignments and state the exact two printed rational values.

## Topic coverage

- Basics / arrays / loops / methods: present in Questions 2–5.
- Classes and OOP: present in Questions 6–7.
- Recursion: not present.
- Stack: not present.
- Queue: not present.
- Node: not present.
- BinNode / binary-node structures: not present.
