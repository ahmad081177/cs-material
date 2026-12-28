window.UNITS = [
 {
  "id": "basics-1",
  "track": "basics",
  "no": 1,
  "title": "البداية: البرنامج والمتغيّرات والعمليات"
 },
 {
  "id": "basics-2",
  "track": "basics",
  "no": 2,
  "title": "النصوص والدوال الرياضية"
 },
 {
  "id": "basics-3",
  "track": "basics",
  "no": 3,
  "title": "الشروط (if)"
 },
 {
  "id": "basics-4",
  "track": "basics",
  "no": 4,
  "title": "حلقات التكرار وجدول التتبّع"
 },
 {
  "id": "basics-5",
  "track": "basics",
  "no": 5,
  "title": "العمليات الخارجية (static methods) وتطبيقها: مونتي كارلو"
 },
 {
  "id": "basics-6",
  "track": "basics",
  "no": 6,
  "title": "المصفوفات: الحلقات المتداخلة، الخوارزميات، التصنيف والبحث"
 },
 {
  "id": "basics-7",
  "track": "basics",
  "no": 7,
  "title": "الفئات والكائنات"
 },
 {
  "id": "basics-8",
  "track": "basics",
  "no": 8,
  "title": "مواضيع متقدّمة: switch والمصفوفات الثنائية"
 },
 {
  "id": "basics-9",
  "track": "basics",
  "no": 9,
  "title": "التحضير للامتحان"
 },
 {
  "id": "ds-1",
  "track": "ds",
  "no": 1,
  "title": "الاستدعاء الذاتي (Recursion)"
 },
 {
  "id": "ds-2",
  "track": "ds",
  "no": 2,
  "title": "الكفاءة (Big-O) وتطبيقها: فيبوناتشي وأكرمان"
 },
 {
  "id": "ds-3",
  "track": "ds",
  "no": 3,
  "title": "الراصة Stack والدور Queue"
 },
 {
  "id": "ds-4",
  "track": "ds",
  "no": 4,
  "title": "سلسلة الحلقات Node والقوائم المترابطة"
 },
 {
  "id": "ds-5",
  "track": "ds",
  "no": 5,
  "title": "الأشجار البينارية BinNode"
 },
 {
  "id": "ds-6",
  "track": "ds",
  "no": 6,
  "title": "التحضير للامتحان"
 },
 {
  "id": "ds-7",
  "track": "ds",
  "no": 7,
  "title": "المسار: البرمجة الموجّهة كائنات (الفصل الثاني)"
 }
];
window.LESSONS = [
 {
  "file": "lessons/basics/b01-intro.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 1,
  "id": "B01",
  "title": "مقدّمة: الخوارزميات وأول برنامج",
  "summary": "ما هي الخوارزمية؟ كيف نحوّلها إلى برنامج؟ أول برنامج بلغة C# وأنواع الأخطاء.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b02-variables.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 2,
  "id": "B02",
  "title": "المتغيّرات وأنماط المعطيات",
  "summary": "المتغيّر كصندوق في الذاكرة، الأنماط int و double و char و string و bool، الإسناد والتتبّع، التبديل، المدى، والتحويل بين int و double.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b03-operators.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 3,
  "id": "B03",
  "title": "العمليات الحسابية والعوامل",
  "summary": "العوامل + - * / %، الأولويات والأقواس، استعمالات القسمة والباقي (زوجي/فردي، أرقام العدد، الدقائق والثواني)، العوامل المركّبة و ++ و --، وتتبّع التعابير.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b04-input-output.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 4,
  "id": "B04",
  "title": "الإدخال والإخراج",
  "summary": "Write و WriteLine، دمج النصوص والأعداد، النص المُقحَم $، الرموز الخاصة، قراءة المعطيات بـ ReadLine وتحويلها بـ int.Parse و double.Parse، وبرامج كاملة تقرأ وتحسب.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b05-strings.html",
  "track": "basics",
  "unit": "basics-2",
  "order": 5,
  "id": "B05",
  "title": "السلاسل النصية (string)",
  "summary": "النص كسلسلة من الرموز: Length وفهرس الرمز s[i] وIndexOf وLastIndexOf وContains والدمج والمقارنة، وToUpper وToLower للمقارنة بدون حالة، ثم Substring وحلقة على النص (متقدّم).",
  "minutes": 50
 },
 {
  "file": "lessons/basics/b06-math-random.html",
  "track": "basics",
  "unit": "basics-2",
  "order": 6,
  "id": "B06",
  "title": "الدوال الرياضية و Random",
  "summary": "فئة Math: PI وMax وMin وAbs وPow وSqrt وRound (وأنماط الإرجاع)، وتوليد الأعداد العشوائية بـ Random: Next وNextDouble وبناء المجالات.",
  "minutes": 50
 },
 {
  "file": "lessons/basics/b07-conditions.html",
  "track": "basics",
  "unit": "basics-3",
  "order": 7,
  "id": "B07",
  "title": "الشروط: bool و if",
  "summary": "النمط bool، عوامل المقارنة والمنطق وجداول الصحّة، if وelse وelse if والشروط المتداخلة، نفي الشروط، أنماط شائعة وأخطاء امتحانية (= و ==، الفاصلة بعد if، مقارنة double).",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b08-math-problems.html",
  "track": "basics",
  "unit": "basics-3",
  "order": 8,
  "id": "B08",
  "title": "مسائل رياضية بالشروط",
  "summary": "نحلّ مسائل رياضية بـ if/else والدوال الرياضية: فيثاغورس، أنواع المثلثات، المعادلة التربيعية، السنة الكبيسة، الترتيب، الشرائح والخصومات، وتصميم الاختبارات.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b08x-bank-basics.html",
  "track": "basics",
  "unit": "basics-3",
  "order": 8,
  "id": "B08X",
  "title": "بنك تمارين: المتغيّرات والعمليات والنصوص والشروط (B01–B08)",
  "summary": "59 تمرينًا مصنّفة بمستويات الصعوبة (سهل / متوسط / صعب / تحدٍّ) على المتغيّرات والعمليات والإدخال والنصوص والدوال الرياضية والشروط، مع حلول مجرّبة.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b09-for-loop.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 9,
  "id": "B09",
  "title": "حلقة التكرار for",
  "summary": "حلقة for بالتفصيل: بنيتها، العدّ للأمام والخلف، الخطوات، المجموع والجداء، العدّ بشرط، أخطاء الحدّ، وجداول التتبّع وأسئلة الامتحان.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b10-while-break.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 10,
  "id": "B10",
  "title": "حلقة while و break",
  "summary": "حلقة while عندما لا نعرف عدد التكرارات: القراءة حتى قيمة منهية، مرشّح الإدخال، break، حلقات الأرقام (عدّ/جمع/عكس)، وتتبّع while في الامتحان، مع do-while وأسئلة عكسية.",
  "minutes": 65
 },
 {
  "file": "lessons/basics/b11-loop-algorithms.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 11,
  "id": "B11",
  "title": "خوارزميات كلاسيكية بالحلقات",
  "summary": "العدّاد والمُجمِّع والأكبر/الأصغر والراية وتفكيك الأرقام، ثم فيبوناتشي والأعداد الأولية والمثالية وأرمسترونغ وقاسم المشترك الأكبر.",
  "minutes": 65
 },
 {
  "file": "lessons/basics/b12-trace-tables.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 12,
  "id": "B12",
  "title": "جدول التتبّع: المهارة الأهم في الامتحان",
  "summary": "تقنية جدول التتبّع خطوة خطوة: حلقات for وwhile وتفكيك الأرقام وشروط متداخلة ومتغيّران متفاعلان، وأسئلة «جدوا دخلًا» و«ما هدف الشيفرة» مع عشرة تمارين متدرّجة، والقيم الحدّية، وأنماط كولاتز و rev = rev*10 + d.",
  "minutes": 65
 },
 {
  "file": "lessons/basics/b12x-bank-loops.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 12,
  "id": "B12X",
  "title": "بنك تمارين: الحلقات وخوارزميات الأرقام",
  "summary": "بنك من 71 تمرينًا مصنّفًا بالصعوبة على حلقات for وwhile وbreak، وأرقام العدد، والأوليّة والقواسم، والرايات، والتتبّع، مع حلول مجرَّبة.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b13-static-methods.html",
  "track": "basics",
  "unit": "basics-5",
  "order": 13,
  "id": "B13",
  "title": "العمليات الخارجية (static methods)",
  "summary": "العمليات الخارجية: الأنواع الأربعة، الاستدعاء وتدفّق التنفيذ، البارامترات والقيمة المُرجَعة، تمرير بالقيمة، عمليات مساعِدة، وكتابة عملية من نصّ المسألة.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b14-monte-carlo-pi.html",
  "track": "basics",
  "unit": "basics-5",
  "order": 14,
  "id": "B14",
  "title": "طريقة مونتي كارلو: حساب π والمساحات بالرمي العشوائي",
  "summary": "قصة مونتي كارلو، تقدير مساحة شكل غير منتظم بالنقاط العشوائية، ثم تقدير π بدائرة داخل مربع وبرنامج بـ Random.",
  "minutes": 50
 },
 {
  "file": "lessons/basics/b15-arrays-1d.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 15,
  "id": "B15",
  "title": "المصفوفات أحادية البعد",
  "summary": "المصفوفة: صفّ من الخانات باسم واحد. الإنشاء، المؤشّر، التمرير بـ for و foreach، المصفوفة كتوجيه (reference)، وتمريرها إلى العمليات.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b16-nested-loops.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 16,
  "id": "B16",
  "title": "حلقة تكرار داخل حلقة تكرار",
  "summary": "الحلقات المتداخلة: كيف تُنفَّذ، عدّ مرات التنفيذ، جداول التتبّع، رسم الأشكال، الأزواج، التكرارات في المصفوفة.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b17-array-algorithms.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 17,
  "id": "B17",
  "title": "خوارزميات على المصفوفات",
  "summary": "المجموع والمعدّل، الأكبر ومؤشّره، العدّ، البحث الخطّي، المعكوس، الإزاحة، المقارنة، الإدراج والحذف، وأسئلة بأسلوب الامتحان.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b18-index-arrays.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 18,
  "id": "B18",
  "title": "مصفوفة العدّ (مصفوفة المؤشّرات)",
  "summary": "مصفوفة يكون فيها المؤشّر هو القيمة: عدّ العلامات والأرقام والحروف، الأكثر تكرارًا، الناقص والمكرّر، التبديل (permutation).",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b19-sorting-searching.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 19,
  "id": "B19",
  "title": "التصنيف والبحث: تصنيف الفقاعات",
  "summary": "تصنيف الفقاعات (Bubble sort) خطوة بخطوة مع التتبّع والتعقيد، ومراجعة البحث الخطّي، ثم البحث الثنائي والتصنيف بالإدراج ودمج مصفوفتين مرتّبتين (متقدّم).",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b19x-bank-methods-arrays.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 19,
  "id": "B19X",
  "title": "بنك تمارين: العمليات والمصفوفات والتصنيف والبحث",
  "summary": "بنك من 59 تمرينًا مدرّجًا بالصعوبة (سهل، متوسط، صعب، تحدٍّ) على العمليات الخارجية والمصفوفات وخوارزميات المصفوفات ومصفوفات العدّ والتصنيف والبحث، مع حلول مجرَّبة.",
  "minutes": 90
 },
 {
  "file": "lessons/basics/b20-classes-1.html",
  "track": "basics",
  "unit": "basics-7",
  "order": 20,
  "id": "B20",
  "title": "الفئات I: كائنات وصفات",
  "summary": "ما هي الفئة والكائن؟ الصفات الخاصة، التغليف، عمليات القراءة والكتابة Get/Set، عمليات الفئة، التوجيهات، null.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b21-classes-2-constructors.html",
  "track": "basics",
  "unit": "basics-7",
  "order": 21,
  "id": "B21",
  "title": "الفئات II: العمليات البنائية",
  "summary": "العملية البنائية: الافتراضية، بالبارامترات، الناسخة، واستدعاء عملية بنائية أخرى. التحقّق من القيم، العمليات الخاصة، تصميم فئة.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b22-complex-classes.html",
  "track": "basics",
  "unit": "basics-7",
  "order": 22,
  "id": "B22",
  "title": "فئات مركّبة: مصفوفة كائنات وفئات فيها مصفوفة أو كائن",
  "summary": "مصفوفة كائنات، فئة فيها مصفوفة، فئة فيها كائن من فئة أخرى، النسخ السطحي والعميق، وأسئلة الفصل الثاني.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b23-switch.html",
  "track": "basics",
  "unit": "basics-8",
  "order": 23,
  "id": "B23",
  "title": "تعليمة switch",
  "summary": "تعليمة switch (متقدّم): case وbreak وdefault، تجميع الحالات، الفرق عن if/else if، التحويل بين الاثنتين، وقائمة خيارات صغيرة.",
  "minutes": 45
 },
 {
  "file": "lessons/basics/b24-arrays-2d.html",
  "track": "basics",
  "unit": "basics-8",
  "order": 24,
  "id": "B24",
  "title": "المصفوفات ثنائية البعد",
  "summary": "مصفوفات ثنائية البعد: التصريح والتهيئة، GetLength، المسح بحلقتين متداخلتين، المجاميع والقطر والتحويل (transpose)، foreach، وتمريرها إلى العمليات.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b24x-bank-switch-2d-nested.html",
  "track": "basics",
  "unit": "basics-8",
  "order": 24,
  "id": "B24X",
  "title": "بنك تمارين: switch والمصفوفات الثنائية والحلقات المتداخلة",
  "summary": "59 تمرينًا مصنّفة (سهل / متوسط / صعب / تحدٍّ) على switch والمصفوفات الثنائية والحلقات المتداخلة، بحلول مجرَّبة، لتوزيعها واجبًا بيتيًا.",
  "minutes": 90
 },
 {
  "file": "lessons/basics/b25-exam-workshop.html",
  "track": "basics",
  "unit": "basics-9",
  "order": 25,
  "id": "B25",
  "title": "ورشة امتحان: نموذج 899371",
  "summary": "بنية النموذج وخطة الوقت وأسلوب كل نوع سؤال، أخطاء النقاط الضائعة، وأربعة أسئلة تدريبية كاملة بحلولها.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b25x-bank-classes-simulation.html",
  "track": "basics",
  "unit": "basics-9",
  "order": 25,
  "id": "B25X",
  "title": "بنك تمارين: الفئات والعمليات البنائية والمحاكاة وأسئلة بنمط الامتحان",
  "summary": "68 تمرينًا مصنّفًا بالمستوى (سهل ← تحدٍّ) على الفئات والعمليات البنائية والفئات المركّبة ومحاكاة مونتي كارلو ومسائل على نمط الامتحان، كلّها بحلول مجرّبة.",
  "minutes": 90
 },
 {
  "file": "lessons/basics/b26-string-algorithms.html",
  "track": "basics",
  "unit": "basics-9",
  "order": 26,
  "id": "B26",
  "title": "خوارزميات على النصوص ومصفوفات النصوص",
  "summary": "المرور على نصّ رمزًا رمزًا، فحص نوع الرمز (حرف صغير/كبير/رقم) و c - '0'، العدّ بشرط، بناء نصّ جديد (عكس، تصفية، تبديل الحالة)، مقارنة نصّين خليّة بخليّة و«بول وإصابة» بمصفوفة عدّ، المتناظر بمؤشّرين، قواعد الأنماط، ومعالجة مصفوفة نصوص وعمليّة تُعيد string[] جديدة، مع أسئلة بأسلوب الامتحان.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d01-recursion-1.html",
  "track": "ds",
  "unit": "ds-1",
  "order": 1,
  "id": "D01",
  "title": "الاستدعاء الذاتي (Recursion) I: الفكرة والتتبّع",
  "summary": "الاستدعاء الذاتي I: عملية تستدعي نفسها، شرط التوقّف والخطوة التراجعية، راصة الاستدعاءات، وتتبّع f(n) ← f(n-1) بجدول.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d02-recursion-2.html",
  "track": "ds",
  "unit": "ds-1",
  "order": 2,
  "id": "D02",
  "title": "الاستدعاء الذاتي (Recursion) II: الأرقام والقوى والاتجاهان",
  "summary": "الاستدعاء الذاتي II: عدد الأرقام ومجموعها، المضروب والقوى، الطباعة قبل الاستدعاء وبعده (الذهاب والإياب)، الاستدعاء الذيلي والمُجمِّع، وعمليات void مقابل عمليات تعيد قيمة.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d03-recursion-3.html",
  "track": "ds",
  "unit": "ds-1",
  "order": 3,
  "id": "D03",
  "title": "الاستدعاء الذاتي (Recursion) III: المصفوفات، البحث الثنائي، والاستدعاء المتبادل",
  "summary": "الاستدعاء الذاتي III: عمليات تراجعية على المصفوفات (مجموع، أكبر عنصر، بحث، تناظر، بحث ثنائي)، الاستدعاء المتبادل Foo وGoo، وعمليات فيها شروط وحلقات تكرار. (فيبوناتشي وأكرمان في الدرس D05.)",
  "minutes": 50
 },
 {
  "file": "lessons/ds/d04-big-o.html",
  "track": "ds",
  "unit": "ds-2",
  "order": 4,
  "id": "D04",
  "title": "مقدّمة في الكفاءة: تعقيدات زمن التشغيل (Big-O)",
  "summary": "كيف نقيس سرعة الخوارزمية دون ساعة؟ عدّ الخطوات، الرتب O(1) و O(log n) و O(n) و O(n²)، أفضل وأسوأ حالة، التعقيد في الحلقات المتداخلة والاستدعاء الذاتي، وأسئلة «ما تعقيدات زمن التشغيل للعملية؟» في الامتحان.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d05-fibonacci-ackermann.html",
  "track": "ds",
  "unit": "ds-2",
  "order": 5,
  "id": "D05",
  "title": "فيبوناتشي وأكرمان: من قصة الأرانب إلى الأعداد الهائلة",
  "summary": "الاستدعاء المزدوج: قصة فيبوناتشي والأرانب، فيبوناتشي في الطبيعة وجسم الإنسان، المعادلة المباشرة بالنسبة الذهبية، شجرة استدعاءات Fib(5) وFib(10) وعددها الهائل، ثم أكرمان: نمو فلكي ولا معادلة بسيطة، وعدد الاستدعاءات وعمق الراصة.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d05x-bank-recursion-bigo.html",
  "track": "ds",
  "unit": "ds-2",
  "order": 5,
  "id": "D05X",
  "title": "بنك تمارين: التراجع والتعقيد (Big-O)",
  "summary": "بنك من 66 تمرينًا مصنّفًا بالصعوبة (سهل/متوسط/صعب/تحدٍّ) على الاستدعاء الذاتي وفيبوناتشي/أكرمان وتعقيد Big-O، بحلول مجرَّبة.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d06-stack.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 6,
  "id": "D06",
  "title": "الراصة Stack",
  "summary": "الراصة Stack: آخر من يدخل أول من يخرج (LIFO). العمليات Push و Pop و Top و IsEmpty، الاستثناء عند الراصة الفارغة، وأنماط الامتحان: الطباعة والنسخ والعكس والمجموع وتوازن الأقواس.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d07-queue.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 7,
  "id": "D07",
  "title": "الدور Queue",
  "summary": "الدور Queue: أول من يدخل أول من يخرج (FIFO). العمليات Insert و Remove و Head و IsEmpty، الاستثناء عند الدور الفارغ، حيلة التدوير q.Insert(q.Remove())، وتتبّع حلقات الدور بأسلوب الامتحان وتعقيدها.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d08-stack-queue.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 8,
  "id": "D08",
  "title": "الراصة والدور معًا",
  "summary": "الراصة والدور في عملية واحدة: النقل بينهما وأثره على الترتيب، العكس، النسخ مع الحفاظ على الأصل، الدمج، فحص التناظر، وأسئلة «ما هدف العملية؟».",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d09-stack-queue-arrays.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 9,
  "id": "D09",
  "title": "تنفيذ الراصة والدور بمصفوفة",
  "summary": "ما بداخل الراصة والدور: التنفيذ بمصفوفة وعدّاد، تكبير المصفوفة، الدور الدائري، الدور من راصتين، والمقارنة بين التنفيذات في الكفاءة.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d09x-bank-stack-queue.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 9,
  "id": "D09X",
  "title": "بنك تمارين: الراصة والدور",
  "summary": "57 تمرينًا مصنّفًا حسب الصعوبة على الراصة والدور وتنفيذاتهما بمصفوفة، مع حلول مُجرَّبة، لتوزيعها واجبًا بيتيًّا.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d10-node.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 10,
  "id": "D10",
  "title": "الحلقة Node والتوجيهات",
  "summary": "من البداية: ما هو مبنى المعطيات وما هي سلسلة الحلقات، نبني الفئة IntNode بأيدينا ثم ننتقل إلى Node<T>. التوجيه (reference): كيف نبني سلسلة حلقات يدويًا، ونقرأها ونغيّرها بـ GetNext/SetNext، وما معنى null والاسمين لحلقة واحدة وضياع التوجيه.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d11-linked-list-1.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 11,
  "id": "D11",
  "title": "القائمة المترابطة I",
  "summary": "القائمة المترابطة (سلسلة حلقات): المرور، الطول، المجموع، البحث، الحلقة الأخيرة، النسخ التراجعية، الإضافة في البداية والنهاية وبعد حلقة، والحذف.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d12-linked-list-2.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 12,
  "id": "D12",
  "title": "القائمة المترابطة II: حذف وإدراج (بأسلوب الامتحان)",
  "summary": "حذف حلقة حسب قيمة أو شرط، العملية Remove(n, pr) بأسلوب الامتحان وإعادة استعمال البند أ، الإدراج المرتّب، بناء قائمة جديدة، ودمج قائمتين مرتّبتين.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d13-stack-queue-nodes.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 13,
  "id": "D13",
  "title": "تطبيق: الراصة والدور بسلسلة حلقات",
  "summary": "تطبيق على سلسلة الحلقات: تنفيذ الراصة (top) والدور (head و tail) بالحلقات، تتبّعهما، أخطاء الدور الفارغ، ومقارنة كل التنفيذات بمصفوفة وبحلقات في الكفاءة.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d13x-bank-lists.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 13,
  "id": "D13X",
  "title": "بنك تمارين: القوائم المترابطة",
  "summary": "62 تمرينًا مصنّفة بالمستوى (سهل ← تحدٍّ) على الحلقة Node والقوائم المترابطة: مرور، إدخال، حذف، دمج، تقاطع، إعادة ترتيب الروابط، وأسئلة بأسلوب الامتحان.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d14-binary-trees-1.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 14,
  "id": "D14",
  "title": "الأشجار البينارية I: المصطلحات والبناء",
  "summary": "الشجرة البينارية: الجذر والورقة والمستوى والمسار والشجرة الفرعية، الفئة BinNode، بناء الشجرة باليد، التنقّل فيها، وأول عمليات تراجعية عليها.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d15-binary-trees-2.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 15,
  "id": "D15",
  "title": "الأشجار البينارية II: المسح الأولي والداخلي والنهائي، والمسح العرضي",
  "summary": "المسح الأولي والداخلي والنهائي بالاستدعاء الذاتي، المسح العرضي (BFS) بواسطة دور، والمسح للعمق (DFS) بدون استدعاء ذاتي بواسطة راصة، وشجرة التعبير الحسابي (رسم، Eval، CountOperators، ToInfixString).",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d16-tree-algorithms.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 16,
  "id": "D16",
  "title": "خوارزميات على الأشجار: التفكير التراجعي على BinNode",
  "summary": "NumOfNodes وNumOfLeaves وExists والمجموع والارتفاع والأكبر والمسار وRemoveNode، بقالب الاستدعاء الذاتي على BinNode، مع تتبّع عمليات Foo الغامضة وتصميم الأشجار.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d16x-bank-trees.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 16,
  "id": "D16X",
  "title": "بنك تمارين: الأشجار البينارية (D14–D16)",
  "summary": "54 تمرينًا أصليًّا على BinNode مصنّفة سهل / متوسط / صعب / تحدٍّ: عدّ وقياس وبحث، مسارات، حذف وتعديل ومقارنة، مسح عرضي وعمقي، أشجار التعبير، وتتبّع عمليات غامضة وتصميم أشجار، مع حلول جُرّبت.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d17-exam-workshop.html",
  "track": "ds",
  "unit": "ds-6",
  "order": 17,
  "id": "D17",
  "title": "ورشة امتحان: نموذج 899271",
  "summary": "بنية نموذج 899271 (الفصل الأول والمسارات)، ما يُسمح به، خطة الوقت، أسلوب كل نوع سؤال (دور، قائمة، شجرة، تعقيد)، وثمانية أسئلة تدريبية أصلية كاملة بحلولها.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d18-inheritance.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 18,
  "id": "D18",
  "title": "التوريث: فئة أساس وفئة وارثة",
  "summary": "التوريث في C#: فئة أساس وفئة وارثة، علاقة «هو» مقابل الاحتواء، الصفات المحميّة protected، العمليات البنائية مع base(...) وترتيب تنفيذها، والمخطّط الهرميّ.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d19-override.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 19,
  "id": "D19",
  "title": "إعادة التعريف: virtual و override و ToString",
  "summary": "الفئة الوارثة تغيّر سلوك عملية بواسطة virtual و override وتوسّعه بـ base.Method()، ونكتب ToString ونعدّ الكائنات بصفة static مشتركة، لنحلّ سؤال «اكتبوا العمليات البنائية و ToString حسب المخرجات».",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d20-reference-types.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 20,
  "id": "D20",
  "title": "نوع التوجيه ونوع الكائن: التحويل بين الأنواع و is",
  "summary": "توجيه من نوع الفئة الأساس قد يشير إلى كائن من فئة وارثة: ماذا يُسمح باستدعائه، التحويل الضمني والصريح، الخطأ البرمجيّ مقابل InvalidCastException، العامل is، واستنتاج المخطّط الهرميّ من أسطر تُترجَم وتعمل.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d21-polymorphism-trace.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 21,
  "id": "D21",
  "title": "تتبّع تعدّد الأشكال: تحميل زائد أم إعادة تعريف؟",
  "summary": "تتبّع أسئلة تعدّد الأشكال: التمييز بين التحميل الزائد وإعادة التعريف، وتطبيق إجراء الخطوتين (وقت الترجمة ثم وقت التشغيل) على كل سطر، وأثر التحويل الصريح وقاعدة C# الخاصة، وجدول الكائنات، مع سؤالي امتحان كاملين.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d22-design-hierarchy.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 22,
  "id": "D22",
  "title": "تصميم هرمية فئات من نصّ (سؤال التصميم)",
  "summary": "طريقة من سبع خطوات لحلّ سؤال التصميم: من نصّ القصّة إلى المخطّط الهرميّ وعناوين الفئات وصفاتها، ثم عمليات الفئة الحاوية بـ is والتحويل الصريح، والإدراج في مصفوفة مرتّبة حسب النمط.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d23-reverse-engineering.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 23,
  "id": "D23",
  "title": "من الفئة الوارثة إلى الفئة الأساس: أسئلة الاستنتاج",
  "summary": "نقرأ شيفرة الفئة الوارثة فنستنتج صفات الفئة الأساس ورؤوس عملياتها ومعدّلات الوصول، ونكتب العمليات البنائية و ToString التي تُنتج مخرجًا معطى مع عدّاد static.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d24-oop-exam-workshop.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 24,
  "id": "D24",
  "title": "ورشة امتحان: الفصل الثاني — البرمجة الموجّهة كائنات",
  "summary": "بنية الفصل الثاني في مسار البرمجة الموجّهة كائنات (الأسئلة 10–12)، كيف تختارون سؤالين، خطة الوقت، ما يكسب النقاط وما يضيّعها، وثلاثة أسئلة تدريبية أصلية (تصميم، بناء وهرمية، تتبّع) بحلول كاملة.",
  "minutes": 60
 }
];
