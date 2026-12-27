# OOP track (paper 899271, Chapter 2): plan and builder brief

Decided by the teacher on 27 Dec 2026: the students take the **OOP (תכנות מונחה עצמים / البرمجة الموجّهة كائنات) track** of paper 899271, Chapter 2
(about 50 points: answer 2 of the 3 questions Q10–Q12, 25 points each). Lessons D18–D24 make up unit `ds-7`.

## 1. What the exam asks (from 271 summer 2025, 2025B, 2026, 2026B, C# versions)

| Exam question | Skill | Typical task |
|---|---|---|
| **Q10** design (25) | Build a class hierarchy from a story | (a) draw the hierarchy (inheritance arrow; containment marked separately), write class headers and fields; (b) write a method in a "container" class (e.g. `Orchestra` with `Musician[] arrM` + `count`) that scans an array of base-type references and uses `is` + a cast; (c) insert into an array kept "ordered by type" |
| **Q11a** constructors (≈9) | `base(...)`, `this(...)`, `protected`, `static` counter, `override ToString` | given code + its output, write the constructors and `ToString` so that exactly that output is printed |
| **Q11b** hierarchy deduction (≈8) | upcasting / downcasting rules | given lines like `C c1 = new B(); A a1 = new C();` that compile and run, decide which of 6 hierarchy diagrams are possible; then a cast `D d1 = (D)a3;` that also runs: does it change the answer? |
| **Q11c** reverse engineering (≈8) | access modifiers, `virtual`, `static`, overloads | given the derived class `BBB : AAA` code, write the fields and method headers that `AAA` must have so `BBB` compiles |
| **Q12** trace (25) | overloading vs overriding, reference type vs object type, casts | table of objects (object type, reference type, field values), then "what does each line print", e.g. `ab.Func((B)ab)` |

Not in any paper: `abstract`, interfaces, properties, generics of own classes, `sealed`. Seen once: `Equals(object)` override with `is` (2025).

## 2. Lesson plan (unit `ds-7`: «المسار: البرمجة الموجّهة كائنات (الفصل الثاني)»)

| ID | File | Topic | Exam link |
|---|---|---|---|
| D18 | `d18-inheritance.html` | التوريث: فئة أساس وفئة وارثة. `class Car : Vehicle`, «is-a» vs «has-a», `protected`, constructors with `: base(...)`, order of constructor execution, hierarchy diagrams (inheritance arrow vs containment) | Q10a, Q11a |
| D19 | `d19-override.html` | إعادة التعريف: `virtual` / `override`, `base.Method()`, `override ToString()`, `Console.WriteLine(obj)`, `static` fields shared by all objects (counters) | Q11a |
| D20 | `d20-reference-types.html` | نوع التوجيه ونوع الكائن: upcasting (implicit), downcasting (cast), compile error vs `InvalidCastException`, `is`, deducing a hierarchy from legal lines, `Equals(object)` override | Q11b |
| D21 | `d21-polymorphism-trace.html` | تتبّع تعدّد الأشكال: overload vs override, the C# resolution rules (section 4), exam trace tables | Q12 |
| D22 | `d22-design-hierarchy.html` | تصميم هرمية من نصّ: hierarchy + headers + fields, container class with an array of base references, methods using `is` + cast, array kept ordered by type | Q10 |
| D23 | `d23-reverse-engineering.html` | من الفئة الوارثة إلى الأساس: infer base-class fields/headers/access modifiers; write constructors and `ToString` that produce a given output | Q11a, Q11c |
| D24 | `d24-oop-exam-workshop.html` | ورشة امتحان: الفصل الثاني (OOP). Three original Q10/Q11/Q12-style questions with full solutions, time plan, common mistakes | all |

## 3. Shared conventions (all builders MUST follow)

- **Format:** copy `.claude/skills/build-lesson/assets/lesson-template.html`; components per `.claude/skills/build-lesson/references/components.md`; pedagogy per `pedagogy.md`.
  **Hard limit: 26 slides per deck** (teachers complained the old decks were too long). Enrichment slides get `<span class="tag">متقدّم</span>` in the `<h2>`.
