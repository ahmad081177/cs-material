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
 }
];
