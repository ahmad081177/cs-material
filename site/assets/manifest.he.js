window.UNITS = [
 {
  "id": "basics-1",
  "track": "basics",
  "no": 1,
  "title": "ההתחלה: תוכנית, משתנים ופעולות"
 },
 {
  "id": "basics-2",
  "track": "basics",
  "no": 2,
  "title": "מחרוזות ופעולות מתמטיות"
 },
 {
  "id": "basics-3",
  "track": "basics",
  "no": 3,
  "title": "תנאים (if)"
 },
 {
  "id": "basics-4",
  "track": "basics",
  "no": 4,
  "title": "לולאות וטבלת מעקב"
 },
 {
  "id": "basics-5",
  "track": "basics",
  "no": 5,
  "title": "פעולות חיצוניות (static) ויישומן: מונטה קרלו"
 },
 {
  "id": "basics-6",
  "track": "basics",
  "no": 6,
  "title": "מערכים: לולאות מקוננות, אלגוריתמים, מיון וחיפוש"
 },
 {
  "id": "basics-7",
  "track": "basics",
  "no": 7,
  "title": "מחלקות ועצמים"
 },
 {
  "id": "basics-8",
  "track": "basics",
  "no": 8,
  "title": "נושאים מתקדמים: switch ומערכים דו־ממדיים"
 },
 {
  "id": "basics-9",
  "track": "basics",
  "no": 9,
  "title": "הכנה לבחינה"
 },
 {
  "id": "ds-1",
  "track": "ds",
  "no": 1,
  "title": "רקורסיה (Recursion)"
 },
 {
  "id": "ds-2",
  "track": "ds",
  "no": 2,
  "title": "יעילות (Big-O) ויישומה: פיבונאצ׳י ואקרמן"
 },
 {
  "id": "ds-3",
  "track": "ds",
  "no": 3,
  "title": "מחסנית Stack ותור Queue"
 },
 {
  "id": "ds-4",
  "track": "ds",
  "no": 4,
  "title": "שרשרת חוליות Node ורשימות מקושרות"
 },
 {
  "id": "ds-5",
  "track": "ds",
  "no": 5,
  "title": "עצים בינאריים BinNode"
 },
 {
  "id": "ds-6",
  "track": "ds",
  "no": 6,
  "title": "הכנה לבחינה"
 },
 {
  "id": "ds-7",
  "track": "ds",
  "no": 7,
  "title": "מסלול: תכנות מונחה עצמים (הפרק השני)"
 }
];
window.LESSONS = [
 {
  "file": "lessons/basics/b01-intro.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 1,
  "id": "B01",
  "title": "מבוא: אלגוריתמים והתוכנית הראשונה",
  "summary": "מהו אלגוריתם? איך הופכים אותו לתוכנית? התוכנית הראשונה בשפת C# וסוגי השגיאות.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b02-variables.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 2,
  "id": "B02",
  "title": "משתנים וטיפוסי נתונים",
  "summary": "המשתנה כקופסה בזיכרון, הטיפוסים int, double, char, string ו־bool, השמה ומעקב, החלפה, טווח והמרה בין int ל־double.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b03-operators.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 3,
  "id": "B03",
  "title": "פעולות חשבון ואופרטורים",
  "summary": "האופרטורים + - * / %, סדר פעולות וסוגריים, שימושי החילוק והשארית (זוגי/אי־זוגי, ספרות המספר, דקות ושניות), אופרטורים מורכבים ו־++ ו־--, ומעקב אחר ביטויים.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b04-input-output.html",
  "track": "basics",
  "unit": "basics-1",
  "order": 4,
  "id": "B04",
  "title": "קלט ופלט",
  "summary": "Write ו־WriteLine, שרשור מחרוזות ומספרים, מחרוזת משולבת $, תווים מיוחדים, קריאת נתונים באמצעות ReadLine והמרתם באמצעות int.Parse ו־double.Parse, ותוכניות שלמות שקוראות ומחשבות.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b05-strings.html",
  "track": "basics",
  "unit": "basics-2",
  "order": 5,
  "id": "B05",
  "title": "מחרוזות (string)",
  "summary": "מחרוזת כרצף של תווים: Length, אינדקס התו s[i], IndexOf, LastIndexOf, Contains, שרשור והשוואה, ToUpper ו־ToLower להשוואה בלי הבחנה בין אותיות גדולות לקטנות, ואז Substring ולולאה על מחרוזת (מתקדם).",
  "minutes": 50
 },
 {
  "file": "lessons/basics/b06-math-random.html",
  "track": "basics",
  "unit": "basics-2",
  "order": 6,
  "id": "B06",
  "title": "פעולות מתמטיות ו־Random",
  "summary": "המחלקה Math: PI, Max, Min, Abs, Pow, Sqrt ו־Round (וטיפוסי הערך המוחזר), והגרלת מספרים אקראיים באמצעות Random: Next, NextDouble ובניית טווחים.",
  "minutes": 50
 },
 {
  "file": "lessons/basics/b07-conditions.html",
  "track": "basics",
  "unit": "basics-3",
  "order": 7,
  "id": "B07",
  "title": "תנאים: bool ו־if",
  "summary": "הטיפוס bool, אופרטורי השוואה ואופרטורים לוגיים וטבלאות אמת, if, else ו־else if ותנאים מקוננים, שלילת תנאים, תבניות נפוצות ושגיאות בחינה (= ו־==, נקודה־פסיק אחרי if, השוואת double).",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b08-math-problems.html",
  "track": "basics",
  "unit": "basics-3",
  "order": 8,
  "id": "B08",
  "title": "בעיות מתמטיות עם תנאים",
  "summary": "פותרים בעיות מתמטיות בעזרת if/else ופעולות מתמטיות: משפט פיתגורס, סוגי משולשים, המשוואה הריבועית, שנה מעוברת, סידור, מדרגות והנחות, ותכנון בדיקות.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b08x-bank-basics.html",
  "track": "basics",
  "unit": "basics-3",
  "order": 8,
  "id": "B08X",
  "title": "בנק תרגילים: משתנים, פעולות, מחרוזות ותנאים (B01–B08)",
  "summary": "59 תרגילים מסווגים לפי רמות קושי (קל / בינוני / קשה / אתגר) על משתנים, פעולות, קלט, מחרוזות, פעולות מתמטיות ותנאים, עם פתרונות שנבדקו.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b09-for-loop.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 9,
  "id": "B09",
  "title": "לולאת for",
  "summary": "לולאת for בהרחבה: המבנה שלה, ספירה קדימה ואחורה, צעדים, סכום ומכפלה, ספירה בתנאי, שגיאות גבול, טבלאות מעקב ושאלות בחינה.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b10-while-break.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 10,
  "id": "B10",
  "title": "לולאת while ו־break",
  "summary": "לולאת while כשאיננו יודעים כמה פעמים לחזור: קריאה עד ערך סיום, מסנן קלט, break, לולאות על ספרות (ספירה / סכום / היפוך), מעקב אחר while בבחינה, עם do-while ושאלות הפוכות.",
  "minutes": 65
 },
 {
  "file": "lessons/basics/b11-loop-algorithms.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 11,
  "id": "B11",
  "title": "אלגוריתמים קלאסיים בלולאות",
  "summary": "מונה, צובר, גדול/קטן ביותר, דגל ופירוק ספרות, ואחר כך פיבונאצ'י, מספרים ראשוניים ומושלמים, ארמסטרונג והמחלק המשותף המקסימלי.",
  "minutes": 65
 },
 {
  "file": "lessons/basics/b12-trace-tables.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 12,
  "id": "B12",
  "title": "טבלת מעקב: המיומנות החשובה ביותר בבחינה",
  "summary": "טכניקת טבלת המעקב צעד אחר צעד: לולאות for ו־while, פירוק ספרות, תנאים מקוננים ושני משתנים המשפיעים זה על זה, שאלות «מצאו קלט» ו«מהי מטרת הקוד» עם עשרה תרגילים מדורגים, ערכי קצה ותבניות קולאץ ו־rev = rev*10 + d.",
  "minutes": 65
 },
 {
  "file": "lessons/basics/b12x-bank-loops.html",
  "track": "basics",
  "unit": "basics-4",
  "order": 12,
  "id": "B12X",
  "title": "בנק תרגילים: לולאות ואלגוריתמים על מספרים",
  "summary": "בנק של 71 תרגילים מדורגים לפי קושי על לולאות for ו־while ו־break, ספרות המספר, ראשוניות ומחלקים, דגלים, מעקב, עם פתרונות שנבדקו.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b13-static-methods.html",
  "track": "basics",
  "unit": "basics-5",
  "order": 13,
  "id": "B13",
  "title": "פעולות חיצוניות (static methods)",
  "summary": "פעולות חיצוניות: ארבעת הסוגים, קריאה וזרימת הביצוע, פרמטרים וערך מוחזר, העברה לפי ערך, פעולות עזר, וכתיבת פעולה מתוך נוסח הבעיה.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b14-monte-carlo-pi.html",
  "track": "basics",
  "unit": "basics-5",
  "order": 14,
  "id": "B14",
  "title": "שיטת מונטה קרלו: חישוב π ושטחים בעזרת הטלה אקראית",
  "summary": "סיפור מונטה קרלו, הערכת שטח של צורה לא סדירה בעזרת נקודות אקראיות, ואז הערכת π בעזרת עיגול בתוך ריבוע ותוכנית עם Random.",
  "minutes": 50
 },
 {
  "file": "lessons/basics/b15-arrays-1d.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 15,
  "id": "B15",
  "title": "מערכים חד־ממדיים",
  "summary": "המערך: שורה של תאים בשם אחד. יצירה, אינדקס, מעבר עם for ו־foreach, המערך כהפניה (reference), והעברתו לפעולות.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b16-nested-loops.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 16,
  "id": "B16",
  "title": "לולאה בתוך לולאה",
  "summary": "לולאות מקוננות: איך הן מתבצעות, ספירת מספר הביצועים, טבלאות מעקב, ציור צורות, זוגות, כפילויות במערך.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b17-array-algorithms.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 17,
  "id": "B17",
  "title": "אלגוריתמים על מערכים",
  "summary": "סכום וממוצע, המקסימום והאינדקס שלו, ספירה, חיפוש לינארי, היפוך, הזזה, השוואה, הוספה ומחיקה, ושאלות בסגנון הבחינה.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b18-index-arrays.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 18,
  "id": "B18",
  "title": "מערך ספירה (מערך האינדקסים)",
  "summary": "מערך שבו האינדקס הוא הערך: ספירת ציונים, ספרות ואותיות, הנפוץ ביותר, החסר והכפול, תמורה (permutation).",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b19-sorting-searching.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 19,
  "id": "B19",
  "title": "מיון וחיפוש: מיון בועות",
  "summary": "מיון בועות (Bubble sort) צעד אחר צעד עם מעקב וסיבוכיות, חזרה על החיפוש הלינארי, ואז חיפוש בינארי, מיון הכנסה ומיזוג שני מערכים ממוינים (מתקדם).",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b19x-bank-methods-arrays.html",
  "track": "basics",
  "unit": "basics-6",
  "order": 19,
  "id": "B19X",
  "title": "בנק תרגילים: פעולות, מערכים, מיון וחיפוש",
  "summary": "בנק של 59 תרגילים מדורגים לפי קושי (קל, בינוני, קשה, אתגר) על פעולות חיצוניות, מערכים, אלגוריתמים על מערכים, מערכי ספירה, מיון וחיפוש, עם פתרונות שנוסו.",
  "minutes": 90
 },
 {
  "file": "lessons/basics/b20-classes-1.html",
  "track": "basics",
  "unit": "basics-7",
  "order": 20,
  "id": "B20",
  "title": "מחלקות I: עצמים ותכונות",
  "summary": "מהם מחלקה ועצם? תכונות פרטיות, הכמסה, פעולות Get/Set, פעולות המחלקה, הפניות, null.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b21-classes-2-constructors.html",
  "track": "basics",
  "unit": "basics-7",
  "order": 21,
  "id": "B21",
  "title": "מחלקות II: פעולות בונות",
  "summary": "הפעולה הבונה: ברירת מחדל, עם פרמטרים, מעתיקה, וקריאה לפעולה בונה אחרת. בדיקת ערכים, פעולות פרטיות, תכנון מחלקה.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b22-complex-classes.html",
  "track": "basics",
  "unit": "basics-7",
  "order": 22,
  "id": "B22",
  "title": "מחלקות מורכבות: מערך עצמים ומחלקות שיש בהן מערך או עצם",
  "summary": "מערך עצמים, מחלקה שיש בה מערך, מחלקה שיש בה עצם ממחלקה אחרת, העתקה שטחית ועמוקה, ושאלות הפרק השני.",
  "minutes": 55
 },
 {
  "file": "lessons/basics/b23-switch.html",
  "track": "basics",
  "unit": "basics-8",
  "order": 23,
  "id": "B23",
  "title": "הוראת switch",
  "summary": "הוראת switch (מתקדם): case ו־break ו־default, איחוד מקרים, ההבדל מ־if/else if, המרה בין השתיים, ותפריט אפשרויות קטן.",
  "minutes": 45
 },
 {
  "file": "lessons/basics/b24-arrays-2d.html",
  "track": "basics",
  "unit": "basics-8",
  "order": 24,
  "id": "B24",
  "title": "מערכים דו־ממדיים",
  "summary": "מערכים דו־ממדיים: הצהרה ואתחול, GetLength, סריקה בשתי לולאות מקוננות, סכומים, אלכסון והמרה (transpose), foreach, והעברתם לפעולות.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b24x-bank-switch-2d-nested.html",
  "track": "basics",
  "unit": "basics-8",
  "order": 24,
  "id": "B24X",
  "title": "בנק תרגילים: switch, מערכים דו־ממדיים ולולאות מקוננות",
  "summary": "59 תרגילים מסווגים (קל / בינוני / קשה / אתגר) על switch, מערכים דו־ממדיים ולולאות מקוננות, עם פתרונות שנבדקו, לחלוקה כשיעורי בית.",
  "minutes": 90
 },
 {
  "file": "lessons/basics/b25-exam-workshop.html",
  "track": "basics",
  "unit": "basics-9",
  "order": 25,
  "id": "B25",
  "title": "סדנת בחינה: שאלון 899371",
  "summary": "מבנה השאלון, תכנון זמן, הגישה לכל סוג שאלה, טעויות שמורידות נקודות, וארבע שאלות תרגול מלאות עם פתרונותיהן.",
  "minutes": 60
 },
 {
  "file": "lessons/basics/b25x-bank-classes-simulation.html",
  "track": "basics",
  "unit": "basics-9",
  "order": 25,
  "id": "B25X",
  "title": "בנק תרגילים: מחלקות, פעולות בונות, הדמיות ושאלות בסגנון הבחינה",
  "summary": "68 תרגילים מדורגים לפי רמה (קל ← אתגר) על מחלקות, פעולות בונות, מחלקות מורכבות, הדמיית מונטה קרלו ובעיות בסגנון הבחינה, כולם עם פתרונות שנבדקו.",
  "minutes": 90
 },
 {
  "file": "lessons/basics/b26-string-algorithms.html",
  "track": "basics",
  "unit": "basics-9",
  "order": 26,
  "id": "B26",
  "title": "אלגוריתמים על מחרוזות ועל מערכי מחרוזות",
  "summary": "מעבר על מחרוזת תו אחר תו, בדיקת סוג התו (אות קטנה/גדולה/ספרה) ו־c - '0', ספירה בתנאי, בניית מחרוזת חדשה (היפוך, סינון, החלפת רישיות), השוואת שתי מחרוזות תא אחר תא, «בול ופגיעה» עם מערך ספירה, פלינדרום בשני אינדקסים, בדיקת כללי תבנית, וטיפול במערך מחרוזות ופעולה שמחזירה string[] חדש, עם שאלות בסגנון בחינה.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d01-recursion-1.html",
  "track": "ds",
  "unit": "ds-1",
  "order": 1,
  "id": "D01",
  "title": "רקורסיה (Recursion) I: הרעיון והמעקב",
  "summary": "רקורסיה I: פעולה שקוראת לעצמה, תנאי עצירה וצעד רקורסיבי, מחסנית הקריאות, ומעקב אחר f(n) ← f(n-1) בטבלה.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d02-recursion-2.html",
  "track": "ds",
  "unit": "ds-1",
  "order": 2,
  "id": "D02",
  "title": "רקורסיה (Recursion) II: ספרות, חזקות ושני הכיוונים",
  "summary": "רקורסיה II: מספר הספרות וסכומן, עצרת וחזקות, הדפסה לפני הקריאה הרקורסיבית ואחריה (הלוך וחזור), רקורסיית זנב וצובר, ופעולות void לעומת פעולות שמחזירות ערך.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d03-recursion-3.html",
  "track": "ds",
  "unit": "ds-1",
  "order": 3,
  "id": "D03",
  "title": "רקורסיה (Recursion) III: מערכים, חיפוש בינארי ורקורסיה הדדית",
  "summary": "רקורסיה III: פעולות רקורסיביות על מערכים (סכום, איבר מקסימלי, חיפוש, פלינדרום, חיפוש בינארי), רקורסיה הדדית Foo ו־Goo, ופעולות עם תנאים ולולאות. (פיבונאצ׳י ואקרמן בשיעור D05.)",
  "minutes": 50
 },
 {
  "file": "lessons/ds/d04-big-o.html",
  "track": "ds",
  "unit": "ds-2",
  "order": 4,
  "id": "D04",
  "title": "מבוא ליעילות: סיבוכיות זמן ריצה (Big-O)",
  "summary": "איך מודדים את מהירות האלגוריתם בלי שעון? ספירת צעדים, הסדרים O(1) ו־O(log n) ו־O(n) ו־O(n²), המקרה הטוב והגרוע ביותר, סיבוכיות בלולאות מקוננות וברקורסיה, ושאלות «מהי סיבוכיות זמן הריצה של הפעולה?» בבחינה.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d05-fibonacci-ackermann.html",
  "track": "ds",
  "unit": "ds-2",
  "order": 5,
  "id": "D05",
  "title": "פיבונאצ׳י ואקרמן: מסיפור הארנבים ועד המספרים העצומים",
  "summary": "הקריאה הכפולה: סיפור פיבונאצ׳י והארנבים, פיבונאצ׳י בטבע ובגוף האדם, הנוסחה הישירה עם יחס הזהב, עץ הקריאות של Fib(5) ושל Fib(10) ומספרן העצום, ואז אקרמן: גידול אסטרונומי ואין נוסחה פשוטה, מספר הקריאות ועומק המחסנית.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d05x-bank-recursion-bigo.html",
  "track": "ds",
  "unit": "ds-2",
  "order": 5,
  "id": "D05X",
  "title": "בנק תרגילים: רקורסיה וסיבוכיות (Big-O)",
  "summary": "בנק של 66 תרגילים מדורגים לפי רמת קושי (קל/בינוני/קשה/אתגר) על רקורסיה, פיבונאצ׳י/אקרמן וסיבוכיות Big-O, עם פתרונות שנבדקו.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d06-stack.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 6,
  "id": "D06",
  "title": "מחסנית Stack",
  "summary": "מחסנית Stack: האחרון שנכנס הוא הראשון שיוצא (LIFO). הפעולות Push ו־Pop ו־Top ו־IsEmpty, חריגה במחסנית ריקה, ותבניות הבחינה: הדפסה, העתקה, היפוך, סכום ואיזון סוגריים.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d07-queue.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 7,
  "id": "D07",
  "title": "תור Queue",
  "summary": "תור Queue: הראשון שנכנס הוא הראשון שיוצא (FIFO). הפעולות Insert ו־Remove ו־Head ו־IsEmpty, חריגה בתור ריק, תחבולת הסיבוב q.Insert(q.Remove()), ומעקב אחר לולאות על תור בסגנון הבחינה וסיבוכיותן.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d08-stack-queue.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 8,
  "id": "D08",
  "title": "מחסנית ותור יחד",
  "summary": "מחסנית ותור בפעולה אחת: העברה ביניהם וההשפעה על הסדר, היפוך, העתקה תוך שמירת המקור, מיזוג, בדיקת פלינדרום ושאלות «מהי מטרת הפעולה?».",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d09-stack-queue-arrays.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 9,
  "id": "D09",
  "title": "מימוש מחסנית ותור באמצעות מערך",
  "summary": "מה בתוך המחסנית והתור: מימוש באמצעות מערך ומונה, הגדלת המערך, תור מעגלי, תור משתי מחסניות, והשוואה ביעילות בין המימושים.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d09x-bank-stack-queue.html",
  "track": "ds",
  "unit": "ds-3",
  "order": 9,
  "id": "D09X",
  "title": "בנק תרגילים: מחסנית ותור",
  "summary": "57 תרגילים ממוינים לפי רמת קושי על מחסנית ותור ועל מימושם במערך, עם פתרונות שנבדקו, לחלוקה כשיעורי בית.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d10-node.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 10,
  "id": "D10",
  "title": "החוליה Node וההפניות",
  "summary": "מההתחלה: מהו מבנה נתונים ומהי שרשרת חוליות, בונים בעצמנו את המחלקה IntNode ואז עוברים ל־Node<T>. הפניה (reference): איך בונים שרשרת חוליות ידנית, קוראים אותה ומשנים אותה באמצעות GetNext/SetNext, ומה משמעות null, שני שמות לחוליה אחת ואובדן הפניה.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d11-linked-list-1.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 11,
  "id": "D11",
  "title": "רשימה מקושרת I",
  "summary": "רשימה מקושרת (שרשרת חוליות): סריקה, אורך, סכום, חיפוש, החוליה האחרונה, גרסאות רקורסיביות, הוספה בהתחלה, בסוף ואחרי חוליה, ומחיקה.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d12-linked-list-2.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 12,
  "id": "D12",
  "title": "רשימה מקושרת II: מחיקה והוספה (בסגנון הבחינה)",
  "summary": "מחיקת חוליה לפי ערך או תנאי, הפעולה Remove(n, pr) בסגנון הבחינה ושימוש חוזר בסעיף א, הוספה ממוינת, בניית רשימה חדשה ומיזוג שתי רשימות ממוינות.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d13-stack-queue-nodes.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 13,
  "id": "D13",
  "title": "יישום: מחסנית ותור בשרשרת חוליות",
  "summary": "יישום על שרשרת החוליות: מימוש המחסנית (top) והתור (head ו-tail) בעזרת חוליות, מעקב אחריהם, שגיאות של תור ריק, והשוואת כל המימושים למערך ולחוליות מבחינת יעילות.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d13x-bank-lists.html",
  "track": "ds",
  "unit": "ds-4",
  "order": 13,
  "id": "D13X",
  "title": "בנק תרגילים: רשימות מקושרות",
  "summary": "62 תרגילים ממוינים לפי רמה (קל ← אתגר) על החוליה Node ועל רשימות מקושרות: סריקה, הוספה, מחיקה, מיזוג, חיתוך, סידור מחדש של הקישורים, ושאלות בסגנון הבחינה.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d14-binary-trees-1.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 14,
  "id": "D14",
  "title": "עצים בינאריים I: מונחים ובנייה",
  "summary": "העץ הבינארי: שורש, עלה, רמה, מסלול ותת־עץ, המחלקה BinNode, בניית עץ ביד, ניווט בו, והפעולות הרקורסיביות הראשונות עליו.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d15-binary-trees-2.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 15,
  "id": "D15",
  "title": "עצים בינאריים II: סריקה תחילית, תוכית וסופית, וחיפוש לרוחב",
  "summary": "סריקה תחילית, תוכית וסופית ברקורסיה, חיפוש לרוחב (BFS) בעזרת תור, וחיפוש לעומק (DFS) ללא רקורסיה בעזרת מחסנית, ועץ ביטוי חשבוני (ציור, Eval, CountOperators, ToInfixString).",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d16-tree-algorithms.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 16,
  "id": "D16",
  "title": "אלגוריתמים על עצים: חשיבה רקורסיבית על BinNode",
  "summary": "NumOfNodes, NumOfLeaves, Exists, סכום, גובה, מקסימום, מסלול ו־RemoveNode, בתבנית הרקורסיה על BinNode, עם מעקב אחר פעולות Foo לא מוכרות ותכנון עצים.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d16x-bank-trees.html",
  "track": "ds",
  "unit": "ds-5",
  "order": 16,
  "id": "D16X",
  "title": "בנק תרגילים: עצים בינאריים (D14–D16)",
  "summary": "54 תרגילים מקוריים על BinNode מסווגים לפי קל / בינוני / קשה / אתגר: ספירה, מדידה וחיפוש, מסלולים, מחיקה, שינוי והשוואה, חיפוש לרוחב ולעומק, עצי ביטוי, ומעקב אחר פעולות לא מוכרות ותכנון עצים, עם פתרונות שנוסו.",
  "minutes": 90
 },
 {
  "file": "lessons/ds/d17-exam-workshop.html",
  "track": "ds",
  "unit": "ds-6",
  "order": 17,
  "id": "D17",
  "title": "סדנת בחינה: שאלון 899271",
  "summary": "מבנה שאלון 899271 (פרק ראשון ומסלולים), מה מותר, תוכנית זמנים, סגנון כל סוג שאלה (תור, רשימה, עץ, סיבוכיות), ושמונה שאלות אימון מקוריות מלאות עם פתרונותיהן.",
  "minutes": 60
 },
 {
  "file": "lessons/ds/d18-inheritance.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 18,
  "id": "D18",
  "title": "ירושה: מחלקת אב ומחלקה יורשת",
  "summary": "ירושה ב-C#: מחלקת אב ומחלקה יורשת, יחס «הוא» מול הכלה, תכונות מוגנות protected, פעולות בונות עם base(...) וסדר ביצוען, והתרשים ההיררכי.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d19-override.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 19,
  "id": "D19",
  "title": "דריסה: virtual, override ו-ToString",
  "summary": "המחלקה היורשת משנה התנהגות של פעולה באמצעות virtual ו-override ומרחיבה אותה בעזרת base.Method(), כותבים ToString וסופרים עצמים בעזרת תכונת static משותפת, כדי לפתור את השאלה «כתבו את הפעולות הבונות ו-ToString לפי הפלט».",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d20-reference-types.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 20,
  "id": "D20",
  "title": "טיפוס ההפניה וטיפוס העצם: המרה בין טיפוסים ו-is",
  "summary": "הפניה מטיפוס מחלקת האב עשויה להצביע על עצם ממחלקה יורשת: מה מותר לקרוא לו, המרה משתמעת ומפורשת, שגיאת הידור מול InvalidCastException, האופרטור is, והסקת התרשים ההיררכי משורות שמתהדרות ורצות.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d21-polymorphism-trace.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 21,
  "id": "D21",
  "title": "מעקב אחר פולימורפיזם: העמסה או דריסה?",
  "summary": "מעקב אחר שאלות פולימורפיזם: הבחנה בין העמסה לדריסה, הפעלת נוהל שני השלבים (זמן הידור ואז זמן ריצה) על כל שורה, ההשפעה של המרה מפורשת ושל הכלל המיוחד של C#, וטבלת העצמים, עם שתי שאלות בחינה מלאות.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d22-design-hierarchy.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 22,
  "id": "D22",
  "title": "תכנון היררכיית מחלקות מתוך טקסט (שאלת התכנון)",
  "summary": "שיטה בשבעה שלבים לפתרון שאלת התכנון: מטקסט הסיפור אל התרשים ההיררכי, כותרות המחלקות ותכונותיהן, ואז פעולות המחלקה המכילה בעזרת is והמרה מפורשת, והכנסה למערך ממוין לפי הטיפוס.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d23-reverse-engineering.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 23,
  "id": "D23",
  "title": "מהמחלקה היורשת אל מחלקת האב: שאלות הסקה",
  "summary": "קוראים את קוד המחלקה היורשת ומסיקים את תכונות מחלקת האב, כותרות הפעולות שלה ומגדירי הגישה, וכותבים את הפעולות הבונות ואת ToString שמפיקות פלט נתון עם מונה static.",
  "minutes": 45
 },
 {
  "file": "lessons/ds/d24-oop-exam-workshop.html",
  "track": "ds",
  "unit": "ds-7",
  "order": 24,
  "id": "D24",
  "title": "סדנת בחינה: החלק השני — תכנות מונחה עצמים",
  "summary": "מבנה החלק השני במסלול תכנות מונחה עצמים (שאלות 10–12), איך בוחרים שתי שאלות, תכנון זמן, מה מביא נקודות ומה מבזבז אותן, ושלוש שאלות תרגול מקוריות (תכנון, בנייה והיררכיה, מעקב) עם פתרונות מלאים.",
  "minutes": 60
 }
];
