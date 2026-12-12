# Arabic terminology — the Bagrut glossary (Hebrew ↔ Arabic ↔ English)

**Rule #1:** use *these* Arabic terms, not alternatives. Students will meet them in the Arabic-language exam.
**Rule #2:** first time a term appears in a lesson → Arabic **plus English in brackets**, via
`<span class="term">راصة<span class="en">Stack</span></span>`. After that, Arabic alone (English in code/diagrams is fine).
**Rule #3:** never copy Arabic out of `tools/extract_pdfs.py` text — extraction corrupts letters (ي→ر/ت). The table below was
transcribed from the *rendered page image* of `docs/cs-terms-langs.pdf` (`python -I tools/pdf_page.py docs/cs-terms-langs.pdf 1`).

## A. Official terms (from `docs/cs-terms-langs.pdf`, verified visually)

| English | עברית | العربية |
|---|---|---|
| Array | מערך | مصفوفة |
| class | מחלקה | فئة |
| function / method | פעולה | عملية |
| object | עצם / עצמים | كائن / كائنات |
| property / attribute | תכונות | صفات |
| constructor | פעולה בונה | عملية بنائية |
| type | טיפוס | نمط |
| data structure | מבני נתונים | هياكل معطيات / مباني معطيات |
| Queue | תור | دور |
| Stack | מחסנית | راصة |
| Binary Tree | עץ בינארי | شجرة بينارية |
| Node | חוליה | حلقة |
| Node list (chain of nodes) | שרשרת חוליות | سلسلة حلقات |
| linked list | רשימה מקושרת | قائمة مترابطة |
| element | איבר | حد |
| not empty | לא ריקה | ليست فارغة |
| recursive operation | פעולה רקורסיבית | عملية تراجعية |
| recursive solution | פתרון רקורסיבי | حل تراجعي |
| loop | לולאה | حلقة تكرار |
| scan | סריקה | مسح |
| entry assertion (precondition) | טענת כניסה | ادعاء الدخول |
| exit assertion (postcondition) | טענת יציאה | ادعاء الخروج |
| operator | אופרטור | عامل |
| logical expression | ביטוי לוגי | تعبير منطقي |
| boolean expression | בוליאני | تعبير بولياني / منطقي |
| Index | אינדקס | مؤشر |
| Reference / Pointer | הפניה | توجيهة ⚠ |
| Instance | מופע | ظهور |
| purpose of the operation | מטרת הפעולה | هدف العملية |
| (runtime) Complexity | סיבוכיות זמן ריצה | تعقيدات زمن التشغيل |
| Node (Vertex) in a tree | צומת בעץ | عقدة في الشجرة |
| Root | שורש | جذر |
| Branch | הסתעפות בעץ | تفرعات في الشجرة |
| Leaf | עלה | ورقة |
| Level | רמה | مستوى |
| Path | מסלול | مسار |
| Sub-Tree | תת עץ | شجرة فرعية |
| Left-Child | בן שמאלי | ابن ايسر |
| Right-Child | בן ימני | ابن ايمن |
| Pre-Order | סריקה תחילית | المسح الاولي |
| In-Order | סריקה תוכית | المسح الداخلي |
| Post-Order | סריקה סופית | المسح النهائي |
| BFS: Breadth-First-Search | חיפוש לרוחב | المسح العرضي |
| DFS: Depth-First-Search | חיפוש לעומק | المسح للعمق |

⚠ `توجيهة`: the PDF glyph is `توجيها` (reads like ـها); the grammatical form is feminine `توجيهة`. **Confirm with the teacher.**

### Traps (the glossary overloads words — handle deliberately)
1. **«حلقة»** = *Node* (data structures) **and** the glossary writes loop as **«حلقة تكرار»**. ⇒ In `basics` always write
   «حلقة تكرار» (or `for`/`while` loop by name). In `ds` «حلقة» alone = Node; for loops say «حلقة تكرار» every time.
2. **«عملية»** = both *function* and *method*. Use «عملية» for both; say «عملية خارجية (static)» when it matters.
3. **«مؤشر»** = *Index* (array index), not pointer. A pointer/reference is **«توجيهة»**. Never write «مؤشر» for a reference.
4. **«قائمة مترابطة»** (linked list) vs «سلسلة حلقات» (the chain itself): both are in the glossary — introduce linked list as
   «قائمة مترابطة (سلسلة حلقات)» then use «القائمة».
5. **«نمط»** = *type* (`int` is a «نمط»). Don't use «نوع» as a technical term (fine in plain speech).
6. «المسح» family (scan): Pre/In/Post/BFS/DFS are all «مسح …». Always give the English abbreviation next to it in slides.

## B. Proposed terms — NOT in the official PDF. **Teacher verified this file (2026-12-08): terms are approved.** Terms coined later by build agents are listed in the lesson reports; keep this table in sync.

Use these consistently, collect any the teacher changes here, and keep this table updated (it is the single source of truth).

| English | Proposed Arabic | Note |
|---|---|---|
| variable | متغيّر | |
| integer / `int` | عدد صحيح | |
| `double` | عدد عشري | |
| character / `char` | رمز | |
| string |   نص | |
| boolean value | قيمة بوليانية | spelling **بولياني** (official: «تعبير بولياني / منطقي» — the PDF text layer reads `بوليان ي`; an earlier draft of this file wrongly wrote بوليني) |
| condition | شرط | |
| assignment | إسناد (تعيين) | |
| program / algorithm | برنامج / خوارزمية | |
| compile / run | ترجمة / تشغيل | |
| parameter | بارامتر | |
| return value | قيمة مُرجَعة | |
| call (a method) | استدعاء | |
| trace table | جدول تتبّع | exam wording is «טבלת מעקב» |
| counter / accumulator | عدّاد / مُجمِّع | |
| base case / stopping condition | شرط التوقّف | |
| call stack | راصة الاستدعاءات | |
| encapsulation | تغليف | «הכמסה» |
| private / public | خاص / عام | keep the C# keyword in code |
| getter / setter | عملية قراءة (Get) / عملية كتابة (Set) | |
| copy constructor | عملية بنائية ناسخة | |
| static | خارجية (static) | |
| exam paper (שאלון) | نموذج | e.g. «نموذج 899371» |
| sorting / searching | تصنيف / بحث | |
| null | null (لا شيء) | keep `null` in code |
| exception | استثناء (خطأ في زمن التشغيل) | |
| complexity big-O | رتبة النمو O(n) | intuitive only |
| data structure (singular) | مبنى المعطيات | singular of the glossary's «مباني معطيات»; used in D09 — *pending teacher confirmation* |
| dynamic (structure) | ديناميكي | from the teacher's Node material; used in D09 — *pending teacher confirmation* |

## C. Language/style rules for Arabic text
- Modern Standard Arabic, simple short sentences, classroom tone (second person plural «لاحظوا»، «تتبّعوا»، «اكتبوا»).
- Western digits `0-9` (as in the exams). Code, identifiers, operators, output: English, LTR, in `<pre class="code">` / `<code class="i">`.
- Wrap any inline English/code in Arabic sentences with `class="en"` / `code.i` so punctuation doesn't jump (bidi).
- Student names/contexts: familiar and neutral (أحمد، ليلى، سلمى، يوسف؛ شيكل/نقاط/علامات/أسعار). Avoid anything culturally sensitive.
- Add full tashkeel (diacritics) only where ambiguity is possible (e.g. «مُرجَع»).
