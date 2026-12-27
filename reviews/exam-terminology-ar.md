# Official Arabic terms in the Bagrut CS papers (Arabic versions)

Source: `docs/exam_arabic_899271/ar_2024–2026_899271.pdf`, `docs/exam_arabic_899381/ar_2023–2024_899381.pdf`
(extracted 27 Dec 2026). **Rule:** where the papers use a word, lessons and homework use the same word.
Where the papers never name a concept (it appears only as code), the lessons keep a teaching term
and tell students it will not appear as a word in the exam.

## 1. Terms the papers use (use exactly these)

| English | Official Arabic | Source |
|---|---|---|
| OOP (track) | برمجة موجّهة كائنات / مبادئ البرمجة الموجّهة كائنات | 371/381 2023 p1, 271 2026 p15 |
| inheritance | **توريث** («يجب الإشارة إلى توريث بواسطة السهم») | 271 2025 p16, 2026 p19 |
| hierarchy diagram | **مخطّط هرميّ** («ارسموا مخطّطًا هرميًّا») | 271 2025 p16 |
| containment | احتواء | 271 2025 p16 |
| interface | واجهة التطبيق | 381 2023 p14 |
| class headers and attributes | عناوين الفئات وصفاتها | 271 2026 p19 |
| class / object / attribute | فئة / كائن / صفة | all |
| method; main method | عمليّة; عمليّة رئيسيّة | all; 381 2024 p20 |
| internal / external method | عمليّة داخليّة / خارجيّة | 381 2023 p4 |
| constructor | عمليّة بنائيّة | all |
| receives / returns | تتلقّى / تُعيد | all |
| parameter | پارامتر | 381 2023 p5 |
| reference; reference type | **توجيه; نوع التوجيه** («نوع الكائن ونوع التوجيه وقيم الصفات») | 271 2026 p24, 381 2024 p7 |
| object diagram | مخطّط الكائنات | 271 2026 p15 |
| is / as | العمليّتان is وَ as | 381 2024 p23 |
| valid / invalid code | الكود سليم / غير سليم («إذا لم يكن الكود سليمًا، اشرحوا لماذا») | 271 2025–2026 |
| compile error | **خطأ برمجيّ** | 271 2026 p16 |
| output / input | مُخرَج / مُدخَل | all |
| code snippet | قطعة كود | 271 2026 |
| implement | طبّقوا (تطبيق) | all |
| queue; head / end of queue; element; size | دَوْر; رأس الدور / **نهاية الدور**; حدّ; كِبَر | 381 2023 p5, 271 2025 p4 |
| stack | راصّة | all |
| node; linked list | حلقة; سلسلة حلقات (also قائمة مرتبطة) | 381 2023 p6, 271 2026 p2 |
| binary tree; root; tree node; leaf; children | شجرة بيناريّة; جذر; عقدة; ورقة; أبناء | 381 2023 p8 |
| array; cell; index | مصفوفة; خليّة; مؤشّر | 381 2023 p3 |
| trace | **متابعة** («يجب عرض متابعة لتنفيذ العمليّة») and also تتبّعوا | 381 2023 p8, 2024 p9 |
| what does it do | اشرحوا ماذا تنفّذ العمليّة / ماذا تفعل العمليّة؟ | 381 2023 p8, 2024 p10 |
| time complexity | تعقيدات زمن تشغيل العمليّة; efficient = ناجع | 381 2023 p7 |
| types | من نمط صحيح / حقيقيّ / نصّ / رمز / بوليانيّ | all |

## 2. Concepts the papers never name (teaching terms; keep, but tell students)

الفئة الأساس، الفئة الوارثة، محميّ (protected)، إعادة تعريف (override)، عمليّة افتراضيّة (virtual)،
تحميل زائد (overload)، تعدّد الأشكال، تحويل صريح (casting)، تحويل إلى أعلى/أسفل، الاستدعاء الذاتي (recursion),
القمّة (stack top). In the exam these appear only as C# keywords in the code.

## 3. Changes applied (27 Dec 2026)

- OOP lessons D18–D24, the OOP homework sheets and `oop-track-brief.md`:
  الوراثة → التوريث · مخطّط الهرمية → المخطّط الهرميّ · نوع التوجيهة/التوجيهة → نوع التوجيه/التوجيه ·
  البرمجة الموجّهة للكائنات → البرمجة الموجّهة كائنات · خطأ ترجمة → خطأ برمجيّ ·
  traces mention «متابعة» · a note that the teaching terms of section 2 are not exam words.
- Basics and DS lessons B01–D17, their banks and homework sheets (27 Dec 2026): توجيهة → توجيه (grammar adjusted
  sentence by sentence), الذيل → نهاية الدور (queue; list ends became «نهاية القائمة»; «الاستدعاء الذيلي» = tail recursion kept),
  خطأ ترجمة → خطأ برمجيّ, تعقيد زمن التشغيل → تعقيدات زمن التشغيل, «متابعة» mentioned in the trace lessons (B09–B12, D01, D17),
  track names in D17 as in the paper (ألغوريثمات، موديلات حسابيّة، برمجة موجّهة كائنات).
- Glossary for students: `docs/مصطلحات.html` (old tables + new OOP table; print to PDF to replace `docs/مصطلحات.pdf`).