- **Metadata:** `lesson:track` = `ds`, `lesson:unit` = `ds-7`, `lesson:order` = 18..24, `lesson:id` = D18..D24. Title pill: «نموذج 899271 · الفصل الثاني».
- **Prerequisites:** all basics (classes B20–B22: private fields, Get/Set methods, constructors, copy constructor, `this(...)`, arrays of objects) and all DS lessons. A lesson may rely only on lessons with a smaller ID (D18 < D19 < …).
- **C# style:** Allman braces; PascalCase methods; fields `private` or `protected` (never public, except when an exam-style trace question deliberately uses `public int num` like the real paper); Get/Set as methods (`GetName()`, `SetName(string n)`), **no C# properties**. No `abstract`, interfaces, `sealed`, `new` method hiding, LINQ, `List<T>`.
- **Running example for D18–D20:** `Vehicle` (protected `string plate`, protected `int wheels`; private `static int count`) → `Car : Vehicle` (private `int seats`) and `Truck : Vehicle` (private `double load`); `Garage` *contains* `Vehicle[] arr` + `int count` (containment, not inheritance). D21 uses exam-style `A / B / C` classes; D22 a new story (not music/orchestra, which is the real 2026 paper); D23 `AAA / BBB`-style.
- **Diagrams:** inheritance = arrow from the derived class to the base class (as in the exam); containment drawn differently (e.g. a line with a diamond/«يحتوي» label at the container). Draw with inline SVG or the deck's boxes; keep it simple.
- **Arabic terms** (source of truth: `reviews/exam-terminology-ar.md`, taken from the Arabic exam papers).
  Exam words (use exactly these):
  | English | Arabic (exam) | Hebrew (exam) |
  |---|---|---|
  | OOP track | البرمجة الموجّهة كائنات | תכנות מונחה עצמים |
  | inheritance | التوريث / توريث | ירושה |
  | containment (has-a) | الاحتواء | הכלה |
  | hierarchy diagram | المخطّط الهرميّ («ارسموا مخطّطًا هرميًّا») | תרשים היררכיה |
  | class headers and attributes | عناوين الفئات وصفاتها | |
  | reference; reference type / object type | توجيه; نوع التوجيه / نوع الكائن | הפניה; טיפוס ההפניה / טיפוס העצם |
  | valid / invalid code | الكود سليم / غير سليم («إذا لم يكن سليمًا، اشرحوا لماذا») | |
  | compile error | خطأ برمجيّ | |
  | trace | متابعة («يجب عرض متابعة») | מעקב |
  | is / as | العمليّتان is وَ as | |

  Teaching terms (the papers never name them; they appear only as C# keywords in the code; tell students so):
  | English | Arabic (teaching) | Hebrew |
  |---|---|---|
  | base class / derived class | الفئة الأساس / الفئة الوارثة | מחלקת בסיס / מחלקה יורשת |
  | protected | محميّ | מוגן (protected) |
  | override / virtual | إعادة تعريف (override) / عملية افتراضية (virtual) | דריסה |
  | overload | تحميل زائد | העמסה |
  | polymorphism | تعدّد الأشكال | רב־צורתיות |
  | upcasting / downcasting / cast | تحويل إلى أعلى / تحويل إلى أسفل / تحويل صريح (casting) | המרה |

## 4. C# rules that traces must respect (verify every output against these)

1. **Constructors:** the base constructor always runs first. `: base(args)` picks it; if omitted, the base's parameterless constructor is called (compile error if the base has none). `: this(args)` chains inside the same class. Field initialisers run before the constructor body.
2. **Static fields** belong to the class: one copy shared by all objects (and by derived classes). A counter incremented in a constructor counts every object created, including objects of derived classes whose constructors call that base constructor.
3. **Assignments:** `Base b = new Derived();` is fine (implicit upcast). `Derived d = b;` is a **compile error**. `Derived d = (Derived)b;` compiles if `Derived` derives from the static type of `b`; at run time it throws **`InvalidCastException`** if the object is not a `Derived` (or a subclass). A cast between unrelated classes is a compile error.
4. **`is`:** `x is T` is true when the object's run-time type is `T` or derives from `T` (false for `null`).
5. **Method call resolution = two stages.**
   - **Compile time (overload resolution)** uses the **static (reference) types** of the target and of the arguments. The candidates are the methods accessible through the reference type. **C# rule:** if the reference type itself *declares* (not via `override`) an applicable method, methods from base classes are not considered. `override` declarations count as belonging to the class that first declared the `virtual` method. Among the candidates, the best match by argument conversion wins; an exact type beats a conversion to a base type.
   - **Run time:** if the chosen method is `virtual`, the most-derived `override` in the **object's** run-time type runs; a non-virtual method runs exactly as chosen.
   - Example from the 2026 paper's style: `A` has `int Func(int)` and `virtual int Func(B)`; `B : A` declares `int Func(A)`. Through a `B` reference, `b.Func(someB)` picks **`B.Func(A)`** (declared in `B`, applicable) even though `A.Func(B)` is a closer match. Through an `A` reference to a `B` object, only `A`'s methods are candidates.
   - Keep traces small and re-derive each line from these rules twice. If unsure, simplify the example.
6. **`Console.WriteLine(obj)`** calls `obj.ToString()`, which is virtual: the most-derived `override` runs. `base.ToString()` inside an override calls the parent's version.
7. **`protected`** members are accessible in the class and in derived classes, not from outside (e.g. not from `Main` in another class).
8. A derived class **inherits** all fields (private ones exist but are not accessible by name in the derived class: use `protected` or Get methods).

## 5. Status

- [x] D18–D24 decks built 27 Dec 2026 (25, 26, 26, 25, 21, 26, 29 slides) and listed on the index (unit `ds-7`).
  No compiler was available, so examples were traced by hand. The trickiest overload-resolution traces
  (D21 exam Q2 + homework, D24 practice 3) were re-checked by hand against §4.5 and are correct.
  **Still compile everything before teaching** (`tools/verify/run.ps1`) and run `?check` for overflow
  (dense slides reported: D18 s20/25, D19 s21–23/26, D21 s11/16/20/25, D22 homework, D23 s7/22/26, D24 s13/18/21/28).
- [x] Running example unified in D18–D20: `Truck(string plate, double load) : base(plate, 6)`; ToString =
  `plate (wheels wheels)`, Car adds `, N seats`, Truck adds `, load L` (all dependent outputs recomputed).
- [x] Compiler error codes removed from D18, D19, D20, D22, D23 (now «خطأ برمجيّ: …»; run-time errors by exception name).
- [x] Homework sheets D18–D23 in `site/homework/` (linked from the index). The D21 sheet's overload-resolution
  answers were re-checked by hand against §4.5 (Q1, Q4, Q5, Q6, Q9, Q10): all correct.
- [x] Arabic terms aligned with the exam papers (27 Dec 2026, see `exam-terminology-ar.md`): D18–D24 now use
  توريث، المخطّط الهرميّ، نوع التوجيه، البرمجة الموجّهة كائنات، خطأ برمجيّ، الكود سليم/غير سليم، متابعة؛
  D18 slide 3 notes which words are teaching terms only.
