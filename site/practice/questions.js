/* Original practice questions with worked solutions; source references identify the concepts, not copied questions. */
window.BAGRUT_QUESTIONS = [
  {
    id: 'B01', track: 'basics', topic: 'التتبّع والحلقات',
    title: 'مقاطع من قراءات',
    source: 'مستوحى من نموذج 899371، صيف 2025، سؤال 1',
    body: `<p>المصفوفة <code>a</code> تحتوي أعدادًا صحيحة تمثّل قراءات متتالية. أمامكم العملية الآتية:</p><pre>public static int What(int[] a)
{
    int current = 0, best = 0;
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (a[i] &gt; 0)
            current++;
        else
            current = 0;
        if (current &gt; best)
            best = current;
    }
    return best;
}</pre><ol><li>تتبّعوا العملية للمصفوفة <code>{2, -1, 3, 5, 0, 7}</code>: ابنوا جدول تتبّع أعمدته <code>i</code> و<code>current</code> و<code>best</code>، واكتبوا القيمة التي تعيدها العملية. (10 درجات)</li><li>ما هدف العملية؟ (5 درجات)</li><li>أعطوا مثالًا لمصفوفة طولها 5 تعيد لها العملية القيمة 4. ماذا تعيد العملية للمصفوفة الفارغة؟ (5 درجات)</li><li>عدّلوا شرطًا واحدًا في العملية بحيث تُحسب الأصفار أيضًا ضمن المقطع (أي يصبح المقطع أعدادًا غير سالبة). ما القيمة المعادة بعد التعديل للمصفوفة المعطاة في البند 1؟ (5 درجات)</li></ol>`,
    solution: `<ol><li>قبل الحلقة: <code>current = 0</code>، <code>best = 0</code>.<table class="tr"><tr><th>i</th><th>a[i]</th><th>current</th><th>best</th></tr><tr><td>0</td><td>2</td><td>1</td><td>1</td></tr><tr><td>1</td><td>-1</td><td>0</td><td>1</td></tr><tr><td>2</td><td>3</td><td>1</td><td>1</td></tr><tr><td>3</td><td>5</td><td>2</td><td>2</td></tr><tr><td>4</td><td>0</td><td>0</td><td>2</td></tr><tr><td>5</td><td>7</td><td>1</td><td>2</td></tr></table>تعيد العملية <code>2</code>.</li><li>تعيد العملية طول أطول مقطع متتالٍ من الأعداد الموجبة (الأكبر من 0) في المصفوفة، وتعيد 0 إذا لم يوجد عدد موجب. <code>current</code> يعدّ طول المقطع الجاري ويُصفَّر عند أول عدد غير موجب، و<code>best</code> يحفظ أكبر قيمة بلغها.</li><li>مثلًا <code>{1, 2, 3, 4, -1}</code> (أو <code>{-5, 1, 1, 1, 1}</code>). للمصفوفة الفارغة لا تُنفَّذ الحلقة فتعيد العملية <code>0</code>.</li><li>نغيّر الشرط <code>a[i] &gt; 0</code> إلى <code>a[i] &gt;= 0</code>. للمصفوفة <code>{2, -1, 3, 5, 0, 7}</code> يصبح المقطع <code>3, 5, 0, 7</code> فتعيد العملية <code>4</code>. <span class="note">خطأ شائع: نسيان تصفير <code>current</code> في الفرع الآخر، فيُحسب المجموع كله بدل المقطع المتتالي.</span></li></ol>`
  },
  {
    id: 'B02', track: 'basics', topic: 'التتبّع والحلقات',
    title: 'تجميع أرقام',
    source: 'مستوحى من نموذج 899371، صيف 2024، سؤال 1',
    body: `<p>أمامكم المقطع الآتي:</p><pre>int n = 53042;
int count = 0, sum = 0;
while (n &gt; 0)
{
    int d = n % 10;
    if (d &gt; 2)
    {
        sum += d;
        count++;
    }
    n /= 10;
}
Console.WriteLine(count + " " + sum);</pre><ol><li>ابنوا جدول تتبّع للمتغيّرات <code>n</code> و<code>d</code> و<code>count</code> و<code>sum</code>، واكتبوا ما يطبعه المقطع. (10 درجات)</li><li>أعطوا عددين مختلفين مكوّنين من أربعة أرقام (لا يبدآن بصفر)، إذا وُضع كلٌّ منهما في <code>n</code> طبع المقطع <code>2 9</code>. (8 درجات)</li><li>ما هدف المقطع؟ ماذا يطبع المقطع إذا كانت جميع أرقام العدد أصغر من 3؟ (7 درجات)</li></ol>`,
    solution: `<ol><li><table class="tr"><tr><th>n (بداية الدورة)</th><th>d</th><th>d &gt; 2</th><th>count</th><th>sum</th></tr><tr><td>53042</td><td>2</td><td>خطأ</td><td>0</td><td>0</td></tr><tr><td>5304</td><td>4</td><td>صحيح</td><td>1</td><td>4</td></tr><tr><td>530</td><td>0</td><td>خطأ</td><td>1</td><td>4</td></tr><tr><td>53</td><td>3</td><td>صحيح</td><td>2</td><td>7</td></tr><tr><td>5</td><td>5</td><td>صحيح</td><td>3</td><td>12</td></tr><tr><td>0</td><td></td><td></td><td></td><td></td></tr></table>الحلقة تنتهي عندما يصبح <code>n = 0</code>، ويطبع المقطع <code>3 12</code>.</li><li>نحتاج رقمين أكبر من 2 مجموعهما 9، ورقمين آخرين لا يتجاوز كلٌّ منهما 2. مثلًا <code>4521</code> (الرقمان 4 و5) و<code>1360</code> (الرقمان 3 و6): في كلٍّ منهما <code>count = 2</code> و<code>sum = 9</code>. <span class="note">أمثلة صحيحة أخرى: 3600، 1450.</span></li><li>هدف المقطع: عدّ أرقام العدد الأكبر من 2 وحساب مجموعها. إذا كانت جميع الأرقام أصغر من 3 فلا يتحقق الشرط أبدًا ويطبع المقطع <code>0 0</code> (مثلًا لـ <code>1121</code>). <span class="note">ملاحظة: قيمة <code>n</code> تضيع أثناء التنفيذ لأنها تُقسَم على 10؛ نسخها إلى متغيّر آخر ضروري إذا احتجنا إليها بعد الحلقة.</span></li></ol>`
  },
  {
    id: 'B03', track: 'basics', topic: 'التتبّع والحلقات',
    title: 'أرقام متجاورة',
    source: 'مستوحى من نموذج 899371، صيف 2026 ب، سؤال 3',
    body: `<p>نقول عن عدد صحيح مكوّن من رقمين على الأقل إنّه «متناوب الزوجية» إذا اختلفت زوجية كل رقمين متجاورين فيه (أحدهما زوجي والآخر فردي). الرقم 0 زوجي. مثلًا 2701 و1010 متناوبان، و1330 غير متناوب.</p><ol><li>اكتبوا العملية الخارجية <code>bool Alternate(int n)</code> التي تستقبل عددًا صحيحًا <code>n</code> (<code>n &gt;= 10</code>) وتعيد <code>true</code> إذا كان العدد متناوب الزوجية، و<code>false</code> في غير ذلك. (12 درجة)</li><li>اكتبوا العملية الخارجية <code>void PrintAlternate(int low, int high)</code> التي تطبع، كلًّا في سطر، جميع الأعداد المتناوبة في المجال المغلق من <code>low</code> إلى <code>high</code>، وتستعمل العملية <code>Alternate</code>. افترضوا <code>10 &lt;= low &lt;= high</code>. (8 درجات)</li><li>ما القيمة التي تعيدها <code>Alternate</code> للأعداد 4468 و10 و98؟ علّلوا. (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool Alternate(int n)
{
    while (n &gt;= 10)
    {
        int last = n % 10;
        int prev = (n / 10) % 10;
        if (last % 2 == prev % 2)
            return false;
        n = n / 10;
    }
    return true;
}</pre><span class="note">نقارن زوجية آخر رقم بزوجية الرقم الذي يسبقه ثم نحذف آخر رقم؛ نتوقف عندما يبقى رقم واحد. شرط الحلقة <code>n &gt;= 10</code> يضمن وجود رقمين في كل دورة.</span></li><li><pre>public static void PrintAlternate(int low, int high)
{
    for (int n = low; n &lt;= high; n++)
    {
        if (Alternate(n))
            Console.WriteLine(n);
    }
}</pre><span class="note">مثال: <code>PrintAlternate(10, 25)</code> تطبع 10، 12، 14، 16، 18، 21، 23، 25.</span></li><li><code>Alternate(4468)</code> تعيد <code>false</code> لأن الرقمين 4 و4 زوجيّان (زوجيتهما متساوية). <code>Alternate(10)</code> تعيد <code>true</code> لأن 1 فردي و0 زوجي. <code>Alternate(98)</code> تعيد <code>true</code> لأن 9 فردي و8 زوجي. <span class="note">خطأ شائع: معاملة 0 كأنه «لا زوجي ولا فردي».</span></li></ol>`
  },
  {
    id: 'B04', track: 'basics', topic: 'التتبّع والحلقات',
    title: 'قسمة وعوامل',
    source: 'مستوحى من نموذج 899371، صيف 2025، سؤال 6',
    body: `<p>«مجموع القواسم الفعلية» لعدد صحيح موجب <code>n</code> هو مجموع الأعداد الصحيحة الموجبة التي تقسم <code>n</code> دون باقٍ، ما عدا <code>n</code> نفسه. مثلًا القواسم الفعلية للعدد 12 هي 1 و2 و3 و4 و6، ومجموعها 16. نسمّي العدد «وافرًا» إذا كان مجموع قواسمه الفعلية أكبر منه (12 عدد وافر لأن 16 &gt; 12).</p><ol><li>اكتبوا العملية الخارجية <code>int ProperSum(int n)</code> التي تعيد مجموع القواسم الفعلية للعدد <code>n</code>، حيث <code>n &gt;= 1</code>. (9 درجات)</li><li>اكتبوا العملية الخارجية <code>bool IsAbundant(int n)</code> التي تعيد <code>true</code> إذا كان <code>n</code> وافرًا. استعملوا العملية <code>ProperSum</code>. (6 درجات)</li><li>اكتبوا العملية الخارجية <code>void PrintAbundant(int from, int to)</code> التي تطبع، كلًّا في سطر، جميع الأعداد الوافرة في المجال المغلق من <code>from</code> إلى <code>to</code>، حيث <code>1 &lt;= from &lt;= to</code>. استعملوا العملية <code>IsAbundant</code>. (6 درجات)</li><li>ماذا تطبع العملية <code>PrintAbundant(10, 20)</code>؟ وما قيمة <code>ProperSum(1)</code>؟ (4 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int ProperSum(int n)
{
    int sum = 0;
    for (int d = 1; d &lt;= n / 2; d++)
    {
        if (n % d == 0)
            sum += d;
    }
    return sum;
}</pre><span class="note">أي قاسم فعلي لا يتجاوز <code>n / 2</code>، لذلك تكفي الحلقة حتى <code>n / 2</code>؛ للعدد 1 لا تُنفَّذ الحلقة فيكون المجموع 0.</span></li><li><pre>public static bool IsAbundant(int n)
{
    return ProperSum(n) &gt; n;
}</pre></li><li><pre>public static void PrintAbundant(int from, int to)
{
    for (int n = from; n &lt;= to; n++)
    {
        if (IsAbundant(n))
            Console.WriteLine(n);
    }
}</pre></li><li>تطبع <code>PrintAbundant(10, 20)</code> الأعداد: <code>12</code> ثم <code>18</code> ثم <code>20</code>. (مجموع قواسم 18 هو 21، ومجموع قواسم 20 هو 22؛ أما 10 فمجموعه 8 و16 مجموعه 15.) و<code>ProperSum(1)</code> تعيد <code>0</code>. <span class="note">اختبار: العدد 6 «تام»: مجموع قواسمه 6، فليس وافرًا.</span></li></ol>`
  },
  {
    id: 'B05', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'تصنيف قراءات غرف',
    source: 'مستوحى من نموذج 899371، صيف 2026، سؤال 2',
    body: `<p>كل قراءة هي عدد صحيح غير سالب. تُصنَّف القراءة «منخفضة» إذا كانت أصغر من <code>low</code>، و«مرتفعة» إذا كانت أكبر من <code>high</code>، و«ضمن المجال» في غير ذلك. افترضوا <code>0 &lt;= low &lt;= high</code>. مثال: عندما <code>low = 10</code> و<code>high = 20</code> يكون تصنيف القراءات <code>{9, 10, 20, 21, 15}</code> هو <code>{-1, 0, 0, 1, 0}</code>.</p><ol><li>اكتبوا العملية الخارجية <code>int Category(int value, int low, int high)</code> التي تعيد <code>-1</code> للقراءة المنخفضة، و<code>1</code> للمرتفعة، و<code>0</code> للقراءة ضمن المجال. (7 درجات)</li><li>اكتبوا العملية الخارجية <code>int[] Classify(int[] readings, int low, int high)</code> التي تعيد مصفوفة جديدة تحوي تصنيف كل قراءة، بالترتيب نفسه، دون تغيير المصفوفة <code>readings</code>. استعملوا العملية <code>Category</code>. (10 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountInRange(int[] categories)</code> التي تستقبل مصفوفة تصنيفات (ناتجة عن <code>Classify</code>) وتعيد عدد القراءات التي هي ضمن المجال. قد تكون المصفوفة فارغة. (8 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int Category(int value, int low, int high)
{
    if (value &lt; low)
        return -1;
    if (value &gt; high)
        return 1;
    return 0;
}</pre></li><li><pre>public static int[] Classify(int[] readings, int low, int high)
{
    int[] result = new int[readings.Length];
    for (int i = 0; i &lt; readings.Length; i++)
        result[i] = Category(readings[i], low, high);
    return result;
}</pre><span class="note">الطول يساوي <code>readings.Length</code> والمصفوفة الأصلية لا تُعدَّل.</span></li><li><pre>public static int CountInRange(int[] categories)
{
    int count = 0;
    for (int i = 0; i &lt; categories.Length; i++)
    {
        if (categories[i] == 0)
            count++;
    }
    return count;
}</pre><span class="note">للمصفوفة الفارغة لا تُنفَّذ الحلقة فتعيد العملية 0. مثال: للتصنيفات <code>{-1, 0, 0, 1, 0}</code> تعيد 3.</span></li></ol>`
  },
  {
    id: 'B06', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'نقل العناصر مع حفظ ترتيبها',
    source: 'مستوحى من نموذج 899371، صيف 2025، سؤال 2',
    body: `<p>معطاة مصفوفة أعداد صحيحة <code>a</code> (قد تكون فارغة، وقد تحتوي أعدادًا سالبة). نريد ترتيب عناصرها بحيث تأتي أولًا مضاعفات العدد 3، ثم بقية الأعداد، مع الحفاظ على الترتيب الأصلي داخل كل مجموعة. مثال: المصفوفة <code>{5, 3, 8, 6, 0, 7}</code> تصبح <code>{3, 6, 0, 5, 8, 7}</code>.</p><ol><li>اكتبوا العملية الخارجية <code>int[] MultiplesFirst(int[] a)</code> التي تعيد مصفوفة جديدة بالترتيب المطلوب، دون تغيير المصفوفة <code>a</code>. (10 درجات)</li><li>اكتبوا العملية الخارجية <code>void MultiplesFirstInPlace(int[] a)</code> التي تُحدِث الترتيب المطلوب في المصفوفة <code>a</code> نفسها (لا تعيد مصفوفة). يُسمح باستعمال مصفوفة مساعدة. (10 درجات)</li><li>كيف يتعامل الحل مع العدد 0 ومع مصفوفة لا تحتوي أي مضاعف للعدد 3؟ (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int[] MultiplesFirst(int[] a)
{
    int[] result = new int[a.Length];
    int k = 0;
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (a[i] % 3 == 0)
        {
            result[k] = a[i];
            k++;
        }
    }
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (a[i] % 3 != 0)
        {
            result[k] = a[i];
            k++;
        }
    }
    return result;
}</pre><span class="note">المرور الأول ينسخ المضاعفات بالترتيب، والثاني ينسخ الباقي بالترتيب؛ المؤشر <code>k</code> يستمر بينهما.</span></li><li><pre>public static void MultiplesFirstInPlace(int[] a)
{
    int[] temp = new int[a.Length];
    int k = 0;
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (a[i] % 3 == 0)
        {
            temp[k] = a[i];
            k++;
        }
    }
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (a[i] % 3 != 0)
        {
            temp[k] = a[i];
            k++;
        }
    }
    for (int i = 0; i &lt; a.Length; i++)
        a[i] = temp[i];
}</pre></li><li>الصفر مضاعف للعدد 3 (<code>0 % 3 == 0</code>) فيدخل المجموعة الأولى ويحافظ على موضعه النسبي بين المضاعفات (في المثال: 3، 6، 0). وإذا لم يوجد مضاعف فلن يُنسخ شيء في المرور الأول، وتُنسخ كل العناصر في المرور الثاني فتبقى المصفوفة كما هي (<code>{1, 2, 4}</code> تبقى <code>{1, 2, 4}</code>). <span class="note">الأعداد السالبة تعمل أيضًا: <code>-3 % 3 == 0</code> لكن <code>-2 % 3 == -2</code> وهو ≠ 0، لذلك نفحص «يساوي 0» ولا نفحص «يساوي 1».</span></li></ol>`
  },
  {
    id: 'B07', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'تتابع المحطّات',
    source: 'مستوحى من نموذج 899371، صيف 2026 ب، سؤال 2',
    body: `<p>تمثّل المصفوفة <code>heights</code> ارتفاعات (أعدادًا صحيحة غير سالبة) محطّات حسب ترتيب مرور المتنزّه عليها. في المصفوفة محطّة واحدة على الأقل. نسمّي «ارتفاعًا ملائمًا» كل زوج من محطتين متجاورتين <code>heights[i]</code> و<code>heights[i + 1]</code> يزيد فيه الارتفاع بمقدار <code>step</code> أو أكثر (<code>step &gt; 0</code>).</p><p>مثال: للمصفوفة <code>{3, 5, 9, 12, 4, 6, 10, 10, 15}</code> و<code>step = 2</code> عدد الأزواج الملائمة هو 6.</p><ol><li>اكتبوا العملية الخارجية <code>int CountRises(int[] heights, int step)</code> التي تعيد عدد الأزواج الملائمة. (8 درجات)</li><li>اكتبوا العملية الخارجية <code>int LongestChainStart(int[] heights, int step)</code> التي تعيد المؤشر <code>i</code> الذي يبدأ عنده أطول تسلسل متتالٍ من الأزواج الملائمة (الزوج الأوّل في التسلسل هو <code>heights[i], heights[i + 1]</code>). إذا لم يوجد زوج ملائم أعيدوا <code>-1</code>؛ وعند وجود أكثر من تسلسل بالطول الأكبر أعيدوا بداية التسلسل الأول. (12 درجة)</li><li>ما قيمة كلٍّ من العمليتين للمثال أعلاه؟ ما الفرق بين عدد الأزواج في التسلسل وعدد المحطّات فيه؟ (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int CountRises(int[] heights, int step)
{
    int count = 0;
    for (int i = 0; i &lt; heights.Length - 1; i++)
    {
        if (heights[i + 1] - heights[i] &gt;= step)
            count++;
    }
    return count;
}</pre><span class="note">الحلقة حتى <code>Length - 2</code> لأن كل زوج يستعمل <code>i + 1</code>؛ لمصفوفة من عنصر واحد لا يوجد أزواج فتعيد 0.</span></li><li><pre>public static int LongestChainStart(int[] heights, int step)
{
    int bestStart = -1, bestLen = 0;
    int curLen = 0;
    for (int i = 0; i &lt; heights.Length - 1; i++)
    {
        if (heights[i + 1] - heights[i] &gt;= step)
        {
            curLen++;
            if (curLen &gt; bestLen)
            {
                bestLen = curLen;
                bestStart = i - curLen + 1;
            }
        }
        else
            curLen = 0;
    }
    return bestStart;
}</pre><span class="note">نحسب طول التسلسل الجاري <code>curLen</code> ونصفّره عند أول زوج غير ملائم. نحدّث الأفضل فقط عند «أكبر تمامًا» فيبقى التسلسل الأول عند التعادل. بداية التسلسل = <code>i - curLen + 1</code>.</span></li><li>للمثال: <code>CountRises</code> تعيد <code>6</code>. الأزواج الملائمة عند <code>i = 0, 1, 2, 4, 5, 7</code> (الأزواج <code>(12, 4)</code> و<code>(10, 10)</code> غير ملائمة). أطول تسلسل هو الأزواج عند 0 و1 و2 (طوله 3)، فتعيد <code>LongestChainStart</code> القيمة <code>0</code>. تسلسل من <code>p</code> زوجًا يمرّ على <code>p + 1</code> محطة، لأن كل زوج يشترك مع الذي يليه في محطة. للمصفوفة <code>{4}</code> تعيد العمليتان <code>0</code> و<code>-1</code>.</li></ol>`
  },
  {
    id: 'B08', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'رموز الحجز',
    source: 'مستوحى من نموذج 899371، صيف 2026، سؤال 3',
    body: `<p>رمز الحجز نص غير فارغ يتكوّن من أحرف إنجليزية كبيرة فقط (<code>A</code> إلى <code>Z</code>)، وقد تتكرّر الأحرف. نقول عن رمزين إنهما «متكافئان» إذا ظهر كل حرف في الرمز الأول بالعدد نفسه من المرات التي يظهر فيها في الرمز الثاني. مثلًا <code>"ABC"</code> و<code>"CAB"</code> متكافئان، أما <code>"AAB"</code> و<code>"ABB"</code> فغير متكافئين.</p><ol><li>اكتبوا العملية الخارجية <code>int CountLetter(string code, char ch)</code> التي تعيد عدد مرات ظهور الحرف <code>ch</code> في النص <code>code</code>. (7 درجات)</li><li>اكتبوا العملية الخارجية <code>bool SameLetters(string a, string b)</code> التي تعيد <code>true</code> إذا كان الرمزان متكافئين. لا تفترضوا أن لهما الطول نفسه. استعملوا العملية <code>CountLetter</code>. (10 درجات)</li><li>اكتبوا العملية الخارجية <code>void PrintSamePairs(string[] codes)</code> التي تطبع كل زوج مؤشرين <code>i</code> و<code>j</code> (<code>i &lt; j</code>) يكون الرمزان عندهما متكافئين، بالشكل <code>i j</code> في سطر مستقل، ومرّة واحدة لكل زوج. استعملوا العملية <code>SameLetters</code>. (8 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int CountLetter(string code, char ch)
{
    int count = 0;
    for (int i = 0; i &lt; code.Length; i++)
    {
        if (code[i] == ch)
            count++;
    }
    return count;
}</pre></li><li><pre>public static bool SameLetters(string a, string b)
{
    for (char ch = 'A'; ch &lt;= 'Z'; ch++)
    {
        if (CountLetter(a, ch) != CountLetter(b, ch))
            return false;
    }
    return true;
}</pre><span class="note">إذا اختلف الطولان فلا بدّ أن يختلف عدد حرف ما، فتعيد العملية <code>false</code> دون فحص إضافي: لا حاجة لمقارنة الطولين صراحة.</span></li><li><pre>public static void PrintSamePairs(string[] codes)
{
    for (int i = 0; i &lt; codes.Length - 1; i++)
    {
        for (int j = i + 1; j &lt; codes.Length; j++)
        {
            if (SameLetters(codes[i], codes[j]))
                Console.WriteLine(i + " " + j);
        }
    }
}</pre><span class="note">للمصفوفة <code>{"ABC", "CAB", "AAB", "BCA", "BAA"}</code> تطبع: <code>0 1</code>، <code>0 3</code>، <code>1 3</code>، <code>2 4</code>. الشرط <code>j = i + 1</code> يمنع مقارنة الرمز بنفسه ويمنع تكرار الزوج بترتيب معاكس.</span></li></ol>`
  },
  {
    id: 'B09', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'درجات بحسب الرمز',
    source: 'مستوحى من نموذج 899371، صيف 2026، سؤال 4',
    body: `<p>لكل مشاركة رمز فريق (عدد صحيح من 0 إلى 9) ودرجة (عدد صحيح غير سالب). المصفوفتان <code>team</code> و<code>grade</code> متساويتان في الطول، والقيمتان عند المؤشر نفسه تخصّان المشاركة نفسها (قد تكون المصفوفتان فارغتين). مثال: <code>team = {2, 5, 2, 7, 5, 2}</code> و<code>grade = {80, 90, 60, 100, 70, 70}</code>.</p><ol><li>اكتبوا العملية الخارجية <code>int[] TeamSums(int[] team, int[] grade)</code> التي تعيد مصفوفة طولها 10، تحوي كل خانة مجموع درجات الفريق الذي رمزه يساوي مؤشر الخانة. (8 درجات)</li><li>اكتبوا العملية الخارجية <code>int BestTeam(int[] team, int[] grade)</code> التي تعيد رمز الفريق الذي مجموع درجاته أكبر ما يمكن؛ عند التعادل أعيدوا الرمز الأصغر. استعملوا العملية <code>TeamSums</code>. (7 درجات)</li><li>اكتبوا العملية الخارجية <code>int BestAverageTeam(int[] team, int[] grade)</code> التي تعيد رمز الفريق الذي <b>معدّل</b> درجاته أكبر ما يمكن (عند التعادل الرمز الأصغر)، بعد استبعاد الفرق التي لا مشاركات لها. إذا لم توجد أي مشاركة أعيدوا <code>-1</code>. (10 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int[] TeamSums(int[] team, int[] grade)
{
    int[] sums = new int[10];
    for (int i = 0; i &lt; team.Length; i++)
        sums[team[i]] += grade[i];
    return sums;
}</pre><span class="note">للمثال: الخانة 2 تحوي 210، والخانة 5 تحوي 160، والخانة 7 تحوي 100، وجميع الخانات الأخرى 0.</span></li><li><pre>public static int BestTeam(int[] team, int[] grade)
{
    int[] sums = TeamSums(team, grade);
    int best = 0;
    for (int t = 1; t &lt; 10; t++)
    {
        if (sums[t] &gt; sums[best])
            best = t;
    }
    return best;
}</pre><span class="note">نبدأ من الفريق 0 ونستبدل عند «أكبر تمامًا» فقط، فيبقى الرمز الأصغر عند التعادل. للمثال تعيد 2 (المجموع 210). إذا كانت المصفوفتان فارغتين فكل المجاميع 0 وتعيد 0.</span></li><li><pre>public static int BestAverageTeam(int[] team, int[] grade)
{
    int[] sums = new int[10];
    int[] counts = new int[10];
    for (int i = 0; i &lt; team.Length; i++)
    {
        sums[team[i]] += grade[i];
        counts[team[i]]++;
    }
    int best = -1;
    double bestAvg = 0;
    for (int t = 0; t &lt; 10; t++)
    {
        if (counts[t] &gt; 0)
        {
            double avg = (double)sums[t] / counts[t];
            if (best == -1 || avg &gt; bestAvg)
            {
                best = t;
                bestAvg = avg;
            }
        }
    }
    return best;
}</pre><span class="note">نحتاج مصفوفة ثانية <code>counts</code> لعدد المشاركات. المعدّل يُحسب بالقسمة الحقيقية <code>(double)</code> (وإلا ضاع الجزء الكسري). للمثال: معدّل الفريق 2 هو 70، والفريق 5 هو 80، والفريق 7 هو 100، فتعيد العملية 7 بينما تعيد <code>BestTeam</code> القيمة 2.</span></li></ol>`
  },
  {
    id: 'B10', track: 'basics', topic: 'الفئات والكائنات',
    title: 'سجلّ استعارات',
    source: 'مستوحى من نموذج 899371، صيف 2025، سؤال 4',
    body: `<p>في الفئة <code>Loan</code> (استعارة كتاب) الصفات الخاصة الآتية: رمز الفرع <code>int branch</code> (من 0 إلى 9)، وعدد الأيام <code>int days</code> (موجب)، والقيمة المنطقية <code>bool returned</code> التي تدلّ على إعادة الكتاب. افترضوا أنّ عمليات القراءة <code>GetBranch()</code> و<code>GetDays()</code> و<code>GetReturned()</code> موجودة.</p><ol><li>اكتبوا العملية البنائية <code>Loan(int branch, int days)</code> التي تهيّئ الرمز وعدد الأيام بالقيمتين المستلمتين وتجعل <code>returned</code> تساوي <code>false</code>. (6 درجات)</li><li>اكتبوا العملية الداخلية <code>bool IsLate(int limit)</code> التي تعيد <code>true</code> إذا كانت الاستعارة لم تُعَدْ وكان عدد أيامها أكبر من <code>limit</code>، و<code>false</code> في غير ذلك. افترضوا <code>limit &gt;= 0</code>. (7 درجات)</li><li>اكتبوا العملية الخارجية <code>int[] LateByBranch(Loan[] loans, int limit)</code> التي تعيد مصفوفة طولها 10، تحوي كل خانة عدد الاستعارات المتأخّرة في الفرع الذي رمزه يساوي مؤشر الخانة. استعملوا العملية <code>IsLate</code>. المصفوفة <code>loans</code> لا تحتوي <code>null</code> وقد تكون فارغة. (12 درجة)</li></ol>`,
    solution: `<ol><li><pre>public Loan(int branch, int days)
{
    this.branch = branch;
    this.days = days;
    this.returned = false;
}</pre></li><li><pre>public bool IsLate(int limit)
{
    return !returned &amp;&amp; days &gt; limit;
}</pre></li><li><pre>public static int[] LateByBranch(Loan[] loans, int limit)
{
    int[] result = new int[10];
    for (int i = 0; i &lt; loans.Length; i++)
    {
        if (loans[i].IsLate(limit))
            result[loans[i].GetBranch()]++;
    }
    return result;
}</pre><span class="note">مثال: عند <code>limit = 7</code> وللاستعارات <code>(2, 8, false)</code> و<code>(2, 7, false)</code> و<code>(9, 12, true)</code> و<code>(2, 10, false)</code> تكون الخانة 2 تساوي 2 وجميع الخانات الأخرى 0 (الأيام 7 ليست أكبر من 7، والاستعارة المُعادة لا تُحسب). للمصفوفة الفارغة تعيد مصفوفة من عشرة أصفار.</span></li></ol>`
  },
  {
    id: 'B11', track: 'basics', topic: 'الفئات والكائنات',
    title: 'نشاطات مشتركة',
    source: 'مستوحى من نموذج 899371، صيف 2026 ب، سؤال 5',
    body: `<p>تمثّل الفئة <code>Student</code> طالبًا. صفاتها الخاصة: <code>string name</code> و<code>int[] activities</code> (رموز النشاطات التي يشارك فيها الطالب). لا يتكرّر رمز النشاط داخل مصفوفة الطالب الواحد، وقد تكون المصفوفة فارغة. افترضوا أنّ العملية البنائية <code>Student(string name, int[] activities)</code> وعمليتي القراءة <code>GetName()</code> و<code>GetActivities()</code> موجودة.</p><ol><li>اكتبوا داخل الفئة العملية <code>int SharedCount(Student other)</code> التي تعيد عدد رموز النشاطات المشتركة بين الطالب الحالي والطالب <code>other</code>. (10 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountPairs(Student[] students, int k)</code> التي تعيد عدد أزواج الطلاب المختلفين الذين يشتركون في <code>k</code> نشاطات على الأقل (<code>k &gt;= 1</code>). يُحسب كل زوج مرة واحدة. <code>students</code> لا تحتوي <code>null</code>. استعملوا العملية <code>SharedCount</code>. (10 درجات)</li><li>ما تعقيد زمن التشغيل للعملية <code>CountPairs</code> بدلالة عدد الطلاب <code>n</code> وأكبر طول <code>m</code> لمصفوفة نشاطات؟ علّلوا. (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public int SharedCount(Student other)
{
    int[] mine = this.activities;
    int[] theirs = other.GetActivities();
    int count = 0;
    for (int i = 0; i &lt; mine.Length; i++)
    {
        for (int j = 0; j &lt; theirs.Length; j++)
        {
            if (mine[i] == theirs[j])
                count++;
        }
    }
    return count;
}</pre><span class="note">لا يتكرّر الرمز داخل مصفوفة الطالب، لذلك كل رمز مشترك يُعدّ مرة واحدة بالضبط.</span></li><li><pre>public static int CountPairs(Student[] students, int k)
{
    int pairs = 0;
    for (int i = 0; i &lt; students.Length - 1; i++)
    {
        for (int j = i + 1; j &lt; students.Length; j++)
        {
            if (students[i].SharedCount(students[j]) &gt;= k)
                pairs++;
        }
    }
    return pairs;
}</pre><span class="note">مثال: للطلاب <code>{1, 2}</code> و<code>{2, 3}</code> و<code>{2}</code> و<code>{}</code>: عند <code>k = 1</code> تعيد 3 (الأزواج 0-1 و0-2 و1-2)، وعند <code>k = 2</code> تعيد 0. الشرط <code>j = i + 1</code> يضمن عدّ كل زوج مرة واحدة ومنع مقارنة الطالب بنفسه.</span></li><li>عدد الأزواج حوالي <code>n²/2</code>، وفي كل زوج تنفّذ <code>SharedCount</code> حلقتين متداخلتين حتى <code>m</code> لكلٍّ منهما، أي <code>m²</code>. التعقيد: <code>O(n² · m²)</code>.</li></ol>`
  },
  {
    id: 'B12', track: 'basics', topic: 'الفئات والكائنات',
    title: 'دروس ومواعيد',
    source: 'مستوحى من نموذج 899371، صيف 2024، سؤال 5',
    body: `<p>للفئة <code>Lesson</code> (درس) الصفات الخاصة الصحيحة: ساعة البدء <code>hour</code> (من 0 إلى 23)، ودقيقة البدء <code>minute</code> (من 0 إلى 59)، والمدة بالدقائق <code>duration</code>، ورمز الموضوع <code>topic</code> (من 0 إلى 9). كل درس يبدأ وينتهي في اليوم نفسه. افترضوا أنّ العملية البنائية <code>Lesson(int hour, int minute, int duration, int topic)</code> وعمليات القراءة <code>GetHour()</code> و<code>GetMinute()</code> و<code>GetDuration()</code> و<code>GetTopic()</code> موجودة.</p><ol><li>اكتبوا داخل الفئة العملية <code>bool StartsBefore(Lesson other)</code> التي تعيد <code>true</code> إذا بدأ الدرس الحالي قبل الدرس <code>other</code> (يبدأ الدرسان في اليوم نفسه، وبدء الدرسين في اللحظة نفسها ليس «قبل»). (8 درجات)</li><li>اكتبوا العملية الخارجية <code>int EarliestIndex(Lesson[] lessons)</code> التي تعيد مؤشر الدرس الذي يبدأ أوّلًا في مصفوفة غير فارغة لا تحتوي <code>null</code>؛ عند التعادل أعيدوا المؤشر الأصغر. استعملوا العملية <code>StartsBefore</code>. (9 درجات)</li><li>اكتبوا العملية الخارجية <code>int[] MinutesByTopic(Lesson[] lessons)</code> التي تعيد مصفوفة طولها 10، تحوي كل خانة مجموع مدد الدروس (بالدقائق) التي رمز موضوعها يساوي مؤشر الخانة. (8 درجات)</li></ol>`,
    solution: `<ol><li><pre>public bool StartsBefore(Lesson other)
{
    int mine = hour * 60 + minute;
    int theirs = other.GetHour() * 60 + other.GetMinute();
    return mine &lt; theirs;
}</pre><span class="note">نحوّل وقت البدء إلى «دقائق منذ منتصف الليل» لنقارن بعدد واحد: <code>hour * 60 + minute</code>.</span></li><li><pre>public static int EarliestIndex(Lesson[] lessons)
{
    int best = 0;
    for (int i = 1; i &lt; lessons.Length; i++)
    {
        if (lessons[i].StartsBefore(lessons[best]))
            best = i;
    }
    return best;
}</pre><span class="note">الاستبدال فقط عند «يبدأ قبل» الصارمة، فيبقى المؤشر الأصغر عند التعادل. مثال: للدروس (9:30، 8:15، 8:15، 13:00) تعيد 1.</span></li><li><pre>public static int[] MinutesByTopic(Lesson[] lessons)
{
    int[] minutes = new int[10];
    for (int i = 0; i &lt; lessons.Length; i++)
        minutes[lessons[i].GetTopic()] += lessons[i].GetDuration();
    return minutes;
}</pre><span class="note">مثال: للدروس <code>(9,30,45,3)</code> و<code>(8,15,60,3)</code> و<code>(8,15,30,7)</code> و<code>(13,0,90,0)</code> تحوي الخانة 3 القيمة 105، والخانة 0 القيمة 90، والخانة 7 القيمة 30.</span></li></ol>`
  },
  {
    id: 'B13', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'مصفوفة ذات بعدين',
    source: '',
    body: `<p>تمثّل المصفوفة ذات البعدين <code>int[,] visitors</code> (أعدادًا صحيحة غير سالبة) عدد زوّار قاعات معرض: كل صف يمثّل يومًا، وكل عمود يمثّل قاعة. في المصفوفة صف واحد وعمود واحد على الأقل. مثال:</p><pre>visitors = { {3, 1, 5},
             {2, 4, 0},
             {1, 6, 2},
             {4, 1, 3} }</pre><ol><li>اكتبوا العملية الخارجية <code>int HallTotal(int[,] visitors, int hall)</code> التي تعيد مجموع زوّار القاعة التي مؤشرها <code>hall</code> (مؤشر عمود صالح) في جميع الأيام. (6 درجات)</li><li>اكتبوا العملية الخارجية <code>int BusiestDay(int[,] visitors)</code> التي تعيد مؤشر اليوم الذي له أكبر مجموع زوّار؛ عند التعادل أعيدوا مؤشر اليوم الأول. (10 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountAlwaysVisited(int[,] visitors)</code> التي تعيد عدد القاعات التي زارها شخص واحد على الأقل في <b>كل</b> يوم. (9 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int HallTotal(int[,] visitors, int hall)
{
    int sum = 0;
    for (int day = 0; day &lt; visitors.GetLength(0); day++)
        sum += visitors[day, hall];
    return sum;
}</pre><span class="note"><code>GetLength(0)</code> عدد الصفوف (الأيام) و<code>GetLength(1)</code> عدد الأعمدة (القاعات).</span></li><li><pre>public static int BusiestDay(int[,] visitors)
{
    int bestDay = 0, bestSum = -1;
    for (int day = 0; day &lt; visitors.GetLength(0); day++)
    {
        int sum = 0;
        for (int hall = 0; hall &lt; visitors.GetLength(1); hall++)
            sum += visitors[day, hall];
        if (sum &gt; bestSum)
        {
            bestSum = sum;
            bestDay = day;
        }
    }
    return bestDay;
}</pre><span class="note">نبدأ بـ <code>bestSum = -1</code> لأن المجاميع غير سالبة فيُستبدل الأفضل في أول يوم. الاستبدال عند «أكبر تمامًا» يُبقي اليوم الأول عند التعادل.</span></li><li><pre>public static int CountAlwaysVisited(int[,] visitors)
{
    int count = 0;
    for (int hall = 0; hall &lt; visitors.GetLength(1); hall++)
    {
        bool always = true;
        for (int day = 0; day &lt; visitors.GetLength(0); day++)
        {
            if (visitors[day, hall] == 0)
                always = false;
        }
        if (always)
            count++;
    }
    return count;
}</pre><span class="note">نفحص كل قاعة (عمود) أولًا، ثم نمرّ على الأيام؛ الراية <code>always</code> تصبح <code>false</code> عند أول يوم بلا زوّار.</span><br>للتحقق، للمصفوفة المعطاة: مجموع زوّار القاعة 1 (<code>hall = 1</code>): 1 + 4 + 6 + 1 = <code>12</code>. مجاميع الأيام: 9، 6، 9، 8؛ أكبرها 9 في اليومين 0 و2، فتعيد <code>BusiestDay</code> القيمة <code>0</code>. القاعتان 0 و1 فيهما زوّار كل يوم، أما القاعة 2 ففيها صفر في اليوم 1، فتعيد <code>CountAlwaysVisited</code> القيمة <code>2</code>.</li></ol>`
  },
  {
    id: 'B14', track: 'basics', topic: 'الفئات والكائنات',
    title: 'تواريخ ومواعيد',
    source: 'مستوحى من نموذج 899371، صيف 2026، سؤال 5',
    body: `<p>للفئة <code>Date</code> الصفات الخاصة الصحيحة <code>day</code> و<code>month</code> و<code>year</code>. وللفئة <code>Meeting</code> (اجتماع) الصفتان الخاصتان: <code>string hall</code> (اسم القاعة) و<code>Date date</code>. التواريخ صالحة، والكائنات ليست <code>null</code>. افترضوا أنّ العمليتين البنائيتين <code>Date(int day, int month, int year)</code> و<code>Meeting(string hall, Date date)</code> وعمليات القراءة <code>GetDay()</code> و<code>GetMonth()</code> و<code>GetYear()</code> و<code>GetHall()</code> و<code>GetDate()</code> موجودة.</p><ol><li>اكتبوا داخل الفئة <code>Date</code> العملية <code>bool IsBefore(Date other)</code> التي تعيد <code>true</code> إذا كان التاريخ الحالي يسبق التاريخ <code>other</code> زمنيًا (التاريخان المتساويان: <code>false</code>). (9 درجات)</li><li>اكتبوا العملية الخارجية <code>Meeting Earliest(Meeting[] meetings)</code> التي تعيد الاجتماع ذا التاريخ الأقدم في مصفوفة غير فارغة؛ عند التعادل أعيدوا الاجتماع الذي يظهر أولًا في المصفوفة. استعملوا العملية <code>IsBefore</code>. (8 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountInMonth(Meeting[] meetings, int month, int year)</code> التي تعيد عدد الاجتماعات التي تقع في الشهر <code>month</code> من السنة <code>year</code>. (8 درجات)</li></ol>`,
    solution: `<ol><li><pre>public bool IsBefore(Date other)
{
    if (year != other.GetYear())
        return year &lt; other.GetYear();
    if (month != other.GetMonth())
        return month &lt; other.GetMonth();
    return day &lt; other.GetDay();
}</pre><span class="note">نقارن السنة أولًا؛ إذا تساوت فالشهر؛ إذا تساوى فاليوم. التاريخان المتساويان يصلان إلى السطر الأخير ويعيدان <code>false</code> لأن <code>day &lt; day</code> خاطئ.</span></li><li><pre>public static Meeting Earliest(Meeting[] meetings)
{
    Meeting best = meetings[0];
    for (int i = 1; i &lt; meetings.Length; i++)
    {
        if (meetings[i].GetDate().IsBefore(best.GetDate()))
            best = meetings[i];
    }
    return best;
}</pre><span class="note">نبدأ بأول اجتماع ونستبدل عند «أقدم تمامًا» فقط، فيبقى أول ظهور عند التعادل.</span></li><li><pre>public static int CountInMonth(Meeting[] meetings, int month, int year)
{
    int count = 0;
    for (int i = 0; i &lt; meetings.Length; i++)
    {
        Date d = meetings[i].GetDate();
        if (d.GetMonth() == month &amp;&amp; d.GetYear() == year)
            count++;
    }
    return count;
}</pre><span class="note">مثال: للتواريخ (14/3/2026، 2/3/2026، 30/12/2025، 30/12/2025، 5/3/2026) تعيد <code>CountInMonth(m, 3, 2026)</code> القيمة 3، وتعيد <code>Earliest</code> أول اجتماع بتاريخ 30/12/2025. ويجب فحص الشهر <b>والسنة</b> معًا.</span></li></ol>`
  },
  {
    id: 'B15', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'تفحّص النصوص',
    source: 'مستوحى من نموذج 899371، صيف 2026 ب، سؤال 6',
    body: `<p>كل نص في هذا السؤال غير فارغ، وتُقارَن الأحرف كما هي (الحرف الكبير يختلف عن الصغير). يُسمح باستعمال <code>Length</code> والمؤشر <code>s[i]</code> والعملية <code>IndexOf</code> فقط من عمليات النصوص.</p><ol><li>اكتبوا العملية الخارجية <code>bool IsPalindrome(string s)</code> التي تعيد <code>true</code> إذا قُرئ النص بصورة متطابقة من اليمين إلى اليسار ومن اليسار إلى اليمين (مثل <code>"abcba"</code> و<code>"abba"</code>). (8 درجات)</li><li>اكتبوا العملية الخارجية <code>bool IsSpecial(string s)</code> التي تعيد <code>true</code> إذا قُرئ النص بصورة متطابقة من الجهتين <b>و</b>احتوى ثلاثة أحرف مختلفة بالضبط (مثل <code>"abcba"</code> و<code>"aabcbaa"</code>، ولا ينطبق ذلك على <code>"abba"</code> ولا على <code>"abcab"</code> ولا على <code>"abcdcba"</code>). استعملوا العملية <code>IsPalindrome</code>. (10 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountSpecial(string[] words)</code> التي تعيد عدد النصوص التي تحقّق الشرط في <code>IsSpecial</code> داخل المصفوفة <code>words</code>. (7 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool IsPalindrome(string s)
{
    for (int i = 0; i &lt; s.Length / 2; i++)
    {
        if (s[i] != s[s.Length - 1 - i])
            return false;
    }
    return true;
}</pre><span class="note">نقارن الحرف الأول بالأخير، والثاني بما قبل الأخير... حتى منتصف النص؛ العنصر الأوسط (إن كان الطول فرديًا) لا يحتاج مقارنة. النص ذو الحرف الواحد يعيد <code>true</code>.</span></li><li><pre>public static bool IsSpecial(string s)
{
    if (!IsPalindrome(s))
        return false;
    int distinct = 0;
    for (int i = 0; i &lt; s.Length; i++)
    {
        if (s.IndexOf(s[i]) == i)
            distinct++;
    }
    return distinct == 3;
}</pre><span class="note">نعدّ الأحرف المختلفة بعدّ كل حرف عند <b>أول ظهور له فقط</b>: <code>s.IndexOf(s[i]) == i</code>. أمثلة: "abba" لها حرفان مختلفان فتعيد false؛ "abcab" ليست متطابقة من الجهتين؛ "abcdcba" فيها أربعة أحرف.</span></li><li><pre>public static int CountSpecial(string[] words)
{
    int count = 0;
    for (int i = 0; i &lt; words.Length; i++)
    {
        if (IsSpecial(words[i]))
            count++;
    }
    return count;
}</pre><span class="note">مثال: للمصفوفة <code>{"abcba", "abba", "xyzzyx", "aabcbaa", "cbabc", "q"}</code> تعيد 4. لا يُغيَّر حجم الحرف: <code>"aBcBa"</code> نص خاص (الأحرف a وB وc).</span></li></ol>`
  },
  {
    id: 'B16', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'مقارنة مسارين مختلفي الطول',
    source: 'مستوحى من نموذج 899381، صيف 2022، سؤال 1',
    body: `<p>تمثّل المصفوفتان <code>a</code> و<code>b</code> (غير فارغتين) قياسات يومية لمسارين، ويمكن أن يختلف طولاهما. القياسات أعداد صحيحة غير سالبة، والفرق المطلق بين قياسَي اليوم نفسه يقع ضمن مجال <code>int</code>. القياسان عند المؤشر نفسه يخصّان اليوم نفسه. مثال: <code>a = {4, 9, 2, 7}</code> و<code>b = {6, 1, 8, 3, 5, 10}</code>.</p><ol><li>اكتبوا العملية الخارجية <code>int[] Differences(int[] a, int[] b)</code> التي تعيد مصفوفة جديدة طولها طول المصفوفة الأقصر، تحوي كل خانة الفرق المطلق بين قياسَي المسارين في اليوم نفسه. (8 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountAbove(int[] a, int[] b, int limit)</code> التي تعيد عدد الأيام المشتركة التي يزيد فيها الفرق المطلق على <code>limit</code> (<code>limit &gt;= 0</code>). استعملوا العملية <code>Differences</code>. (7 درجات)</li><li>اكتبوا العملية الخارجية <code>int[] Unmatched(int[] a, int[] b)</code> التي تعيد مصفوفة جديدة تحوي القياسات التي ليس لها يوم مقابل في المسار الآخر (أي القياسات الزائدة في نهاية المصفوفة الأطول)، بترتيبها الأصلي. إذا تساوى الطولان أعيدوا مصفوفة فارغة. لا تغيّروا المصفوفتين المعطاتين. (10 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int[] Differences(int[] a, int[] b)
{
    int n = Math.Min(a.Length, b.Length);
    int[] diff = new int[n];
    for (int i = 0; i &lt; n; i++)
        diff[i] = Math.Abs(a[i] - b[i]);
    return diff;
}</pre><span class="note">للمثال تعيد <code>{2, 8, 6, 4}</code>.</span></li><li><pre>public static int CountAbove(int[] a, int[] b, int limit)
{
    int[] diff = Differences(a, b);
    int count = 0;
    for (int i = 0; i &lt; diff.Length; i++)
    {
        if (diff[i] &gt; limit)
            count++;
    }
    return count;
}</pre><span class="note">للمثال وعند <code>limit = 5</code> تعيد 2 (الفرقان 8 و6).</span></li><li><pre>public static int[] Unmatched(int[] a, int[] b)
{
    int[] longer = a, shorter = b;
    if (b.Length &gt; a.Length)
    {
        longer = b;
        shorter = a;
    }
    int[] rest = new int[longer.Length - shorter.Length];
    for (int i = 0; i &lt; rest.Length; i++)
        rest[i] = longer[shorter.Length + i];
    return rest;
}</pre><span class="note">للمثال تعيد <code>{5, 10}</code> (سواء كان ترتيب البارامترين <code>(a, b)</code> أو <code>(b, a)</code>)، وإذا كان الطولان متساويين يكون طول المصفوفة الجديدة 0.</span></li></ol>`
  },
  {
    id: 'B17', track: 'basics', topic: 'المصفوفات والنصوص',
    title: 'مركز توازن',
    source: 'مستوحى من نموذج 899381، صيف 2020 ب، سؤال 3',
    body: `<p>مؤشر <code>i</code> في مصفوفة أعداد صحيحة <code>a</code> هو «مركز توازن» إذا كان مجموع العناصر الواقعة قبله مساويًا لمجموع العناصر الواقعة بعده. مجموع الجزء الفارغ يساوي 0. افترضوا أن المصفوفة غير فارغة وأن جميع المجاميع تقع ضمن مجال <code>int</code>. مثال: في <code>{1, 7, 3, 6, 5, 6}</code> المؤشر 3 مركز توازن لأن <code>1 + 7 + 3 = 5 + 6</code>.</p><ol><li>اكتبوا العملية الخارجية <code>bool IsBalanceCenter(int[] a, int i)</code> التي تعيد <code>true</code> إذا كان المؤشر الصالح <code>i</code> مركز توازن في <code>a</code>. (9 درجات)</li><li>اكتبوا العملية الخارجية <code>int[] AllCenters(int[] a)</code> التي تعيد مصفوفة جديدة تحوي مؤشرات جميع مراكز التوازن بترتيب ظهورها، ومصفوفة فارغة إذا لم يوجد أي مركز. استعملوا العملية <code>IsBalanceCenter</code>. (10 درجات)</li><li>ماذا تعيد <code>AllCenters</code> للمصفوفة <code>{5}</code> وللمصفوفة <code>{0, 0}</code> وللمصفوفة <code>{1, 2}</code>؟ ما تعقيد زمن التشغيل للعملية <code>AllCenters</code> بدلالة طول المصفوفة <code>n</code>؟ (6 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool IsBalanceCenter(int[] a, int i)
{
    int before = 0, after = 0;
    for (int k = 0; k &lt; i; k++)
        before += a[k];
    for (int k = i + 1; k &lt; a.Length; k++)
        after += a[k];
    return before == after;
}</pre></li><li><pre>public static int[] AllCenters(int[] a)
{
    int count = 0;
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (IsBalanceCenter(a, i))
            count++;
    }
    int[] result = new int[count];
    int k = 0;
    for (int i = 0; i &lt; a.Length; i++)
    {
        if (IsBalanceCenter(a, i))
        {
            result[k] = i;
            k++;
        }
    }
    return result;
}</pre><span class="note">لا نعرف عدد المراكز مسبقًا، لذلك نعدّها في مرور أول ثم ننشئ المصفوفة بالحجم الصحيح ونملؤها في مرور ثانٍ.</span></li><li>للمصفوفة <code>{5}</code>: المجموعان الفارغان 0 و0، فالمؤشر 0 مركز توازن وتعيد <code>{0}</code>. للمصفوفة <code>{0, 0}</code>: المؤشران 0 و1 كلاهما مركز (المجموعان 0 و0)، فتعيد <code>{0, 1}</code>. للمصفوفة <code>{1, 2}</code>: لا مركز (0 ≠ 2 و1 ≠ 0) فتعيد مصفوفة فارغة. التعقيد: <code>IsBalanceCenter</code> تمرّ على كل المصفوفة، أي <code>O(n)</code>، وتُستدعى مرتين لكل مؤشر (في كلا المرورين)، فالتعقيد الكلي <code>O(n²)</code>. <span class="note">يمكن الوصول إلى <code>O(n)</code> بحساب المجموع الكلي أولًا ثم تحديث المجموع الواقع قبل المؤشر أثناء مرور واحد.</span></li></ol>`
  },
  {
    id: 'B18', track: 'basics', topic: 'التتبّع والحلقات',
    title: 'آلات تعمل معًا',
    source: 'مستوحى من نموذج 899381، صيف 2024، سؤال 3',
    body: `<p>المصفوفة <code>times</code> (غير فارغة) تحوي الزمن الصحيح الموجب بالثواني الذي تحتاجه كل آلة لإنتاج قطعة واحدة. تبدأ جميع الآلات العمل معًا عند الزمن 0. بعد إكمال كل قطعة تتوقّف الآلة ثانيتين، ثم تبدأ القطعة التالية. القطعة تُحسب «مكتملة» فقط إذا انتهى إنتاجها في لحظة لا تتجاوز الزمن المعطى. افترضوا أن جميع القيم والمجاميع ضمن مجال <code>int</code>. مثال: للمصفوفة <code>{3, 5}</code> تُكمل الآلة الأولى قطعها عند الثواني 3 و8 و13...، والثانية عند 5 و12 و19...</p><ol><li>اكتبوا العملية الخارجية <code>int PiecesDone(int[] times, int seconds)</code> التي تعيد مجموع القطع المكتملة في جميع الآلات بعد <code>seconds</code> ثانية (<code>seconds &gt;= 0</code>). (10 درجات)</li><li>اكتبوا العملية الخارجية <code>int MinSeconds(int[] times, int target)</code> التي تستقبل عدد قطع موجبًا <code>target</code> وتعيد أقل زمن صحيح (بالثواني) يكون فيه مجموع القطع المكتملة <code>target</code> على الأقل. استعملوا العملية <code>PiecesDone</code>. (9 درجات)</li><li>ما قيمة <code>PiecesDone(new int[] {3, 5}, 10)</code> و<code>MinSeconds(new int[] {3, 5}, 3)</code>؟ لماذا لا تُحسب القطعة التي لم يكتمل إنتاجها؟ (6 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int PiecesDone(int[] times, int seconds)
{
    int total = 0;
    for (int i = 0; i &lt; times.Length; i++)
        total += (seconds + 2) / (times[i] + 2);
    return total;
}</pre><span class="note">الآلة التي زمن قطعتها <code>t</code> تُكمل القطعة رقم <code>k</code> عند الزمن <code>k·t + 2(k − 1)</code>. الشرط <code>k·t + 2(k − 1) ≤ seconds</code> يكافئ <code>k ≤ (seconds + 2) / (t + 2)</code>، فعدد القطع هو القسمة الصحيحة <code>(seconds + 2) / (t + 2)</code>.</span></li><li><pre>public static int MinSeconds(int[] times, int target)
{
    int seconds = 0;
    while (PiecesDone(times, seconds) &lt; target)
        seconds++;
    return seconds;
}</pre><span class="note">الحلقة تنتهي لأن كل آلة تنتج قطعة كل <code>t + 2</code> ثانية على الأكثر، فيزداد المجموع بلا حدّ مع <code>seconds</code>.</span></li><li><table class="tr"><tr><th>seconds</th><th>الآلة 3</th><th>الآلة 5</th><th>المجموع</th></tr><tr><td>3</td><td>1</td><td>0</td><td>1</td></tr><tr><td>5</td><td>1</td><td>1</td><td>2</td></tr><tr><td>7</td><td>1</td><td>1</td><td>2</td></tr><tr><td>8</td><td>2</td><td>1</td><td>3</td></tr><tr><td>10</td><td>2</td><td>1</td><td>3</td></tr></table>إذن <code>PiecesDone({3, 5}, 10)</code> تعيد <code>3</code>، و<code>MinSeconds({3, 5}, 3)</code> تعيد <code>8</code> (عند 8 تُكمل الآلة الأولى قطعتها الثانية). القطعة غير المكتملة لا تُحسب لأن المطلوب «القطع المكتملة» أي المُنتَجة كاملةً؛ والعدد يُقطع إلى الأسفل بالقسمة الصحيحة. <span class="note">افتراض مجال <code>int</code>: الحلقة في <code>MinSeconds</code> قد تحتاج قيمًا كبيرة جدًا لـ <code>target</code> كبير، فيجب أن يكون الزمن الناتج ضمن حدود <code>int</code> وإلا حدث فيض (overflow).</span></li></ol>`
  },
  {
    id: 'B19', track: 'basics', topic: 'الفئات والكائنات',
    title: 'أعضاء نادٍ',
    source: 'مستوحى من نموذج 899381، صيف 2016، سؤال 2',
    body: `<p>للفئة <code>Member</code> (عضو في نادٍ) الصفتان الخاصتان: <code>string name</code> (اسم العضو) و<code>int visits</code> (عدد زياراته، عدد صحيح غير سالب). افترضوا وجود عمليات القراءة <code>GetName()</code> و<code>GetVisits()</code> وعمليتي الكتابة <code>SetName(string name)</code> و<code>SetVisits(int visits)</code>.</p><ol><li>اكتبوا العملية البنائية <code>Member(string name)</code> التي تهيّئ الاسم بالقيمة المستلمة وعدد الزيارات إلى 0، واكتبوا العملية الداخلية <code>void AddVisit()</code> التي تزيد عدد زيارات العضو بواحد. (8 درجات)</li><li>اكتبوا العملية الداخلية <code>int VisitsDiff(Member other)</code> التي تعيد عدد زيارات العضو الحالي مطروحًا منه عدد زيارات العضو <code>other</code> (<code>other</code> ليس <code>null</code>). (6 درجات)</li><li>اكتبوا العملية الخارجية <code>string[] NamesAbove(Member[] members, int limit)</code> التي تعيد مصفوفة جديدة تحوي أسماء الأعضاء الذين عدد زياراتهم أكبر من <code>limit</code> (<code>limit &gt;= 0</code>)، بترتيب ظهورهم في <code>members</code>، وطولها يساوي عدد هؤلاء الأعضاء بالضبط (دون خانات زائدة). <code>members</code> لا تحتوي <code>null</code>. (11 درجة)</li></ol>`,
    solution: `<ol><li><pre>public Member(string name)
{
    this.name = name;
    this.visits = 0;
}</pre><pre>public void AddVisit()
{
    visits++;
}</pre></li><li><pre>public int VisitsDiff(Member other)
{
    return visits - other.GetVisits();
}</pre><span class="note">القيمة السالبة تعني أن للعضو الحالي زيارات أقل من العضو الآخر.</span></li><li><pre>public static string[] NamesAbove(Member[] members, int limit)
{
    int count = 0;
    for (int i = 0; i &lt; members.Length; i++)
    {
        if (members[i].GetVisits() &gt; limit)
            count++;
    }
    string[] names = new string[count];
    int k = 0;
    for (int i = 0; i &lt; members.Length; i++)
    {
        if (members[i].GetVisits() &gt; limit)
        {
            names[k] = members[i].GetName();
            k++;
        }
    }
    return names;
}</pre><span class="note">مثال: لأعضاء بزيارات (3، 1، 2) وللحدّ 1 تعيد <code>{"Sara", "Lina"}</code>؛ وللحدّ 5 تعيد مصفوفة طولها 0. نعدّ أولًا لنعرف الحجم ثم نملأ.</span></li></ol>`
  },
  {
    id: 'B20', track: 'basics', topic: 'الفئات والكائنات',
    title: 'ألوان وصور',
    source: 'مستوحى من نموذج 899381، صيف 2022، سؤال 3',
    body: `<p>للفئة <code>Pixel</code> (نقطة في صورة) الصفات الخاصة الصحيحة <code>r</code> و<code>g</code> و<code>b</code> (مكوّنات اللون الأحمر والأخضر والأزرق)، قيمة كل منها بين 0 و255. افترضوا وجود العملية البنائية <code>Pixel(int r, int g, int b)</code> وعمليات القراءة <code>GetR()</code> و<code>GetG()</code> و<code>GetB()</code>. تكون النقطة «رمادية» عندما تتساوى القيم الثلاث.</p><ol><li>اكتبوا داخل الفئة العملية <code>bool IsGray()</code> التي تعيد <code>true</code> إذا كانت النقطة رمادية. (6 درجات)</li><li>اكتبوا العملية الخارجية <code>int CountGray(Pixel[] pixels)</code> التي تعيد عدد النقاط الرمادية في المصفوفة <code>pixels</code> (لا تحتوي <code>null</code>). استعملوا العملية <code>IsGray</code>. (8 درجات)</li><li>اكتبوا العملية الخارجية <code>bool MostlyGray(Pixel[] pixels)</code> التي تستقبل مصفوفة غير فارغة وتعيد <code>true</code> إذا كان عدد النقاط الرمادية <b>أكبر من نصف</b> عدد النقاط. استعملوا العملية <code>CountGray</code>. (11 درجة)</li></ol>`,
    solution: `<ol><li><pre>public bool IsGray()
{
    return r == g &amp;&amp; g == b;
}</pre><span class="note">نقارن القيم الثلاث؛ الشرط <code>r == g &amp;&amp; g == b</code> يكفي (التساوي متعدٍّ).</span></li><li><pre>public static int CountGray(Pixel[] pixels)
{
    int count = 0;
    for (int i = 0; i &lt; pixels.Length; i++)
    {
        if (pixels[i].IsGray())
            count++;
    }
    return count;
}</pre></li><li><pre>public static bool MostlyGray(Pixel[] pixels)
{
    return CountGray(pixels) * 2 &gt; pixels.Length;
}</pre><span class="note">نضرب العدد في 2 بدل قسمة الطول على 2 لتجنّب مشكلة القسمة الصحيحة. مثال: عند أربع نقاط منها اثنتان رماديتان تعيد <code>false</code> (نصف بالضبط وليس أكثر من النصف)، وعند ثلاث نقاط منها اثنتان رماديتان تعيد <code>true</code>.</span></li></ol>`
  },
  {
    id: 'D01', track: 'ds', topic: 'التراجع',
    title: 'عدّ القيم الزوجية',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 2',
    body: `<p>أمامكم العملية التراجعية الآتية، حيث <code>a</code> مصفوفة أعداد صحيحة و<code>0 &lt;= i &lt;= a.Length</code>:</p><pre>public static int CountEven(int[] a, int i)
{
    if (i == a.Length)
        return 0;
    int rest = CountEven(a, i + 1);
    if (a[i] % 2 == 0)
        return rest + 1;
    return rest;
}</pre><ol><li>تتبّعوا الاستدعاء <code>CountEven(a, 0)</code> للمصفوفة <code>a = {6, 3, 0, 5}</code>. اكتبوا في جدول لكل استدعاء قيمة <code>i</code> والقيمة المعادة. (8 درجات)</li><li>ما هدف العملية <code>CountEven</code>؟ ما شرط التوقّف فيها، وما قيمة <code>CountEven(a, a.Length)</code>؟ (7 درجات)</li><li>اكتبوا عملية تراجعية <code>public static int SumEven(int[] a, int i)</code> تُعيد مجموع القيم الزوجية في المصفوفة <code>a</code> ابتداءً من المؤشر <code>i</code> حتى نهايتها، حيث <code>0 &lt;= i &lt;= a.Length</code>. (10 درجات)</li></ol>`,
    solution: `<ol><li><p>جدول التتبّع (الاستدعاءات من الأعلى إلى الأسفل، والقيم تُحسب أثناء العودة من الأسفل):</p><table class="tr"><tr><th>الاستدعاء</th><th>i</th><th>a[i]</th><th>a[i] % 2 == 0</th><th>القيمة المعادة</th></tr><tr><td>CountEven(a,0)</td><td>0</td><td>6</td><td>true</td><td>rest + 1 = 1 + 1 = 2</td></tr><tr><td>CountEven(a,1)</td><td>1</td><td>3</td><td>false</td><td>rest = 1</td></tr><tr><td>CountEven(a,2)</td><td>2</td><td>0</td><td>true</td><td>rest + 1 = 0 + 1 = 1</td></tr><tr><td>CountEven(a,3)</td><td>3</td><td>5</td><td>false</td><td>rest = 0</td></tr><tr><td>CountEven(a,4)</td><td>4</td><td>–</td><td>–</td><td>0 (شرط التوقّف)</td></tr></table><p>القيمة المعادة من الاستدعاء الأول: <code>2</code>.</p></li><li><p>هدف العملية: إعادة عدد القيم الزوجية في <code>a</code> من المؤشر <code>i</code> حتى نهاية المصفوفة. شرط التوقّف: <code>i == a.Length</code> (لا يتبقّى عناصر)، وعندها تُعيد <code>0</code>؛ إذن <code>CountEven(a, a.Length) = 0</code>. في كل استدعاء آخر يزداد <code>i</code> بواحد فيقترب من شرط التوقّف.</p></li><li><pre>public static int SumEven(int[] a, int i)
{
    if (i == a.Length)
        return 0;
    int rest = SumEven(a, i + 1);
    if (a[i] % 2 == 0)
        return rest + a[i];
    return rest;
}</pre><p>للمصفوفة نفسها: <code>SumEven(a, 0) = 6 + 0 = 6</code>.</p><p><span class="note">خطأ شائع: نسيان شرط التوقّف أو كتابة <code>i &gt; a.Length</code> بدل <code>==</code>، أو استدعاء <code>SumEven(a, i)</code> دون زيادة <code>i</code>.</span></p></li></ol>`
  },
  {
    id: 'D02', track: 'ds', topic: 'التراجع',
    title: 'تجاور الأرقام',
    source: 'مستوحى من نموذج 899381، صيف 2019، سؤال 4',
    body: `<p>العدد <code>n</code> عدد صحيح موجب. في كل من البنود الآتية، الزوج المتجاور هو رقمان متجاوران في كتابة <code>n</code>. على سبيل المثال، للعدد <code>5231</code> الأزواج المتجاورة هي <code>(5,2)</code> و<code>(2,3)</code> و<code>(3,1)</code>. العدد الذي له رقم واحد ليس فيه أزواج.</p><p>في هذا السؤال لا يجوز استعمال نصوص (<code>string</code>) ولا مصفوفات.</p><ol><li>اكتبوا عملية تراجعية <code>public static int CountFalls(int n)</code> تُعيد عدد الأزواج المتجاورة التي يكون فيها الرقم الأيسر أكبر من الرقم الأيمن. (9 درجات)</li><li>ما شرط التوقّف في عمليتكم؟ تتبّعوا <code>CountFalls(5231)</code> بجدول يبيّن لكل استدعاء قيمة <code>n</code> والقيمة المعادة. (7 درجات)</li><li>اكتبوا عملية تراجعية <code>public static bool AllDifferent(int n)</code> تُعيد <code>true</code> إذا كان الرقمان في كل زوج متجاور مختلفين. ما ناتج العملية للأعداد <code>4</code>، <code>5231</code>، <code>1001</code>؟ (9 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int CountFalls(int n)
{
    if (n &lt; 10)
        return 0;                 // رقم واحد: لا أزواج
    int last = n % 10;
    int prev = (n / 10) % 10;
    int rest = CountFalls(n / 10);
    if (prev &gt; last)
        return rest + 1;
    return rest;
}</pre></li><li><p>شرط التوقّف: <code>n &lt; 10</code> (للعدد رقم واحد)، وتُعيد العملية <code>0</code>.</p><table class="tr"><tr><th>الاستدعاء</th><th>prev, last</th><th>prev &gt; last</th><th>القيمة المعادة</th></tr><tr><td>CountFalls(5231)</td><td>3, 1</td><td>true</td><td>CountFalls(523) + 1 = 1 + 1 = 2</td></tr><tr><td>CountFalls(523)</td><td>2, 3</td><td>false</td><td>CountFalls(52) = 1</td></tr><tr><td>CountFalls(52)</td><td>5, 2</td><td>true</td><td>CountFalls(5) + 1 = 0 + 1 = 1</td></tr><tr><td>CountFalls(5)</td><td>–</td><td>–</td><td>0 (شرط التوقّف)</td></tr></table><p>الناتج: <code>2</code> (الزوجان <code>(5,2)</code> و<code>(3,1)</code>).</p></li><li><pre>public static bool AllDifferent(int n)
{
    if (n &lt; 10)
        return true;
    if (n % 10 == (n / 10) % 10)
        return false;
    return AllDifferent(n / 10);
}</pre><p>النواتج: <code>AllDifferent(4) = true</code> (لا أزواج)، <code>AllDifferent(5231) = true</code>، <code>AllDifferent(1001) = false</code> (الزوج <code>(0,0)</code>).</p><p><span class="note">لاحظوا أن <code>1001</code> فيه رقمان متساويان (<code>1</code> و<code>1</code>) لكنهما غير متجاورين؛ الشرط يخصّ الأزواج المتجاورة فقط، وهو ما يكتشفه الزوج <code>(0,0)</code>.</span></p></li></ol>`
  },
  {
    id: 'D03', track: 'ds', topic: 'التراجع',
    title: 'مجموع بإشارات متناوبة',
    source: '',
    body: `<p>معطاة مصفوفة أعداد صحيحة <code>a</code> قد تكون فارغة، والمؤشر <code>i</code> يحقّق <code>0 &lt;= i &lt;= a.Length</code>. نعرّف المجموع المتناوب ابتداءً من المؤشر <code>i</code>: كل عنصر <code>a[j]</code> مؤشره <code>j</code> زوجي يُضاف، وكل عنصر مؤشره <code>j</code> فردي يُطرح، حيث <code>i &lt;= j &lt; a.Length</code>. المجموع المتناوب لمجال فارغ يساوي <code>0</code>.</p><p>مثال: للمصفوفة <code>{5, 2, 8, 1}</code> المجموع المتناوب ابتداءً من <code>0</code> هو <code>5 - 2 + 8 - 1 = 10</code>، وابتداءً من <code>1</code> هو <code>-2 + 8 - 1 = 5</code>.</p><ol><li>اكتبوا عملية تراجعية <code>public static int AltSum(int[] a, int i)</code> تُعيد المجموع المتناوب ابتداءً من المؤشر <code>i</code>. (9 درجات)</li><li>تتبّعوا <code>AltSum(a, 1)</code> للمصفوفة <code>a = {5, 2, 8, 1}</code> بجدول يبيّن لكل استدعاء قيمة <code>i</code> والقيمة المعادة. (6 درجات)</li><li>لماذا يجب تحديد إشارة العنصر حسب زوجية مؤشره <code>j</code> في المصفوفة، ولا تكفي إشارة تعتمد على ترتيب الاستدعاء (الأول <code>+</code>، الثاني <code>-</code> …)؟ استعينوا بنتيجة البند 2. (5 درجات)</li><li>حدّدوا تعقيد زمن التشغيل وعدد الاستدعاءات التراجعية بدلالة <code>n = a.Length</code> و<code>i</code>. (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int AltSum(int[] a, int i)
{
    if (i == a.Length)
        return 0;
    if (i % 2 == 0)
        return a[i] + AltSum(a, i + 1);
    return -a[i] + AltSum(a, i + 1);
}</pre></li><li><table class="tr"><tr><th>الاستدعاء</th><th>i</th><th>زوجي؟</th><th>القيمة المعادة</th></tr><tr><td>AltSum(a,1)</td><td>1</td><td>لا</td><td>-2 + AltSum(a,2) = -2 + 7 = 5</td></tr><tr><td>AltSum(a,2)</td><td>2</td><td>نعم</td><td>8 + AltSum(a,3) = 8 + (-1) = 7</td></tr><tr><td>AltSum(a,3)</td><td>3</td><td>لا</td><td>-1 + AltSum(a,4) = -1 + 0 = -1</td></tr><tr><td>AltSum(a,4)</td><td>4</td><td>–</td><td>0 (شرط التوقّف)</td></tr></table><p>القيمة المعادة: <code>5</code>.</p></li><li><p>تبدأ الاستدعاءات من مؤشر <code>i</code> قد يكون فرديًا. لو كانت الإشارة حسب ترتيب الاستدعاء لأُضيف <code>a[1] = 2</code> أولًا وصار الناتج <code>2 - 8 + 1 = -5</code>، وهو معاكس للمجموع المطلوب <code>5</code>. الإشارة تخصّ موضع العنصر في المصفوفة، لا موضعه في سلسلة الاستدعاءات.</p></li><li><p>في كل استدعاء عمل ثابت <code>O(1)</code>. عدد الاستدعاءات <code>n - i + 1</code> (مع استدعاء شرط التوقّف)، لذلك تعقيد زمن التشغيل <code>O(n - i)</code>، وعمق التراجع (عدد الاستدعاءات المفتوحة معًا) أيضًا <code>O(n - i)</code>.</p></li></ol>`
  },
  {
    id: 'D04', track: 'ds', topic: 'الراصة',
    title: 'إزالة مجموعة القمّة',
    source: 'مستوحى من نموذج 899381، صيف 2020 ب، سؤال 5',
    body: `<p>راصة أعداد صحيحة قد تكون فارغة. «مجموعة القمّة» هي كل العناصر المتتالية من القمّة التي تساوي قيمة القمّة. استعملوا عمليات الراصة فقط: <code>Push</code>، <code>Pop</code>، <code>Top</code>، <code>IsEmpty</code>.</p><p>مثال: في الراصة التي عناصرها من القمّة إلى القاع <code>7, 7, 4, 7</code> مجموعة القمّة هي العنصران <code>7, 7</code> (العنصر <code>7</code> في القاع ليس منها لأن <code>4</code> يفصل بينهما).</p><ol><li>اكتبوا عملية <code>public static int RemoveTopRun(Stack&lt;int&gt; s)</code> تحذف من الراصة <code>s</code> مجموعة القمّة وتُعيد عدد العناصر المحذوفة. تبقى باقي العناصر بترتيبها، ولا يجوز استعمال أي مبنى معطيات إضافي. إذا كانت الراصة فارغة تُعيد <code>0</code>. (12 درجة)</li><li>ارسموا الراصة قبل تنفيذ العملية وبعده للراصة <code>7, 7, 4, 7</code> (من القمّة إلى القاع)، واكتبوا القيمة المعادة. (5 درجات)</li><li>اذكروا حالتين حدّيتين وبيّنوا ما يحدث في كل منهما، ثم علّلوا لماذا تحافظ باقي العناصر على ترتيبها. (4 درجات)</li><li>حدّدوا تعقيد زمن التشغيل بدلالة عدد عناصر مجموعة القمّة. (4 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int RemoveTopRun(Stack&lt;int&gt; s)
{
    if (s.IsEmpty())
        return 0;
    int v = s.Top();
    int count = 0;
    while (!s.IsEmpty() &amp;&amp; s.Top() == v)
    {
        s.Pop();
        count++;
    }
    return count;
}</pre></li><li><table class="tr"><tr><th></th><th>من القمّة إلى القاع</th><th>القيمة المعادة</th></tr><tr><td>قبل</td><td>7, 7, 4, 7</td><td>–</td></tr><tr><td>بعد</td><td>4, 7</td><td>2</td></tr></table></li><li><p>حالتان حدّيتان: (1) الراصة فارغة: يُفحص <code>IsEmpty</code> أولًا لأن <code>Top()</code> على راصة فارغة يُسبّب استثناء، وتُعاد <code>0</code>. (2) كل العناصر متساوية: تُفرَّغ الراصة بالكامل وتُعاد عدد عناصرها؛ والشرط <code>!s.IsEmpty()</code> في الحلقة يمنع قراءة <code>Top()</code> بعد الإفراغ. (حالة أخرى مقبولة: مجموعة من عنصر واحد فقط.)</p><p>الترتيب محفوظ لأننا لا نُخرج إلا العناصر المساوية لـ <code>v</code>؛ العنصر المختلف الأول نقرؤه بـ <code>Top()</code> دون إخراجه، فلا يُمسّ هو ولا ما تحته. كذلك لا يُحذف العنصر <code>7</code> الثاني لأنه يلي عنصرًا مختلفًا.</p></li><li><p>كل عنصر من مجموعة القمّة يُخرَج مرة واحدة بعمل ثابت، فالتعقيد <code>O(k)</code> حيث <code>k</code> عدد عناصر مجموعة القمّة (وهو <code>O(n)</code> في أسوأ حالة لراصة من <code>n</code> عنصرًا).</p></li></ol>`
  },
  {
    id: 'D05', track: 'ds', topic: 'الراصة',
    title: 'مجموع أزواج في راصة',
    source: 'مستوحى من نموذج 899381، صيف 2018، سؤال 4',
    body: `<p>راصة أعداد صحيحة <code>s</code> عدد عناصرها زوجي (وقد تكون فارغة). نقسّم عناصرها بدءًا من القمّة إلى أزواج متتالية: العنصران الأوّلان، ثم الثالث والرابع، وهكذا. استعملوا عمليات الراصة فقط: <code>Push</code>، <code>Pop</code>، <code>Top</code>، <code>IsEmpty</code>.</p><p>نريد راصة جديدة فيها مجموع كل زوج: مجموع الزوج الأول (عند القمّة) في قاع الراصة الجديدة، ومجموع الزوج الأخير في قمّتها. للراصة الفارغة تكون النتيجة راصة فارغة.</p><ol><li>اكتبوا عملية <code>public static Stack&lt;int&gt; PairSums(Stack&lt;int&gt; s)</code> تُعيد الراصة الجديدة. يجوز أن تكون الراصة <code>s</code> فارغة بعد انتهاء العملية. (10 درجات)</li><li>الراصة <code>s</code> عناصرها من القمّة إلى القاع <code>3, 4, 5, 1</code>. ارسموا الراصة التي تُعيدها العملية مع تحديد قمّتها وقاعها. (5 درجات)</li><li>عدّلوا العملية بحيث تعود الراصة <code>s</code> إلى حالتها الأصلية (العناصر نفسها بالترتيب نفسه) بعد انتهاء العملية. يجوز استعمال راصة مساعدة واحدة. (10 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static Stack&lt;int&gt; PairSums(Stack&lt;int&gt; s)
{
    Stack&lt;int&gt; res = new Stack&lt;int&gt;();
    while (!s.IsEmpty())
    {
        int a = s.Pop();
        int b = s.Pop();
        res.Push(a + b);
    }
    return res;
}</pre><p>العدد زوجي، لذلك يوجد عنصر ثانٍ لكل <code>Pop</code> ثانٍ.</p></li><li><table class="tr"><tr><th></th><th>القمّة</th><th></th><th></th><th>القاع</th></tr><tr><td>s قبل</td><td>3</td><td>4</td><td>5</td><td>1</td></tr><tr><td>الراصة المُعادة</td><td>6</td><td>7</td><td></td><td></td></tr></table><p>الزوج الأول <code>3 + 4 = 7</code> يُدفع أولًا فيصير في القاع، والزوج الثاني <code>5 + 1 = 6</code> يُدفع آخرًا فيصير في القمّة: من القمّة إلى القاع <code>6, 7</code>.</p></li><li><pre>public static Stack&lt;int&gt; PairSums(Stack&lt;int&gt; s)
{
    Stack&lt;int&gt; res = new Stack&lt;int&gt;();
    Stack&lt;int&gt; tmp = new Stack&lt;int&gt;();
    while (!s.IsEmpty())
    {
        int a = s.Pop();
        int b = s.Pop();
        res.Push(a + b);
        tmp.Push(a);
        tmp.Push(b);
    }
    while (!tmp.IsEmpty())
        s.Push(tmp.Pop());           // الإرجاع يعكس العكس فيعود الترتيب الأصلي
    return res;
}</pre><p><span class="note">نُدخل كل عنصر إلى <code>tmp</code> بالترتيب الذي أُخرج به؛ فتكون قمّة <code>tmp</code> آخر عنصر أُخرج. إخراج <code>tmp</code> وإدخاله في <code>s</code> يعكس الترتيب مرة ثانية فيعود كما كان. اختبار: بعد التنفيذ تكون <code>s</code> من القمّة <code>3, 4, 5, 1</code>.</span></p></li></ol>`
  },
  {
    id: 'D06', track: 'ds', topic: 'الراصة',
    title: 'مقارنة راصّتين',
    source: '',
    body: `<p>معطاتان راصّتا أعداد صحيحة <code>s1</code> و<code>s2</code>، وقد تكون أي منهما فارغة. استعملوا عمليات الراصة فقط: <code>Push</code>، <code>Pop</code>، <code>Top</code>، <code>IsEmpty</code>. بعد انتهاء كل عملية يجب أن تعود كل من <code>s1</code> و<code>s2</code> إلى حالتها الأصلية (العناصر نفسها بالترتيب نفسه).</p><ol><li>اكتبوا عملية <code>public static bool SameStacks(Stack&lt;int&gt; s1, Stack&lt;int&gt; s2)</code> تُعيد <code>true</code> إذا كان في الراصّتين العناصر نفسها بالترتيب نفسه من القمّة إلى القاع، وإلا <code>false</code>. (8 درجات)</li><li>اكتبوا عملية <code>public static int CountDiff(Stack&lt;int&gt; s1, Stack&lt;int&gt; s2)</code>: إذا تساوى عدد عناصر الراصّتين تُعيد عدد المواضع (المتناظرة من القمّة) التي تختلف فيها القيمتان؛ وإذا اختلف عدد العناصر تُعيد <code>-1</code>. (9 درجات)</li><li>حدّدوا تعقيد زمن التشغيل والمساحة الإضافية للعملية في البند 1 بدلالة <code>n</code> و<code>m</code>، عددَي عناصر الراصّتين. (8 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool SameStacks(Stack&lt;int&gt; s1, Stack&lt;int&gt; s2)
{
    Stack&lt;int&gt; t1 = new Stack&lt;int&gt;();
    Stack&lt;int&gt; t2 = new Stack&lt;int&gt;();
    bool equal = true;
    while (!s1.IsEmpty() &amp;&amp; !s2.IsEmpty())
    {
        int x = s1.Pop();
        int y = s2.Pop();
        if (x != y)
            equal = false;
        t1.Push(x);
        t2.Push(y);
    }
    if (!s1.IsEmpty() || !s2.IsEmpty())   // طولان مختلفان
        equal = false;
    while (!t1.IsEmpty())
        s1.Push(t1.Pop());                // يعيد ما أُخرج إلى مكانه
    while (!t2.IsEmpty())
        s2.Push(t2.Pop());
    return equal;
}</pre><p>الاستعادة صحيحة لأن <code>t1</code> يحتوي المُخرَجات بعكس الترتيب، وإعادتها تعكسها من جديد؛ أما العناصر التي لم تُخرَج (إذا كانت إحدى الراصّتين أطول) فتبقى في مكانها تحت العناصر المُعادة.</p></li><li><pre>public static int CountDiff(Stack&lt;int&gt; s1, Stack&lt;int&gt; s2)
{
    Stack&lt;int&gt; t1 = new Stack&lt;int&gt;();
    Stack&lt;int&gt; t2 = new Stack&lt;int&gt;();
    int diff = 0;
    while (!s1.IsEmpty() &amp;&amp; !s2.IsEmpty())
    {
        int x = s1.Pop();
        int y = s2.Pop();
        if (x != y)
            diff++;
        t1.Push(x);
        t2.Push(y);
    }
    if (!s1.IsEmpty() || !s2.IsEmpty())
        diff = -1;
    while (!t1.IsEmpty())
        s1.Push(t1.Pop());
    while (!t2.IsEmpty())
        s2.Push(t2.Pop());
    return diff;
}</pre><p><span class="note">اختبارات: <code>(1,2,3)</code> و<code>(1,9,3)</code> ← <code>1</code>؛ <code>(1,2,3)</code> و<code>(1,2)</code> ← <code>-1</code>؛ راصّتان فارغتان ← <code>0</code>. (القيم من القمّة إلى القاع.)</span></p></li><li><p>تعقيد زمن التشغيل: حلقة الإخراج تنفّذ <code>min(n, m)</code> دورة، وكذلك الاستعادة، فالزمن <code>O(min(n, m))</code> وهو ضمن <code>O(n + m)</code>. المساحة الإضافية: <code>t1</code> و<code>t2</code> فيهما معًا <code>2·min(n, m)</code> عنصرًا، أي <code>O(min(n, m))</code> ضمن <code>O(n + m)</code>.</p></li></ol>`
  },
  {
    id: 'D07', track: 'ds', topic: 'الدور',
    title: 'عدد الانخفاضات في دور',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 2',
    body: `<p>يحتوي الدور <code>q</code> أعدادًا صحيحة موجبة فقط، وقد يكون فارغًا. «الانخفاض» هو عنصر قيمته أصغر من قيمة العنصر الذي يسبقه مباشرة عند القراءة من رأس الدور إلى نهايته (لا نقارن النهاية بالرأس). استعملوا عمليات الدور فقط: <code>Insert</code>، <code>Remove</code>، <code>Head</code>، <code>IsEmpty</code>.</p><p>مثال: في الدور <code>4, 7, 3, 3, 1</code> (من الرأس إلى النهاية) انخفاضان: <code>3</code> بعد <code>7</code>، و<code>1</code> بعد <code>3</code>.</p><ol><li>اكتبوا عملية <code>public static int CountDrops(Queue&lt;int&gt; q)</code> تُعيد عدد الانخفاضات، وتُبقي الدور بعد انتهائها بترتيبه الأصلي. يجوز إدخال القيمة <code>0</code> إلى الدور مؤقتًا كقيمة منهية، على ألا تبقى فيه عند الإرجاع. (12 درجة)</li><li>تتبّعوا عمليتكم على الدور <code>4, 7, 3, 3, 1</code>: اكتبوا بعد كل دورة من الحلقة قيمة العدّاد ومحتوى الدور، ثم القيمة المعادة. (8 درجات)</li><li>ما الناتج لدور فارغ ولدور من عنصر واحد؟ ولماذا لا تُحسب القيمة المنهية <code>0</code> انخفاضًا؟ (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int CountDrops(Queue&lt;int&gt; q)
{
    q.Insert(0);                      // القيمة المنهية
    int prev = q.Remove();
    int count = 0;
    while (prev != 0)
    {
        q.Insert(prev);               // يعود العنصر إلى النهاية
        int cur = q.Remove();
        if (cur != 0 &amp;&amp; cur &lt; prev)
            count++;
        prev = cur;
    }
    return count;                     // أُخرجت القيمة 0، والدور كما كان
}</pre></li><li><p>تتبّع للحل أعلاه (محتوى الدور من الرأس إلى النهاية):</p><table class="tr"><tr><th>prev</th><th>cur</th><th>cur &lt; prev</th><th>count</th><th>محتوى الدور بعد الدورة</th></tr><tr><td>4 (قبل الحلقة)</td><td>–</td><td>–</td><td>0</td><td>7, 3, 3, 1, 0</td></tr><tr><td>4</td><td>7</td><td>false</td><td>0</td><td>3, 3, 1, 0, 4</td></tr><tr><td>7</td><td>3</td><td>true</td><td>1</td><td>3, 1, 0, 4, 7</td></tr><tr><td>3</td><td>3</td><td>false</td><td>1</td><td>1, 0, 4, 7, 3</td></tr><tr><td>3</td><td>1</td><td>true</td><td>2</td><td>0, 4, 7, 3, 3</td></tr><tr><td>1</td><td>0</td><td>(القيمة المنهية)</td><td>2</td><td>4, 7, 3, 3, 1</td></tr></table><p>تنتهي الحلقة لأن <code>prev = 0</code>. القيمة المعادة <code>2</code>، والدور <code>4, 7, 3, 3, 1</code> كما كان.</p></li><li><p>دور فارغ: بعد <code>Insert(0)</code> يخرج <code>0</code> فورًا فلا تُنفَّذ الحلقة وتُعاد <code>0</code> والدور فارغ. دور من عنصر واحد: تُنفَّذ دورة واحدة ويكون <code>cur = 0</code> فلا يُحسب شيء، فتُعاد <code>0</code>. لا تُحسب القيمة المنهية لأن الشرط <code>cur != 0</code> يستبعدها (وهي ليست من عناصر الدور الأصلية، والقيم الأصلية كلها موجبة).</p><p><span class="note">الشرط <code>cur != 0</code> مهم: <code>0 &lt; prev</code> صحيح دائمًا، ولولاه لعُدّت القيمة المنهية انخفاضًا زائدًا. تعقيد زمن التشغيل <code>O(n)</code>.</span></p></li></ol>`
  },
  {
    id: 'D08', track: 'ds', topic: 'الدور',
    title: 'مجموع عنصرين متجاورين',
    source: 'مستوحى من نموذج 899381، صيف 2023، سؤال 4',
    body: `<p>يحتوي الدور <code>q</code> أعدادًا صحيحة (موجبة أو سالبة أو صفرًا)، وقد يكون فارغًا. العنصران المتجاوران هما عنصران متتاليان في الدور؛ النهاية ليست مجاورة للرأس، والعنصر ليس مجاورًا لنفسه. استعملوا عمليات الدور فقط: <code>Insert</code>، <code>Remove</code>، <code>Head</code>، <code>IsEmpty</code>. لا يجوز استعمال مصفوفة أو سلسلة حلقات.</p><ol><li>اكتبوا عملية <code>public static bool HasAdjacentSum(Queue&lt;int&gt; q, int target)</code> تُعيد <code>true</code> إذا وُجد في الدور عنصران متجاوران مجموعهما <code>target</code>. في هذا البند يجوز تغيير الدور. (10 درجات)</li><li>ما ناتج العملية لكل من الحالات: الدور <code>5</code> مع <code>target = 10</code>؛ الدور <code>3, 3</code> مع <code>target = 6</code>؛ الدور <code>3</code> مع <code>target = 6</code>؟ (6 درجات)</li><li>عدّلوا العملية بحيث يبقى الدور بترتيبه الأصلي بعد انتهائها. حدّدوا تعقيد زمن التشغيل والمساحة الإضافية في حلّكم. (9 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool HasAdjacentSum(Queue&lt;int&gt; q, int target)
{
    if (q.IsEmpty())
        return false;
    int prev = q.Remove();
    while (!q.IsEmpty())
    {
        int cur = q.Remove();
        if (prev + cur == target)
            return true;
        prev = cur;
    }
    return false;
}</pre></li><li><table class="tr"><tr><th>الدخل</th><th>target</th><th>الناتج</th><th>السبب</th></tr><tr><td>5</td><td>10</td><td>false</td><td>لا يوجد زوج متجاور (العنصر ليس مجاورًا لنفسه)</td></tr><tr><td>3, 3</td><td>6</td><td>true</td><td>3 + 3 = 6 لعنصرين متجاورين مختلفين في الدور</td></tr><tr><td>3</td><td>6</td><td>false</td><td>عنصر واحد، لا يوجد زوج</td></tr></table></li><li><pre>public static bool HasAdjacentSum(Queue&lt;int&gt; q, int target)
{
    Queue&lt;int&gt; copy = new Queue&lt;int&gt;();
    bool found = false;
    bool first = true;
    int prev = 0;
    while (!q.IsEmpty())
    {
        int cur = q.Remove();
        if (!first &amp;&amp; prev + cur == target)
            found = true;             // لا نخرج هنا، نكمل لنحفظ كل العناصر
        first = false;
        prev = cur;
        copy.Insert(cur);
    }
    while (!copy.IsEmpty())
        q.Insert(copy.Remove());      // إعادة العناصر بالترتيب نفسه
    return found;
}</pre><p>لا يمكن استعمال قيمة منهية لأن كل الأعداد الصحيحة مسموحة في الدور، لذلك نستعمل دورًا مساعدًا. الزمن <code>O(n)</code> (كل عنصر يُخرج ويُدخل مرتين)، والمساحة الإضافية <code>O(n)</code> (الدور <code>copy</code>).</p><p><span class="note">خطأ شائع: الإرجاع <code>true</code> داخل الحلقة قبل إعادة العناصر يترك الدور ناقصًا.</span></p></li></ol>`
  },
  {
    id: 'D09', track: 'ds', topic: 'الدور',
    title: 'تقسيم دور إلى مجموعات',
    source: 'مستوحى من نموذج 899271، صيف 2026 ب، سؤال 2',
    body: `<p>يمثّل الدور <code>q</code> أعدادًا صحيحة غير سالبة بحسب ترتيب وصولها (الرأس هو الأول). نريد توزيعها على مجموعات متتالية، سعة كل منها <code>k</code> عنصرًا حيث <code>k &gt; 0</code>. يمكن أن يحتوي الدور عناصر من أي نمط، ومنها أدوار (<code>Queue&lt;Queue&lt;int&gt;&gt;</code>). استعملوا عمليات الدور فقط: <code>Insert</code>، <code>Remove</code>، <code>Head</code>، <code>IsEmpty</code>.</p><p>مثال: للدور <code>3, 5, 8, 9, 12</code> و<code>k = 2</code> تكون المجموعات <code>[3,5]</code> و<code>[8,9]</code> و<code>[12]</code>.</p><ol><li>اكتبوا عملية <code>public static Queue&lt;int&gt; TakeGroup(Queue&lt;int&gt; q, int k)</code> تُخرج من رأس <code>q</code> حتى <code>k</code> عناصر (أقلّ إذا لم يبقَ ما يكفي) وتُعيد دورًا جديدًا فيه العناصر المُخرَجة بالترتيب نفسه. (8 درجات)</li><li>اكتبوا عملية <code>public static Queue&lt;Queue&lt;int&gt;&gt; Split(Queue&lt;int&gt; q, int k)</code> تُفرّغ <code>q</code> وتُعيد دورًا يحتوي دورًا لكل مجموعة، بحسب الترتيب. استعملوا العملية <code>TakeGroup</code>. (10 درجات)</li><li>ماذا تُعيد <code>Split</code> عندما يكون <code>q</code> فارغًا؟ وعندما يكون عدد عناصره أقلّ من <code>k</code>؟ وماذا تُعيد للمثال أعلاه؟ (7 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static Queue&lt;int&gt; TakeGroup(Queue&lt;int&gt; q, int k)
{
    Queue&lt;int&gt; group = new Queue&lt;int&gt;();
    for (int i = 0; i &lt; k &amp;&amp; !q.IsEmpty(); i++)
        group.Insert(q.Remove());
    return group;
}</pre></li><li><pre>public static Queue&lt;Queue&lt;int&gt;&gt; Split(Queue&lt;int&gt; q, int k)
{
    Queue&lt;Queue&lt;int&gt;&gt; groups = new Queue&lt;Queue&lt;int&gt;&gt;();
    while (!q.IsEmpty())
        groups.Insert(TakeGroup(q, k));
    return groups;
}</pre><p>في كل دورة يُخرج <code>TakeGroup</code> عنصرًا واحدًا على الأقل (لأن <code>k &gt; 0</code> و<code>q</code> غير فارغ) فتنتهي الحلقة.</p></li><li><p>دور فارغ: لا تُنفَّذ الحلقة وتُعاد دور فارغ (لا توجد مجموعات). عدد العناصر أقلّ من <code>k</code> (مثلًا <code>1, 2</code> و<code>k = 5</code>): مجموعة واحدة فيها كل العناصر، أي <code>[1,2]</code>. للمثال: ثلاث مجموعات <code>[3,5]</code> و<code>[8,9]</code> و<code>[12]</code>، والأخيرة أصغر من <code>k</code>.</p></li></ol>`
  },
  {
    id: 'D10', track: 'ds', topic: 'سلاسل الحلقات',
    title: 'حذف المتكرّر المتجاور',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 1',
    body: `<p>تستقبل العملية رأس سلسلة حلقات أعداد صحيحة (<code>Node&lt;int&gt;</code>)، وقد يكون <code>null</code>. في كل مجموعة متتالية من القيم المتساوية يجب أن تبقى الحلقة الأولى فقط وتُحذف باقي حلقات المجموعة. القيم المتساوية غير المتجاورة لا تُحذف. بعد التنفيذ تبقى حلقات السلسلة بترتيبها دون إنشاء حلقات جديدة.</p><ol><li>اكتبوا العملية <code>public static Node&lt;int&gt; RemoveAdjacentDuplicates(Node&lt;int&gt; first)</code> التي تُعيد رأس السلسلة بعد التعديل. (14 درجة)</li><li>ارسموا السلسلة الناتجة عن تنفيذ العملية على السلسلة <code>5 → 5 → 2 → 5 → 5 → 8 → null</code>. (5 درجات)</li><li>ماذا تُعيد العملية للسلسلة الفارغة وللسلسلة التي كل قيمها متساوية؟ حدّدوا تعقيد زمن التشغيل بدلالة عدد الحلقات <code>n</code>. (6 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static Node&lt;int&gt; RemoveAdjacentDuplicates(Node&lt;int&gt; first)
{
    Node&lt;int&gt; p = first;
    while (p != null &amp;&amp; p.HasNext())
    {
        if (p.GetValue() == p.GetNext().GetValue())
            p.SetNext(p.GetNext().GetNext());   // تخطّي الحلقة المكرّرة
        else
            p = p.GetNext();
    }
    return first;
}</pre><p>لا يتغيّر رأس السلسلة أبدًا لأن الحلقة الأولى من كل مجموعة تبقى؛ لذلك نُعيد <code>first</code>. بعد حذف الحلقة نبقى عند <code>p</code> لنقارنه بالحلقة التالية الجديدة، فتُحذف مجموعات أطول من اثنين.</p></li><li><p>الناتج: <code>5 → 2 → 5 → 8 → null</code> (القيمتان <code>5</code> غير المتجاورتين بقيتا).</p></li><li><p>السلسلة الفارغة: الشرط <code>p != null</code> خاطئ فتُعاد <code>null</code> دون خطأ. كل القيم متساوية (مثل <code>4 → 4 → 4</code>): تبقى حلقة واحدة <code>4 → null</code>. في كل دورة إما نتقدّم حلقة أو نحذف حلقة، فعدد الدورات أقلّ من <code>n</code>؛ تعقيد زمن التشغيل <code>O(n)</code>.</p></li></ol>`
  },
  {
    id: 'D11', track: 'ds', topic: 'سلاسل الحلقات',
    title: 'تلخيص مجموعات متجاورة',
    source: 'مستوحى من نموذج 899381، صيف 2023، سؤال 5',
    body: `<p>للفئة <code>Run</code> عملية بنائية <code>Run(int value, int length)</code> وعمليتا قراءة <code>int GetValue()</code> و<code>int GetLength()</code>. تعبّر الحلقة <code>Node&lt;Run&gt;</code> عن مجموعة قيم متساوية متجاورة، إذ تسجّل قيمتها وطولها (<code>length &gt; 0</code>). المعطى رأس سلسلة حلقات أعداد صحيحة <code>Node&lt;int&gt;</code>، وقد يكون <code>null</code>.</p><ol><li>اكتبوا عملية <code>public static Node&lt;Run&gt; Summarize(Node&lt;int&gt; first)</code> تُعيد رأس سلسلة جديدة من <code>Node&lt;Run&gt;</code> فيها حلقة واحدة لكل مجموعة قيم متساوية متجاورة، بترتيب ظهور المجموعات. لا تغيّروا سلسلة الإدخال. للسلسلة الفارغة تُعيد <code>null</code>. (14 درجة)</li><li>ارسموا السلسلة التي تُعيدها العملية للسلسلة <code>4 → 4 → 4 → 7 → 4 → 4 → null</code>، واكتبوا في كل حلقة القيمة والطول. (5 درجات)</li><li>كيف تُضاف المجموعة الأخيرة إلى النتيجة في عمليتكم؟ حدّدوا تعقيد زمن التشغيل بدلالة عدد حلقات السلسلة <code>n</code>. (6 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static Node&lt;Run&gt; Summarize(Node&lt;int&gt; first)
{
    Node&lt;Run&gt; head = null;
    Node&lt;Run&gt; tail = null;
    Node&lt;int&gt; p = first;
    while (p != null)
    {
        int v = p.GetValue();
        int len = 0;
        while (p != null &amp;&amp; p.GetValue() == v)
        {
            len++;
            p = p.GetNext();
        }
        Node&lt;Run&gt; n = new Node&lt;Run&gt;(new Run(v, len));
        if (head == null)
            head = n;
        else
            tail.SetNext(n);
        tail = n;
    }
    return head;
}</pre></li><li><table class="tr"><tr><th></th><th>الحلقة 1</th><th>الحلقة 2</th><th>الحلقة 3</th></tr><tr><td>value</td><td>4</td><td>7</td><td>4</td></tr><tr><td>length</td><td>3</td><td>1</td><td>2</td></tr></table><p>أي <code>Run(4,3) → Run(7,1) → Run(4,2) → null</code>. القيمة <code>4</code> ظهرت في مجموعتين لأن <code>7</code> يفصل بينهما.</p></li><li><p>الحلقة الداخلية تتوقّف إمّا عند قيمة مختلفة أو عند <code>p == null</code> (نهاية السلسلة). في الحالتين تُضاف المجموعة الحالية بعد الحلقة الداخلية، لذلك تُضاف المجموعة الأخيرة بالطريقة نفسها دون معالجة خاصة، ثم تنتهي الحلقة الخارجية لأن <code>p == null</code>. كل حلقة من سلسلة الإدخال تُزار مرة واحدة، فتعقيد زمن التشغيل <code>O(n)</code>.</p></li></ol>`
  },
  {
    id: 'D12', track: 'ds', topic: 'سلاسل الحلقات',
    title: 'تقاطع سلسلتين',
    source: 'مستوحى من نموذج 899271، صيف 2025 ب، سؤال 1',
    body: `<p>معطى رأسا سلسلتي حلقات أعداد صحيحة <code>l1</code> و<code>l2</code>، وقد يكون أي منهما <code>null</code>. يمكن أن تتكرّر القيمة نفسها داخل السلسلة الواحدة. نرمز بـ <code>n1</code> و<code>n2</code> إلى عدد حلقات السلسلتين.</p><ol><li>اكتبوا عملية <code>public static bool Contains(Node&lt;int&gt; lst, int x)</code> تُعيد <code>true</code> إذا وُجدت القيمة <code>x</code> في السلسلة <code>lst</code>، دون تغييرها. (6 درجات)</li><li>اكتبوا عملية <code>public static Node&lt;int&gt; Intersection(Node&lt;int&gt; l1, Node&lt;int&gt; l2)</code> تُعيد رأس سلسلة جديدة فيها القيم الموجودة في السلسلتين كلتيهما، وكل قيمة مرة واحدة فقط. ترتيب الحلقات في النتيجة غير مهمّ، ولا تغيّروا سلسلتي الإدخال. استعملوا العملية <code>Contains</code>. (12 درجة)</li><li>ماذا تُعيد العملية <code>Intersection</code> إذا لم توجد قيم مشتركة؟ حدّدوا تعقيد زمن التشغيل بدلالة <code>n1</code> و<code>n2</code>. (7 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool Contains(Node&lt;int&gt; lst, int x)
{
    while (lst != null)
    {
        if (lst.GetValue() == x)
            return true;
        lst = lst.GetNext();
    }
    return false;
}</pre><p>تغيير <code>lst</code> داخل العملية يغيّر المتغيّر المحلي فقط، فلا تتغيّر السلسلة نفسها.</p></li><li><pre>public static Node&lt;int&gt; Intersection(Node&lt;int&gt; l1, Node&lt;int&gt; l2)
{
    Node&lt;int&gt; res = null;
    for (Node&lt;int&gt; p = l1; p != null; p = p.GetNext())
    {
        int v = p.GetValue();
        if (Contains(l2, v) &amp;&amp; !Contains(res, v))
            res = new Node&lt;int&gt;(v, res);      // إضافة في بداية النتيجة
    }
    return res;
}</pre><p><span class="note">مثال: <code>l1 = 3 → 1 → 3 → 5 → 2</code> و<code>l2 = 2 → 3 → 9 → 3</code> تُعيد سلسلة فيها <code>3</code> و<code>2</code> مرة واحدة لكل منهما (<code>2 → 3</code>).</span></p></li><li><p>إذا لم توجد قيم مشتركة لا يُنشأ أي حلقة وتُعاد <code>null</code> (سلسلة فارغة). التعقيد: لكل حلقة من <code>l1</code> (<code>n1</code> مرة) نُنفّذ <code>Contains(l2, v)</code> وزمنها <code>O(n2)</code>، و<code>Contains(res, v)</code> وزمنها <code>O(|res|)</code>؛ وبما أن قيم <code>res</code> كلها مختلفة وموجودة في <code>l2</code>، فإن <code>|res| &lt;= n2</code>. إذن الزمن الكلي <code>O(n1 · n2)</code>.</p></li></ol>`
  },
  {
    id: 'D13', track: 'ds', topic: 'الأشجار البينارية',
    title: 'مسارات متزايدة',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 3',
    body: `<p>مسار من الجذر إلى ورقة في شجرة بينارية من أعداد صحيحة يُسمّى «متزايدًا تمامًا» إذا كانت قيمة كل ابن فيه أكبر من قيمة أبيه. تُعتبر الشجرة الفارغة، والشجرة التي فيها جذر فقط، محقّقتين للشرط.</p><ol><li>اكتبوا عملية تراجعية <code>public static bool AllPathsRise(BinNode&lt;int&gt; root)</code> تُعيد <code>true</code> إذا كانت جميع المسارات من الجذر إلى أوراق الشجرة متزايدة تمامًا. افحصوا وجود الابن قبل قراءة قيمته. (12 درجة)</li><li>ارسموا شجرة فيها خمس عقد على الأقل، فيها مسار من الجذر إلى ورقة يحقّق الشرط ومسار آخر لا يحقّقه، واكتبوا ما تُعيده العملية لها. (6 درجات)</li><li>هل تكفي مقارنة قيمة كل عقدة بقيمة الجذر فقط؟ علّلوا بمثال. حدّدوا تعقيد زمن التشغيل بدلالة عدد العقد <code>n</code>. (7 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool AllPathsRise(BinNode&lt;int&gt; root)
{
    if (root == null)
        return true;
    if (root.HasLeft() &amp;&amp; root.GetLeft().GetValue() &lt;= root.GetValue())
        return false;
    if (root.HasRight() &amp;&amp; root.GetRight().GetValue() &lt;= root.GetValue())
        return false;
    return AllPathsRise(root.GetLeft()) &amp;&amp; AllPathsRise(root.GetRight());
}</pre><p>شرط التوقّف: الشجرة الفارغة تحقّق الشرط. الورقة تحقّقه أيضًا (لا ابن لها، ثم تُستدعى العملية على <code>null</code> مرتين وتُعيد <code>true</code>).</p></li><li><pre>        3
       / \\
      5   8
     / \\
    7   4</pre><p>المسار <code>3 → 5 → 7</code> متزايد تمامًا، والمسار <code>3 → 8</code> أيضًا، أما المسار <code>3 → 5 → 4</code> فغير متزايد لأن <code>4 &lt; 5</code>. تُعيد العملية <code>false</code>.</p></li><li><p>لا تكفي المقارنة بالجذر. في الشجرة أعلاه كل عقدة غير الجذر أكبر من الجذر <code>3</code> (<code>5, 8, 7, 4</code>)، ومع ذلك ليست جميع المسارات متزايدة، لأن <code>4</code> أصغر من أبيه <code>5</code>. الشرط يخصّ علاقة كل ابن بأبيه المباشر. كل عقدة تُزار مرة واحدة على الأكثر بعمل ثابت، فتعقيد زمن التشغيل <code>O(n)</code>.</p></li></ol>`
  },
  {
    id: 'D14', track: 'ds', topic: 'الأشجار البينارية',
    title: 'مجموع الأوراق',
    source: 'مستوحى من نموذج 899271، صيف 2026 ب، سؤال 3',
    body: `<p>قيم عقد شجرة بينارية <code>BinNode&lt;int&gt;</code> أعداد صحيحة، وقد تكون سالبة. الورقة هي عقدة ليس لها ابن أيسر ولا ابن أيمن. اعتبروا الشجرة <code>t</code> الآتية (للبند 3):</p><pre>        5
       / \\
      2   -3
       \\
        7</pre><ol><li>اكتبوا عملية تراجعية <code>public static int LeavesSum(BinNode&lt;int&gt; t)</code> تُعيد مجموع قيم الأوراق. مجموع أوراق شجرة فارغة هو <code>0</code>. (7 درجات)</li><li>اكتبوا عملية تراجعية <code>public static int CountLeavesAbove(BinNode&lt;int&gt; t, int x)</code> تُعيد عدد الأوراق التي قيمتها أكبر من <code>x</code>. (7 درجات)</li><li>ما قيمة <code>LeavesSum(t)</code> وما قيمة <code>CountLeavesAbove(t, 0)</code> للشجرة <code>t</code> أعلاه؟ (4 درجات)</li><li>ما الفرق بين الورقة وعقدة لها ابن واحد؟ لماذا لا تكفي العبارة «إذا لم يكن لها ابن أيسر» لتعريف الورقة؟ حدّدوا تعقيد زمن التشغيل لكل من العمليتين بدلالة عدد العقد <code>n</code>. (7 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int LeavesSum(BinNode&lt;int&gt; t)
{
    if (t == null)
        return 0;
    if (!t.HasLeft() &amp;&amp; !t.HasRight())
        return t.GetValue();          // ورقة
    return LeavesSum(t.GetLeft()) + LeavesSum(t.GetRight());
}</pre></li><li><pre>public static int CountLeavesAbove(BinNode&lt;int&gt; t, int x)
{
    if (t == null)
        return 0;
    if (!t.HasLeft() &amp;&amp; !t.HasRight())
        return t.GetValue() &gt; x ? 1 : 0;
    return CountLeavesAbove(t.GetLeft(), x) + CountLeavesAbove(t.GetRight(), x);
}</pre></li><li><p>أوراق <code>t</code>: <code>7</code> و<code>-3</code> (العقدة <code>2</code> لها ابن أيمن، فليست ورقة). <code>LeavesSum(t) = 7 + (-3) = 4</code>. <code>CountLeavesAbove(t, 0) = 1</code> (الورقة <code>7</code> فقط).</p></li><li><p>الورقة بلا ابنين، أما العقدة ذات الابن الواحد (مثل <code>2</code> أعلاه) فلها ابن أيمن؛ إذا عاملناها كورقة لأن ابنها الأيسر غير موجود نحسب قيمتها <code>2</code> خطأً ونُهمل الورقة <code>7</code>. يجب أن يغيب الابنان معًا. في العمليتين تُزار كل عقدة مرة واحدة بعمل ثابت: <code>O(n)</code>.</p></li></ol>`
  },
  {
    id: 'D15', track: 'ds', topic: 'الأشجار البينارية',
    title: 'أعمق ورقة مطابقة',
    source: 'مستوحى من نموذج 899271، صيف 2026 ب، سؤال 3',
    body: `<p>مستوى الجذر هو <code>0</code>، ومستوى ابنه <code>1</code>، وهكذا. الورقة هي عقدة ليس لها ابنان. تستقبل العملية شجرة بينارية من أعداد صحيحة (قد تكون فارغة) وعددًا صحيحًا <code>x</code>.</p><ol><li>اكتبوا عملية تراجعية <code>public static int DeepestLeaf(BinNode&lt;int&gt; t, int x)</code> تُعيد أكبر مستوى توجد فيه ورقة قيمتها <code>x</code>، وتُعيد <code>-1</code> إذا لم توجد ورقة قيمتها <code>x</code>. (12 درجة)</li><li>ارسموا شجرة فيها <code>x = 4</code> في عقدة داخلية (ليست ورقة) وفي ورقتين على مستويين مختلفين، واكتبوا القيمة التي تُعيدها العملية لها. (6 درجات)</li><li>لماذا لا يجوز أن تُحتسب عقدة داخلية قيمتها <code>x</code>؟ حدّدوا تعقيد زمن التشغيل بدلالة عدد العقد <code>n</code>. (7 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int DeepestLeaf(BinNode&lt;int&gt; t, int x)
{
    if (t == null)
        return -1;
    if (!t.HasLeft() &amp;&amp; !t.HasRight())
        return t.GetValue() == x ? 0 : -1;
    int m = Math.Max(DeepestLeaf(t.GetLeft(), x), DeepestLeaf(t.GetRight(), x));
    if (m == -1)
        return -1;
    return m + 1;
}</pre><p>الفكرة: ورقة مطابقة مستواها <code>0</code> داخل الشجرة الفرعية التي جذرها هو الورقة؛ وكلما صعدنا إلى الأب نضيف <code>1</code>، بشرط أن توجد ورقة مطابقة في إحدى الشجرتين الفرعيتين (<code>m != -1</code>).</p></li><li><pre>          4
        /   \\
       4     1
      / \\     \\
     2   4     3
                \\
                 4</pre><p>الجذر <code>4</code> والابن الأيسر <code>4</code> عقدتان داخليتان؛ أوراق <code>4</code>: ابن أيمن للابن الأيسر (المستوى 2) والابن الأيمن للعقدة <code>3</code> (المستوى 3). القيمة المعادة: <code>3</code>.</p></li><li><p>المطلوب ورقة فقط. عقدة داخلية قيمتها <code>x</code> ليست ورقة، ولو احتُسبت لأُعيد مستوى عقدة ليست ورقة (مثلًا المستوى <code>0</code> للجذر <code>4</code> في الشجرة أعلاه، بينما أعمق ورقة مطابقة في المستوى <code>3</code>). لذلك لا تُفحص قيمة العقدة إلا بعد التأكد أنها ورقة. تُزار كل عقدة مرة واحدة بعمل ثابت: <code>O(n)</code>.</p></li></ol>`
  },
  {
    id: 'D16', track: 'ds', topic: 'الراصة',
    title: 'تدوير الراصة بالتراجع',
    source: 'مستوحى من نموذج 899381، صيف 2018، سؤال 4، وصيف 2022، سؤال 6',
    body: `<p>راصة <code>s</code> أعداد صحيحة. استعملوا عمليات الراصة فقط: <code>Push</code>، <code>Pop</code>، <code>Top</code>، <code>IsEmpty</code>. في هذا السؤال لا يجوز استعمال راصة مساعدة أو أي مبنى معطيات آخر؛ استعملوا التراجع.</p><ol><li>اكتبوا عملية تراجعية <code>public static int RemoveBottom(Stack&lt;int&gt; s)</code> تُزيل العنصر الأسفل (القاع) من الراصة وتُعيده، وتُبقي باقي العناصر بترتيبها. افترضوا أن الراصة ليست فارغة. (9 درجات)</li><li>اكتبوا عملية <code>public static void BottomToTop(Stack&lt;int&gt; s)</code> تنقل عنصر القاع إلى القمّة وتُبقي ترتيب باقي العناصر. استعملوا العملية في البند 1. يجب أن تعمل العملية أيضًا على راصة فارغة (لا تفعل شيئًا). (7 درجات)</li><li>اكتبوا عملية <code>public static void RotateK(Stack&lt;int&gt; s, int k)</code> تكرّر عملية <code>BottomToTop</code> بعدد <code>k</code> مرة، حيث <code>k &gt;= 0</code>. حدّدوا تعقيد زمن التشغيل بدلالة <code>n</code> (عدد عناصر الراصة) و<code>k</code>. (9 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int RemoveBottom(Stack&lt;int&gt; s)
{
    int top = s.Pop();
    if (s.IsEmpty())
        return top;                   // هذا هو عنصر القاع
    int bottom = RemoveBottom(s);
    s.Push(top);                      // إعادة العناصر الأعلى بعد العودة
    return bottom;
}</pre><p>الراصة <code>(القمّة→القاع) 1,2,3,4</code>: تُخرَج العناصر <code>1,2,3</code> أثناء النزول، ويُعيد الاستدعاء الأخير <code>4</code> (والراصة فارغة)، ثم يُدفع <code>3</code> فـ<code>2</code> فـ<code>1</code> أثناء العودة، فتصير <code>1,2,3</code>.</p></li><li><pre>public static void BottomToTop(Stack&lt;int&gt; s)
{
    if (s.IsEmpty())
        return;
    int b = RemoveBottom(s);
    s.Push(b);
}</pre><p>مثال: <code>1,2,3,4</code> ← <code>4,1,2,3</code> (من القمّة إلى القاع).</p></li><li><pre>public static void RotateK(Stack&lt;int&gt; s, int k)
{
    if (k == 0)
        return;
    BottomToTop(s);
    RotateK(s, k - 1);
}</pre><p>كل <code>BottomToTop</code> يستدعي <code>RemoveBottom</code> وهو <code>O(n)</code>، وهناك <code>k</code> نقلات: تعقيد زمن التشغيل <code>O(k · n)</code>. مثال: <code>1,2,3,4</code> مع <code>k = 3</code> تعطي <code>2,3,4,1</code>.</p><p><span class="note">بعد <code>n</code> نقلات تعود الراصة إلى حالتها الأصلية، لذلك يمكن تقليل <code>k</code> إلى <code>k % n</code> (للراصة غير الفارغة) فيصير الزمن <code>O(n²)</code> على الأكثر.</span></p></li></ol>`
  },
  {
    id: 'D17', track: 'ds', topic: 'الراصة',
    title: 'حذف المجموعات المتكرّرة',
    source: 'مستوحى من نموذج 899381، صيف 2020 ب، سؤال 5',
    body: `<p>راصة أعداد صحيحة قد تكون فارغة. «مجموعة» في الراصة هي عناصر متساوية ومتجاورة، لا يساويها العنصر الذي قبلها ولا العنصر الذي بعدها. المجموعة «مكرّرة» إذا كان فيها عنصران على الأقل. استعملوا عمليات الراصة فقط: <code>Push</code>، <code>Pop</code>، <code>Top</code>، <code>IsEmpty</code>.</p><p>مثال: الراصة <code>3, 3, 8, 2, 2, 2</code> (من القمّة إلى القاع) فيها ثلاث مجموعات: <code>3,3</code> و<code>8</code> و<code>2,2,2</code>، منها مجموعتان مكرّرتان.</p><ol><li>اكتبوا عملية <code>public static Stack&lt;int&gt; OnePerRun(Stack&lt;int&gt; s)</code> تُعيد راصة جديدة فيها عنصر واحد من كل مجموعة في <code>s</code>، بالترتيب نفسه من القمّة إلى القاع. يجوز أن تُفرَّغ <code>s</code>. (9 درجات)</li><li>اكتبوا عملية <code>public static void RemoveRepeatedRuns(Stack&lt;int&gt; s)</code> تحذف من <code>s</code> نفسها جميع عناصر المجموعات المكرّرة، وتُبقي عناصر المجموعات ذات العنصر الواحد بترتيبها. يجوز استعمال راصة مساعدة. (10 درجات)</li><li>ارسموا الراصة الناتجة عن كل من العمليتين للراصة <code>3, 3, 8, 2, 2, 2</code> (من القمّة إلى القاع). (6 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static Stack&lt;int&gt; OnePerRun(Stack&lt;int&gt; s)
{
    Stack&lt;int&gt; tmp = new Stack&lt;int&gt;();
    while (!s.IsEmpty())
    {
        int v = s.Pop();
        if (tmp.IsEmpty() || tmp.Top() != v)
            tmp.Push(v);              // أول عنصر من مجموعة جديدة
    }
    Stack&lt;int&gt; res = new Stack&lt;int&gt;();
    while (!tmp.IsEmpty())
        res.Push(tmp.Pop());          // عكس الترتيب لاستعادة الترتيب الأصلي
    return res;
}</pre></li><li><pre>public static void RemoveRepeatedRuns(Stack&lt;int&gt; s)
{
    Stack&lt;int&gt; tmp = new Stack&lt;int&gt;();
    while (!s.IsEmpty())
    {
        int v = s.Pop();
        int count = 1;
        while (!s.IsEmpty() &amp;&amp; s.Top() == v)
        {
            s.Pop();
            count++;
        }
        if (count == 1)
            tmp.Push(v);              // مجموعة مفردة: نحتفظ بها
    }
    while (!tmp.IsEmpty())
        s.Push(tmp.Pop());
}</pre></li><li><table class="tr"><tr><th></th><th>من القمّة إلى القاع</th></tr><tr><td>الأصل</td><td>3, 3, 8, 2, 2, 2</td></tr><tr><td>OnePerRun</td><td>3, 8, 2</td></tr><tr><td>RemoveRepeatedRuns</td><td>8</td></tr></table><p><span class="note">اختبار إضافي: الراصة <code>5, 1, 1, 5</code>: <code>OnePerRun</code> تُعطي <code>5, 1, 5</code> (القيمتان <code>5</code> غير متجاورتين فتبقيان)، و<code>RemoveRepeatedRuns</code> تُبقي <code>5, 5</code>.</span></p></li></ol>`
  },
  {
    id: 'D18', track: 'ds', topic: 'الأشجار البينارية',
    title: 'مسار أحرف',
    source: 'مستوحى من نموذج 899381، صيف 2022، سؤال 7',
    body: `<p>عقد الشجرة البينارية <code>BinNode&lt;char&gt;</code> تحتوي أحرفًا. يُقرأ المسار بدءًا من عقدة والنزول في كل خطوة إلى الابن الأيسر أو الأيمن. نقول إن النص <code>s</code> (غير فارغ) «مطابق» لمسار إذا كانت أحرف المسار بالترتيب هي أحرف <code>s</code> تمامًا، وكان آخر حرف في المسار في <b>ورقة</b>. الورقة عقدة ليس لها ابنان. اعتبروا الشجرة <code>tree</code> الآتية:</p><pre>        a
       / \\
      b   c
     / \\   \\
    c   d   d</pre><ol><li>اكتبوا عملية تراجعية <code>public static bool MatchFrom(BinNode&lt;char&gt; n, string s, int i)</code> تُعيد <code>true</code> إذا وُجد مسار يبدأ من العقدة <code>n</code> أحرفه هي <code>s[i], s[i+1], …, s[s.Length-1]</code> وينتهي بورقة. افترضوا أن <code>0 &lt;= i &lt; s.Length</code>، وقد يكون <code>n</code> يساوي <code>null</code>. (9 درجات)</li><li>اكتبوا عملية <code>public static bool ExistsPath(BinNode&lt;char&gt; root, string s)</code> تُعيد <code>true</code> إذا وُجد في الشجرة مسار مطابق للنص <code>s</code> يبدأ من <b>أي</b> عقدة فيها. استعملوا <code>MatchFrom</code>. (7 درجات)</li><li>ما ناتج <code>ExistsPath(tree, s)</code> للنصوص: <code>"abd"</code>، <code>"ab"</code>، <code>"bd"</code>، <code>"ac"</code>، <code>"cd"</code>؟ علّلوا الناتج لكل منها باختصار. (6 درجات)</li><li>ماذا تُعيد <code>ExistsPath</code> إذا كانت الشجرة فارغة؟ وإذا كان طول <code>s</code> أكبر من طول كل مسار في الشجرة؟ (3 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool MatchFrom(BinNode&lt;char&gt; n, string s, int i)
{
    if (n == null || n.GetValue() != s[i])
        return false;
    if (i == s.Length - 1)                       // آخر حرف في النص
        return !n.HasLeft() &amp;&amp; !n.HasRight();    // يجب أن تكون ورقة
    return MatchFrom(n.GetLeft(), s, i + 1) || MatchFrom(n.GetRight(), s, i + 1);
}</pre></li><li><pre>public static bool ExistsPath(BinNode&lt;char&gt; root, string s)
{
    if (root == null)
        return false;
    return MatchFrom(root, s, 0)
        || ExistsPath(root.GetLeft(), s)
        || ExistsPath(root.GetRight(), s);
}</pre></li><li><table class="tr"><tr><th>النص</th><th>الناتج</th><th>التعليل</th></tr><tr><td>"abd"</td><td>true</td><td>a ← b ← d (d ورقة)</td></tr><tr><td>"ab"</td><td>false</td><td>العقدة b ليست ورقة (لها ابنان)</td></tr><tr><td>"bd"</td><td>true</td><td>يبدأ من العقدة b: b ← d (ورقة)</td></tr><tr><td>"ac"</td><td>false</td><td>a ← c (الابن الأيمن) لكن c ليست ورقة (لها ابن d)؛ ولا توجد عقدة c أخرى تحت a</td></tr><tr><td>"cd"</td><td>true</td><td>يبدأ من c (الأيمن): c ← d (ورقة)</td></tr></table></li><li><p>شجرة فارغة: <code>ExistsPath</code> تُعيد <code>false</code> (شرط التوقّف <code>root == null</code>). إذا كان النص أطول من كل مسار: يصل <code>MatchFrom</code> إلى <code>null</code> قبل انتهاء النص فيُعيد <code>false</code>، فتكون النتيجة <code>false</code>.</p></li></ol>`
  },
  {
    id: 'D19', track: 'ds', topic: 'الدور',
    title: 'تجميع الحجوزات',
    source: 'مستوحى من نموذج 899271، صيف 2026، سؤال 1',
    body: `<p>للفئة <code>Booking</code> عملية بنائية <code>Booking(int flight, int seats)</code> وعمليتا قراءة: <code>int GetFlight()</code> التي تُعيد رمز الرحلة، و<code>int GetSeats()</code> التي تُعيد عدد المقاعد المحجوزة (عدد موجب). الدور <code>q</code> من النمط <code>Queue&lt;Booking&gt;</code> قد يكون فارغًا، وكل عناصره مختلفة عن <code>null</code>. مجموع المقاعد لأي رمز رحلة لا يتجاوز مجال <code>int</code>. استعملوا عمليات الدور فقط: <code>Insert</code>، <code>Remove</code>، <code>Head</code>، <code>IsEmpty</code>. لا يجوز استعمال مصفوفات أو سلاسل حلقات. يجب أن يبقى الدور <code>q</code> بترتيبه الأصلي بعد كل عملية.</p><p>مثال: الدور (من الرأس) <code>(101,3), (205,4), (101,2), (330,1), (205,1)</code> فيه للرحلة <code>101</code> خمسة مقاعد، وللرحلة <code>205</code> خمسة، وللرحلة <code>330</code> مقعد واحد.</p><ol><li>اكتبوا عملية <code>public static int TotalSeats(Queue&lt;Booking&gt; q, int flight)</code> تُعيد مجموع المقاعد المحجوزة للرحلة <code>flight</code>. (8 درجات)</li><li>اكتبوا عملية <code>public static Queue&lt;int&gt; TopFlights(Queue&lt;Booking&gt; q)</code> تُعيد دورًا فيه رموز الرحلات التي مجموع مقاعدها أكبر ما يمكن، رمزًا واحدًا لكل رحلة وبأي ترتيب. للدور الفارغ تُعيد دورًا فارغًا. استعملوا العملية <code>TotalSeats</code>، ويجوز كتابة عمليات مساعدة أخرى. (12 درجة)</li><li>حدّدوا تعقيد زمن التشغيل لكل من العمليتين بدلالة <code>n</code> عدد الحجوزات في الدور. (5 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static int TotalSeats(Queue&lt;Booking&gt; q, int flight)
{
    int sum = 0;
    q.Insert(null);                   // القيمة المنهية: الدور لا يحتوي null
    Booking b = q.Remove();
    while (b != null)
    {
        if (b.GetFlight() == flight)
            sum += b.GetSeats();
        q.Insert(b);                  // يعود الحجز إلى النهاية
        b = q.Remove();
    }
    return sum;                       // أُخرجت null وبقي الدور كما كان
}</pre></li><li><pre>public static int Size(Queue&lt;Booking&gt; q)
{
    int n = 0;
    q.Insert(null);
    Booking b = q.Remove();
    while (b != null)
    {
        n++;
        q.Insert(b);
        b = q.Remove();
    }
    return n;
}

public static bool Has(Queue&lt;int&gt; r, int f)      // يبقي r بترتيبه
{
    Queue&lt;int&gt; tmp = new Queue&lt;int&gt;();
    bool found = false;
    while (!r.IsEmpty())
    {
        int v = r.Remove();
        if (v == f)
            found = true;
        tmp.Insert(v);
    }
    while (!tmp.IsEmpty())
        r.Insert(tmp.Remove());
    return found;
}

public static Queue&lt;int&gt; TopFlights(Queue&lt;Booking&gt; q)
{
    Queue&lt;int&gt; res = new Queue&lt;int&gt;();
    int n = Size(q);
    int max = 0;
    for (int i = 0; i &lt; n; i++)               // الدورة الأولى: أكبر مجموع
    {
        Booking b = q.Remove();
        q.Insert(b);
        max = Math.Max(max, TotalSeats(q, b.GetFlight()));
    }
    for (int i = 0; i &lt; n; i++)               // الدورة الثانية: جمع الرموز
    {
        Booking b = q.Remove();
        q.Insert(b);
        int f = b.GetFlight();
        if (TotalSeats(q, f) == max &amp;&amp; !Has(res, f))
            res.Insert(f);
    }
    return res;
}</pre><p>بعد <code>n</code> إخراجات وإدخالات يعود الدور إلى ترتيبه الأصلي. لا نضع <code>null</code> في الدور أثناء الدورتين (لأن <code>TotalSeats</code> تُدخل <code>null</code> بنفسها وتُخرجها)، لذلك نحسب العدد <code>n</code> قبل الحلقات. للمثال تُعيد <code>101, 205</code> (مجموعهما <code>5</code> لكل منهما).</p></li><li><p><code>TotalSeats</code>: <code>O(n)</code>. <code>TopFlights</code>: كل دورة من الدورتين تستدعي <code>TotalSeats</code> <code>n</code> مرة، وهي <code>O(n)</code> لكل استدعاء، فالزمن <code>O(n²)</code>؛ و<code>Has</code> على <code>res</code> (حجمه <code>≤ n</code>) تضيف <code>O(n)</code> لكل حجز، فلا تغيّر الصيغة: <code>O(n²)</code> إجمالًا.</p></li></ol>`
  },
  {
    id: 'D20', track: 'ds', topic: 'الدور',
    title: 'عنصر أكبر من جاريه',
    source: 'مستوحى من نموذج 899271، صيف 2024، سؤال 1',
    body: `<p>يحتوي الدور <code>q</code> أعدادًا صحيحة. تُرقَّم مواضع العناصر ابتداءً من <code>1</code> عند الرأس. نقول إن الموضع <code>pos</code> «قمّة» إذا كان له عنصر قبله وعنصر بعده، وكانت قيمته أكبر من قيمتي العنصرين المجاورين له (الأول والأخير ليسا قمّتين أبدًا). استعملوا عمليات الدور فقط: <code>Insert</code>، <code>Remove</code>، <code>Head</code>، <code>IsEmpty</code>. لا يجوز استعمال مصفوفة أو سلسلة حلقات، ويجب أن يبقى الدور بترتيبه الأصلي بعد كل عملية.</p><p>مثال: في الدور <code>2, 9, 4, 4, 7, 1, 5</code> المواضع <code>2</code> (القيمة <code>9</code>) و<code>5</code> (القيمة <code>7</code>) هما قمّتان. الموضع <code>4</code> ليس قمّة لأن قيمته <code>4</code> لا تزيد على جاره <code>4</code>.</p><ol><li>اكتبوا عملية <code>public static bool IsPeak(Queue&lt;int&gt; q, int pos)</code> تُعيد <code>true</code> إذا كان الموضع <code>pos</code> قمّة. افترضوا أن <code>1 &lt;= pos &lt;=</code> عدد عناصر الدور. (10 درجات)</li><li>اكتبوا عملية <code>public static int CountPeaks(Queue&lt;int&gt; q)</code> تُعيد عدد القمم في الدور. (9 درجات)</li><li>ما ناتج العمليتين إذا كان عدد عناصر الدور أقلّ من <code>3</code>؟ حدّدوا تعقيد زمن التشغيل والمساحة الإضافية في حلّكم لكل من العمليتين. (6 درجات)</li></ol>`,
    solution: `<ol><li><pre>public static bool IsPeak(Queue&lt;int&gt; q, int pos)
{
    Queue&lt;int&gt; tmp = new Queue&lt;int&gt;();
    int i = 0;
    int a = 0, b = 0, c = 0;          // قيم الموضع pos-1 و pos و pos+1
    bool hasA = false, hasC = false;
    while (!q.IsEmpty())
    {
        int v = q.Remove();
        tmp.Insert(v);
        i++;
        if (i == pos - 1) { a = v; hasA = true; }
        if (i == pos)     b = v;
        if (i == pos + 1) { c = v; hasC = true; }
    }
    while (!tmp.IsEmpty())
        q.Insert(tmp.Remove());       // استعادة الدور
    return hasA &amp;&amp; hasC &amp;&amp; b &gt; a &amp;&amp; b &gt; c;
}</pre><p>إذا كان <code>pos = 1</code> لا يوجد عنصر قبله (<code>hasA = false</code>)، وإذا كان <code>pos</code> هو الأخير لا يوجد عنصر بعده (<code>hasC = false</code>): النتيجة <code>false</code>.</p></li><li><pre>public static int CountPeaks(Queue&lt;int&gt; q)
{
    Queue&lt;int&gt; tmp = new Queue&lt;int&gt;();
    int count = 0, i = 0;
    int a = 0, b = 0;                 // العنصران السابقان للعنصر الحالي
    while (!q.IsEmpty())
    {
        int v = q.Remove();
        tmp.Insert(v);
        i++;
        if (i &gt;= 3 &amp;&amp; b &gt; a &amp;&amp; b &gt; v)
            count++;                  // b هو العنصر الأوسط
        a = b;
        b = v;
    }
    while (!tmp.IsEmpty())
        q.Insert(tmp.Remove());
    return count;
}</pre><p>للمثال تُعيد <code>2</code>.</p></li><li><p>إذا كان عدد العناصر أقلّ من <code>3</code> لا يوجد موضع له عنصر قبله وبعده، فتُعيد <code>IsPeak</code> دائمًا <code>false</code> وتُعيد <code>CountPeaks</code> القيمة <code>0</code>. التعقيد: كل عنصر يُخرَج ويُدخَل مرتين، فزمن التشغيل <code>O(n)</code> لكل عملية، والمساحة الإضافية <code>O(n)</code> بسبب الدور <code>tmp</code>.</p></li></ol>`
  },
  {
    id: 'O01', track: 'oop', topic: 'التوريث والتصميم',
    title: 'أجهزة ومصادر طاقة',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 10',
    body: `<p>في برنامج لإدارة الأجهزة الكهربائيّة، لكلّ جهاز (<code>Device</code>) اسم (نصّ). الجهاز العامل بالبطاريّات (<code>BatteryDevice</code>) هو جهاز له عدد بطاريّات (عدد صحيح موجب)، والجهاز الشمسيّ (<code>SolarDevice</code>) هو جهاز له مساحة لوح بالسنتيمترات المربّعة (عدد صحيح موجب). افترضوا أنّ العمليّة <code>GetName()</code> موجودة في الفئة <code>Device</code> ولا حاجة لتطبيقها.</p>
<ol>
<li>ارسموا مخطَّطًا هرميًّا يصف العلاقة بين الفئات الثلاث (أشيروا إلى التوريث بواسطة سهم). اكتبوا عناوين الفئات وصفاتها (<code>private</code>) وعملياتها البنائية؛ كلّ عملية بنائية تستقبل جميع القيم التي يحتاجها كائن فئتها، وتستدعي العملية البنائية للفئة الأساس. <b>(8 درجات)</b></li>
<li>أضيفوا إلى الفئة <code>Device</code> العملية <code>public virtual string Describe()</code> التي تعيد اسم الجهاز، وأعيدوا تعريفها (<code>override</code>) في كلّ فئة وارثة بحيث تعيد نصّ الفئة الأساس متبوعًا بمعلومة الطاقة (استعملوا <code>base.Describe()</code>). <b>(8 درجات)</b></li>
<li>اكتبوا العملية <code>static void PrintAll(Device[] arr)</code> التي تطبع وصف كلّ حدّ في المصفوفة (لا يوجد في المصفوفة حدّ <code>null</code>) بتعليمة واحدة داخل الحلقة، دون استعمال <code>is</code> و<code>as</code>. اشرحوا كيف يُختار تنفيذ <code>Describe()</code> لكلّ حدّ، واكتبوا ما تطبعه العملية للمصفوفة <code>{ new BatteryDevice("Torch", 2), new SolarDevice("Lamp", 150), new Device("Plug") }</code>. <b>(9 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b> مخطَّط هرمي: <code>BatteryDevice</code> و<code>SolarDevice</code> ترثان <code>Device</code> (سهم من كلّ منهما إلى <code>Device</code>).</p>
<pre>public class Device
{
    private string name;
    public Device(string name) { this.name = name; }
    public string GetName() { return name; }
    public virtual string Describe() { return name; }
}
public class BatteryDevice : Device
{
    private int batteries;
    public BatteryDevice(string name, int batteries) : base(name)
    {
        this.batteries = batteries;
    }
    public override string Describe()
    {
        return base.Describe() + ", batteries: " + batteries;
    }
}
public class SolarDevice : Device
{
    private int panelArea;
    public SolarDevice(string name, int panelArea) : base(name)
    {
        this.panelArea = panelArea;
    }
    public override string Describe()
    {
        return base.Describe() + ", panel: " + panelArea + " cm2";
    }
}</pre>
<p><b>البند 3.</b></p>
<pre>static void PrintAll(Device[] arr)
{
    for (int i = 0; i &lt; arr.Length; i++)
        Console.WriteLine(arr[i].Describe());
}</pre>
<p>المخرَج:</p>
<pre>Torch, batteries: 2
Lamp, panel: 150 cm2
Plug</pre>
<p>الشرح: العملية <code>Describe()</code> معرَّفة <code>virtual</code> ومُعاد تعريفها بـ<code>override</code>، لذلك يُختار التنفيذ وقت التشغيل حسب <b>نمط الكائن الفعلي</b> الذي يشير إليه الحدّ، وليس حسب نمط المصفوفة <code>Device</code>. لذلك يكفي استدعاء واحد، وتُضاف أنماط أجهزة جديدة دون تغيير <code>PrintAll</code>.</p>
<span class="note">خطأ شائع: نسيان <code>: base(name)</code> فلا يُترجَم الباني (لا يوجد باني افتراضي في <code>Device</code>)، أو كتابة <code>Describe()</code> في الفئة الوارثة دون <code>override</code> فيُستدعى تنفيذ الأساس لكلّ الحدود.</span>`
  },
  {
    id: 'O02', track: 'oop', topic: 'تتبّع تعدّد الأشكال',
    title: 'إنشاء واستدعاء افتراضي',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 11',
    body: `<p>معطاة الفئتان <code>BaseItem</code> و<code>BonusItem</code>:</p>
<pre>public class BaseItem
{
    protected int value;
    public BaseItem(int v) { value = v; }
    public virtual int Score() { return value; }
}
public class BonusItem : BaseItem
{
    private int bonus;
    public BonusItem(int v, int b) : base(v) { bonus = b; }
    public override int Score() { return base.Score() + bonus; }
}</pre>
<p>وأمامكم قطعة الكود الآتية في العملية <code>Main</code>:</p>
<pre>BaseItem x = new BonusItem(4, 3);
BaseItem y = new BaseItem(2);
Console.WriteLine(x.Score());
Console.WriteLine(y.Score());</pre>
<ol>
<li>اعرضوا الكائنين اللذين تكوّنا (نمط التوجيه، نمط الكائن وقيم الصفات)، واكتبوا مخرَج قطعة الكود. <b>(8 درجات)</b></li>
<li>اكتبوا لكلّ من <code>x</code> و<code>y</code> نمط التوجيه ونمط الكائن. <b>(5 درجات)</b></li>
<li>حُذفت العملية <code>Score()</code> من الفئة <code>BonusItem</code> (بقيت الصفة <code>bonus</code> والباني). ما مخرَج قطعة الكود الآن؟ علّلوا. <b>(6 درجات)</b></li>
<li>أُعيدت العملية <code>Score()</code> إلى الفئة <code>BonusItem</code> لكن دون الكلمة <code>override</code> (الكود يُترجم مع تحذير). ما مخرَج قطعة الكود الأصلية؟ وماذا يُطبع عند تنفيذ التعليمتين <code>BonusItem z = new BonusItem(4, 3);</code> و<code>Console.WriteLine(z.Score());</code>؟ علّلوا. <b>(6 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b></p>
<table class="tr"><tr><th>التوجيه</th><th>نمط الكائن</th><th>الصفات</th></tr>
<tr><td><code>x</code></td><td><code>BonusItem</code></td><td><code>value = 4</code>, <code>bonus = 3</code></td></tr>
<tr><td><code>y</code></td><td><code>BaseItem</code></td><td><code>value = 2</code></td></tr></table>
<p>المخرَج: <code>7</code> ثم <code>2</code>. (<code>x.Score()</code> ينفّذ تنفيذ <code>BonusItem</code>: <code>4 + 3</code>.)</p>
<p><b>البند 2.</b> <code>x</code>: نمط التوجيه <code>BaseItem</code>، نمط الكائن <code>BonusItem</code>. <code>y</code>: نمط التوجيه <code>BaseItem</code>، نمط الكائن <code>BaseItem</code>.</p>
<p><b>البند 3.</b> المخرَج: <code>4</code> ثم <code>2</code>. الفئة <code>BonusItem</code> ترث <code>Score()</code> من <code>BaseItem</code> دون تغيير، فتُعيد <code>value</code> فقط، وتبقى الصفة <code>bonus</code> دون استعمال.</p>
<p><b>البند 4.</b> دون <code>override</code> تُخفي العملية <code>Score()</code> في <code>BonusItem</code> عملية الأساس ولا تعيد تعريفها، فيُختار التنفيذ حسب <b>نمط التوجيه</b>. المخرَج الأصلي: <code>4</code> ثم <code>2</code> لأنّ نمط التوجيه <code>x</code> هو <code>BaseItem</code>. أمّا <code>z</code> فنمط توجيهه <code>BonusItem</code> فيُستدعى تنفيذ <code>BonusItem</code> ويُطبع <code>7</code>.</p>
<span class="note">الفرق بين <code>override</code> (اختيار حسب نمط الكائن وقت التشغيل) وإخفاء العملية (اختيار حسب نمط التوجيه وقت الترجمة).</span>`
  },
  {
    id: 'O03', track: 'oop', topic: 'تتبّع تعدّد الأشكال',
    title: 'التحميل الزائد وإعادة التعريف',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 12',
    body: `<p>معطاة الفئتان <code>A</code> و<code>B</code>:</p>
<pre>public class A
{
    public virtual string Name() { return "A"; }
    public string Pick(A x) { return "base"; }
}
public class B : A
{
    public override string Name() { return "B"; }
    public string Pick(B x) { return "derived"; }
}</pre>
<p>وأمامكم قطعة الكود الآتية في العملية <code>Main</code>:</p>
<pre>A p = new B();
B q = new B();
Console.WriteLine(p.Name());
Console.WriteLine(q.Pick(p));
Console.WriteLine(q.Pick(q));</pre>
<ol>
<li>اكتبوا مخرَج قطعة الكود، وفسّروا لكلّ استدعاء أيّ عملية اختيرت ولماذا. <b>(9 درجات)</b></li>
<li>اشرحوا الفرق بين الطريقة التي يُختار بها تنفيذ <code>Name</code> والطريقة التي تُختار بها العملية <code>Pick</code>. <b>(6 درجات)</b></li>
<li>أمامكم خمسة أوامر. عوّضوا كلّ أمر على حدة بعد قطعة الكود أعلاه (لا علاقة بين الأوامر). اكتبوا رقم الأمر واذكروا هل الكود سليم أم غير سليم؛ إذا كان سليمًا اكتبوا المخرَج (إن وُجد)، وإذا كان غير سليم اشرحوا لماذا. <b>(10 درجات)</b>
<pre>1. Console.WriteLine(p.Pick(q));
2. Console.WriteLine(((B)p).Pick(q));
3. B r = p;
4. A s = q; Console.WriteLine(s.Name());
5. Console.WriteLine(((B)p).Pick((A)q));</pre></li>
</ol>`,
    solution: `<p><b>البند 1.</b> المخرَج:</p>
<pre>B
base
derived</pre>
<table class="tr"><tr><th>الاستدعاء</th><th>العملية المختارة</th><th>السبب</th></tr>
<tr><td><code>p.Name()</code></td><td><code>B.Name</code></td><td>عملية <code>virtual</code> مُعاد تعريفها: يُنظر إلى نمط الكائن (<code>B</code>)</td></tr>
<tr><td><code>q.Pick(p)</code></td><td><code>A.Pick(A)</code> (<code>base</code>)</td><td>نمط وسيط الاستدعاء هو <code>A</code> (نمط توجيه <code>p</code>)؛ العملية <code>Pick(B)</code> غير صالحة لأنّ <code>A</code> لا يتحوّل ضمنيًّا إلى <code>B</code></td></tr>
<tr><td><code>q.Pick(q)</code></td><td><code>B.Pick(B)</code> (<code>derived</code>)</td><td>نمط الوسيط <code>B</code>؛ العمليّتان صالحتان وتُختار الأخصّ <code>Pick(B)</code></td></tr></table>
<p><b>البند 2.</b> <code>Name</code> أُعيد تعريفها (<code>override</code>) فيُختار تنفيذها وقت التشغيل حسب نمط الكائن الفعلي. أمّا <code>Pick</code> فعمليّتان مختلفتان في الوسيط (تحميل زائد، <code>overload</code>) ولم تُعرَّفا <code>virtual</code>؛ يختار المترجِم إحداهما وقت الترجمة حسب <b>نمط التوجيه</b> وأنماط الوسائط، دون النظر إلى الكائن الفعلي.</p>
<p><b>البند 3.</b></p>
<table class="tr"><tr><th>الأمر</th><th>الحكم</th><th>المخرَج / السبب</th></tr>
<tr><td>1</td><td>سليم</td><td><code>base</code> (نمط <code>p</code> هو <code>A</code>، ولا توجد في <code>A</code> إلّا <code>Pick(A)</code>)</td></tr>
<tr><td>2</td><td>سليم</td><td><code>derived</code> (بعد التحويل يصبح نمط الاستدعاء <code>B</code> ونمط الوسيط <code>B</code>)</td></tr>
<tr><td>3</td><td>غير سليم</td><td>خطأ ترجمة: لا يوجد تحويل ضمنيّ من <code>A</code> إلى <code>B</code> (يلزم تحويل صريح)</td></tr>
<tr><td>4</td><td>سليم</td><td><code>B</code> (الكائن من نمط <code>B</code> و<code>Name</code> افتراضية)</td></tr>
<tr><td>5</td><td>سليم</td><td><code>base</code> (الوسيط بعد التحويل نمطه <code>A</code>، فتُختار <code>Pick(A)</code>)</td></tr></table>`
  },
  {
    id: 'O04', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'توجيهات وتحويلات',
    source: 'مستوحى من نموذج 899271، صيف 2026 ب، سؤال 12',
    body: `<p>معطاة ثلاث فئات: <code>Dog</code> و<code>Cat</code> وكلتاهما ترث الفئة <code>Animal</code>. العملية العامّة <code>Bark()</code> معرَّفة في الفئة <code>Dog</code> فقط:</p>
<pre>public class Animal { }
public class Dog : Animal
{
    public void Bark() { Console.WriteLine("Woof"); }
}
public class Cat : Animal { }</pre>
<p>وأمامكم في العملية <code>Main</code>:</p>
<pre>Animal a = new Dog();
Animal b = new Cat();
Dog d = new Dog();</pre>
<ol>
<li>عوّضوا كلّ واحد من الأوامر الآتية على حدة بعد هذه الأسطر (لا علاقة بين الأوامر). اكتبوا رقم الأمر واذكروا هل هو سليم، أو يفشل عند الترجمة، أو يُترجَم ويفشل عند التشغيل؛ وإذا كان سليمًا اكتبوا المخرَج (إن وُجد). <b>(12 درجة)</b>
<pre>1. a.Bark();
2. ((Dog)a).Bark();
3. ((Dog)b).Bark();
4. Animal c = d;
5. Cat k = (Cat)a;
6. Dog e = b;</pre></li>
<li>اشرحوا ما هو دور نمط التوجيه ودور نمط الكائن الفعلي في تحديد نتيجة كلّ من الأمرين 1 و3. <b>(6 درجات)</b></li>
<li>اكتبوا تعليمة <code>if</code> تستدعي <code>Bark()</code> للكائن الذي يشير إليه <code>a</code> فقط إذا كان من النمط <code>Dog</code>، بحيث لا يحدث خطأ عند التشغيل لأيّ كائن يشير إليه <code>a</code>. <b>(7 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b></p>
<table class="tr"><tr><th>الأمر</th><th>الحكم</th><th>المخرَج / السبب</th></tr>
<tr><td>1</td><td>فشل ترجمة</td><td>نمط التوجيه <code>Animal</code> لا يحوي العملية <code>Bark</code></td></tr>
<tr><td>2</td><td>سليم</td><td><code>Woof</code> (الكائن فعلًا <code>Dog</code>)</td></tr>
<tr><td>3</td><td>فشل تشغيل</td><td>يُترجَم لكن الكائن من النمط <code>Cat</code>: <code>InvalidCastException</code></td></tr>
<tr><td>4</td><td>سليم</td><td>لا مخرَج؛ تحويل صاعد (<code>Dog</code> إلى <code>Animal</code>) ضمنيّ</td></tr>
<tr><td>5</td><td>فشل تشغيل</td><td>يُترجَم (<code>Cat</code> وارثة <code>Animal</code>) لكن الكائن <code>Dog</code>: <code>InvalidCastException</code></td></tr>
<tr><td>6</td><td>فشل ترجمة</td><td>تحويل هابط (<code>Animal</code> إلى <code>Dog</code>) يتطلّب تحويلًا صريحًا</td></tr></table>
<p><b>البند 2.</b> المترجِم يفحص الأمر حسب <b>نمط التوجيه</b>: في الأمر 1 نمط <code>a</code> هو <code>Animal</code> ولا يحوي <code>Bark</code> فيفشل الترجمة رغم أنّ الكائن <code>Dog</code>. في الأمر 3 يقبل المترجِم التحويل الصريح إلى <code>Dog</code> (لأنّ <code>Dog</code> وارثة <code>Animal</code>)، لكنّ فحص نمط الكائن الفعلي (<code>Cat</code>) يجري وقت التشغيل ويفشل.</p>
<p><b>البند 3.</b></p>
<pre>if (a is Dog)
    ((Dog)a).Bark();</pre>
<p>أو: <code>Dog dd = a as Dog; if (dd != null) dd.Bark();</code></p>
<span class="note">النتيجة <code>false</code> للشرط <code>b is Dog</code> (كائن <code>Cat</code>) فلا يُستدعى شيء.</span>`
  },
  {
    id: 'O05', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'عدّاد مشترك',
    source: 'مستوحى من نموذج 899271، صيف 2025، سؤال 11',
    body: `<p>معطاة الفئتان:</p>
<pre>public class Ticket
{
    public static int Count = 0;
    public Ticket() { Count++; }
}
public class SpecialTicket : Ticket
{
    public SpecialTicket() : base() { Count++; }
}</pre>
<p>وتُنفَّذ في العملية <code>Main</code> التعليمات الآتية بالترتيب:</p>
<pre>Ticket a = new Ticket();
Ticket b = new SpecialTicket();
Ticket c = b;
Console.WriteLine(Ticket.Count);</pre>
<ol>
<li>ارسموا الكائنات والتوجيهات بعد تنفيذ التعليمات الثلاث الأولى، واكتبوا قيمة <code>Count</code> بعد كلّ تعليمة، ثم اكتبوا المخرَج. <b>(8 درجات)</b></li>
<li>كم كائنًا أُنشئ في قطعة الكود؟ هل يغيّر السطر <code>Ticket c = b;</code> قيمة <code>Count</code>؟ علّلوا. <b>(5 درجات)</b></li>
<li>غيّروا الكود (دون تغيير التعليمات في <code>Main</code>) بحيث تكون قيمة <code>Count</code> مساوية لعدد الكائنات التي أُنشئت، بما فيها كائنات الفئة الوارثة. ما المخرَج بعد التغيير؟ <b>(7 درجات)</b></li>
<li>هل التعليمة <code>int k = a.Count;</code> سليمة؟ علّلوا. <b>(5 درجات)</b></li>
</ol>`,
    solution: `<table class="tr"><tr><th>التعليمة</th><th>الكائنات</th><th><code>Count</code></th></tr>
<tr><td><code>Ticket a = new Ticket();</code></td><td><code>a</code> ← كائن <code>Ticket</code></td><td>1</td></tr>
<tr><td><code>Ticket b = new SpecialTicket();</code></td><td><code>b</code> ← كائن <code>SpecialTicket</code></td><td>3</td></tr>
<tr><td><code>Ticket c = b;</code></td><td><code>c</code> و<code>b</code> يشيران إلى الكائن نفسه</td><td>3</td></tr></table>
<p>في الإنشاء الثاني: باني الأساس يزيد <code>Count</code> إلى 2 ثم يزيده باني <code>SpecialTicket</code> إلى 3. المخرَج: <code>3</code>.</p>
<p><b>البند 2.</b> أُنشئ كائنان. السطر <code>Ticket c = b;</code> ينسخ توجيهًا فقط ولا يستدعي أيّ باني، فلا تتغيّر قيمة <code>Count</code>.</p>
<p><b>البند 3.</b> نحذف <code>Count++</code> من باني <code>SpecialTicket</code> (باني الأساس يزيد العدّاد لكلّ كائن):</p>
<pre>public SpecialTicket() : base() { }</pre>
<p>المخرَج بعد التغيير: <code>2</code>.</p>
<p><b>البند 4.</b> غير سليمة: <code>Count</code> صفة <code>static</code> تنتمي إلى الفئة، ولا يمكن الوصول إليها بواسطة كائن (خطأ ترجمة)؛ يجب الكتابة <code>Ticket.Count</code>.</p>`
  },
  {
    id: 'O06', track: 'oop', topic: 'التوريث والتصميم',
    title: 'مكتبة وسائط',
    source: 'مستوحى من نموذج 899271، صيف 2026 ب، سؤال 11',
    body: `<p>في مكتبة وسائط، لكلّ مادة (<code>Media</code>) رمز (نصّ) وسعر (عدد صحيح موجب). الكتاب (<code>Book</code>) مادة وله عدد صفحات (عدد صحيح)، والتسجيل (<code>Recording</code>) مادة وله طول بالثواني (عدد صحيح). افترضوا أنّ عمليّتي <code>GetCode()</code> و<code>GetPrice()</code> موجودتان في الفئة <code>Media</code>.</p>
<p>الفئة <code>Library</code> تحوي الصفتين <code>private Media[] items</code> و<code>private int count</code>. العدد <code>count</code> هو عدد المواد الموجودة، وهي تشغل الخانات <code>0 ... count-1</code> دون <code>null</code>. لا حاجة لكتابة العملية البنائية للفئة <code>Library</code>.</p>
<ol>
<li>ارسموا مخطَّطًا هرميًّا يصف العلاقة بين <code>Media</code> و<code>Book</code> و<code>Recording</code> و<code>Library</code> (أشيروا إلى التوريث بسهم وإلى الاحتواء). اكتبوا عناوين الفئات <code>Media</code> و<code>Book</code> و<code>Recording</code> وصفاتها وعملياتها البنائية دون تكرار الصفات المشتركة. <b>(8 درجات)</b></li>
<li>اكتبوا داخل الفئة <code>Library</code> العملية <code>public double AverageBookPrice()</code> التي تعيد متوسّط أسعار الكتب فقط الموجودة في المكتبة، وتعيد <code>0.0</code> إذا لم يوجد كتاب. يجوز في هذا البند استعمال <code>is</code> والتحويل الصريح. <b>(8 درجات)</b></li>
<li>اكتبوا العملية الافتراضية <code>Describe()</code> في <code>Media</code> (تعيد الرمز والسعر) وأعيدوا تعريفها في كلّ فئة وارثة لتضيف الصفة الخاصّة بها، ثم اكتبوا داخل <code>Library</code> العملية <code>public void PrintAll()</code> التي تطبع وصف كلّ المواد بواسطة <code>Describe()</code> دون <code>is</code> ودون تحويل نمط. <b>(9 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b> <code>Book</code> و<code>Recording</code> ترثان <code>Media</code>؛ <code>Library</code> تحتوي مصفوفة توجيهات إلى <code>Media</code> (احتواء).</p>
<pre>public class Media
{
    private string code;
    private int price;
    public Media(string code, int price)
    {
        this.code = code;
        this.price = price;
    }
    public string GetCode() { return code; }
    public int GetPrice() { return price; }
    public virtual string Describe()
    {
        return code + " price=" + price;
    }
}
public class Book : Media
{
    private int pages;
    public Book(string code, int price, int pages) : base(code, price)
    {
        this.pages = pages;
    }
    public override string Describe()
    {
        return base.Describe() + " pages=" + pages;
    }
}
public class Recording : Media
{
    private int seconds;
    public Recording(string code, int price, int seconds) : base(code, price)
    {
        this.seconds = seconds;
    }
    public override string Describe()
    {
        return base.Describe() + " seconds=" + seconds;
    }
}</pre>
<p><b>البند 2.</b></p>
<pre>public double AverageBookPrice()
{
    int sum = 0, n = 0;
    for (int i = 0; i &lt; count; i++)
        if (items[i] is Book)
        {
            sum = sum + items[i].GetPrice();
            n++;
        }
    if (n == 0)
        return 0.0;
    return (double)sum / n;
}</pre>
<p><b>البند 3.</b></p>
<pre>public void PrintAll()
{
    for (int i = 0; i &lt; count; i++)
        Console.WriteLine(items[i].Describe());
}</pre>
<span class="note">اختبار: كتاب بسعر 40، تسجيل بسعر 25، كتاب بسعر 51 ← المتوسّط <code>45.5</code>؛ مكتبة بلا كتب ← <code>0</code>. التحويل إلى <code>(double)</code> قبل القسمة ضروريّ وإلّا كانت القسمة صحيحة. الحلقة تمرّ حتى <code>count</code> وليس <code>items.Length</code>.</span>`
  },
  {
    id: 'O07', track: 'oop', topic: 'التوريث والتصميم',
    title: 'مواعيد وخدمات',
    source: 'مستوحى من نموذج 899271، صيف 2025 ب، سؤال 11',
    body: `<p>تدير شركة خدمات حجوزات. معطاة الفئة <code>Date</code> (تاريخ: يوم وشهر وسنة) وعمليتها البنائية <code>public Date(int day, int month, int year)</code>، ولا حاجة لتطبيقها.</p>
<p>لكلّ خدمة (<code>Service</code>) اسم (نصّ) وسعر أساسيّ (عدد صحيح موجب). الخدمة المنزليّة (<code>HomeService</code>) هي خدمة ولها مسافة بالكيلومترات (عدد صحيح)، والخدمة عن بُعد (<code>RemoteService</code>) هي خدمة ولها مدّة بالدقائق (عدد صحيح). الحجز (<code>Booking</code>) له تاريخ (<code>Date</code>) ومصفوفة خدمات <code>Service[]</code> كلّ خاناتها مليئة ولا تحوي <code>null</code>. افترضوا أنّ <code>GetBasePrice()</code> موجودة في <code>Service</code>.</p>
<ol>
<li>ارسموا مخطَّطًا هرميًّا يصف العلاقة بين الفئات (أشيروا إلى التوريث بسهم وإلى الاحتواء بإشارة مختلفة). اكتبوا عناوين الفئات <code>Service</code> و<code>HomeService</code> و<code>RemoteService</code> و<code>Booking</code> وصفاتها وعملياتها البنائية (العملية البنائية للحجز تستقبل تاريخًا ومصفوفة). <b>(8 درجات)</b></li>
<li>اكتبوا العملية الافتراضية <code>public virtual int Price()</code> التي تعيد سعر الخدمة: في <code>Service</code> هو السعر الأساسيّ، وفي الخدمة المنزليّة السعر الأساسيّ مضافًا إليه 2 لكلّ كيلومتر، وفي الخدمة عن بُعد السعر الأساسيّ مضافًا إليه 1 لكلّ دقيقة. اذكروا في أيّة فئة كتبتم كلّ عملية. <b>(8 درجات)</b></li>
<li>اكتبوا في <code>Booking</code> العملية <code>public int TotalPrice()</code> التي تعيد مجموع أسعار الخدمات في الحجز، دون <code>is</code> ودون تحويل نمط. <b>(9 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b> <code>HomeService</code> و<code>RemoteService</code> ترثان <code>Service</code> (توريث)؛ <code>Booking</code> تحتوي <code>Date</code> ومصفوفة <code>Service</code> (احتواء).</p>
<pre>public class Service
{
    private string name;
    private int basePrice;
    public Service(string name, int basePrice)
    {
        this.name = name;
        this.basePrice = basePrice;
    }
    public int GetBasePrice() { return basePrice; }
    public virtual int Price() { return basePrice; }
}
public class HomeService : Service
{
    private int km;
    public HomeService(string name, int basePrice, int km) : base(name, basePrice)
    {
        this.km = km;
    }
    public override int Price() { return base.Price() + 2 * km; }
}
public class RemoteService : Service
{
    private int minutes;
    public RemoteService(string name, int basePrice, int minutes) : base(name, basePrice)
    {
        this.minutes = minutes;
    }
    public override int Price() { return base.Price() + minutes; }
}
public class Booking
{
    private Date date;
    private Service[] services;
    public Booking(Date date, Service[] services)
    {
        this.date = date;
        this.services = services;
    }
    public int TotalPrice()
    {
        int sum = 0;
        for (int i = 0; i &lt; services.Length; i++)
            sum = sum + services[i].Price();
        return sum;
    }
}</pre>
<p><b>البندان 2 و3.</b> العملية <code>Price()</code> كُتبت في <code>Service</code> (<code>virtual</code>) وأُعيد تعريفها في <code>HomeService</code> و<code>RemoteService</code>؛ <code>TotalPrice()</code> كُتبت في <code>Booking</code>، ويُختار تنفيذ <code>Price()</code> لكلّ حدّ حسب نمطه الفعلي.</p>
<span class="note">اختبار: <code>Service("Check", 50)</code> ← 50، <code>HomeService("Fix", 100, 5)</code> ← 110، <code>RemoteService("Chat", 30, 20)</code> ← 50؛ المجموع <code>210</code>.</span>`
  },
  {
    id: 'O08', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'كائن مشترك في مصفوفة',
    source: 'مستوحى من نموذج 899271، صيف 2024، سؤال 17',
    body: `<p>للفئة <code>Counter</code> الصفة <code>private int n</code>، والعملية البنائية <code>Counter(int n)</code> التي تهيّئ الصفة، والعملية <code>Add(int k)</code> التي تضيف <code>k</code> إلى الصفة، والعملية <code>GetValue()</code> التي تعيد قيمتها. أمامكم قطعة الكود الآتية في العملية <code>Main</code>:</p>
<pre>Counter a = new Counter(3);
Counter b = new Counter(8);
Counter[] arr = { a, b, a };
arr[2].Add(4);
arr[1] = arr[0];
arr[1].Add(2);</pre>
<ol>
<li>ارسموا الكائنات والتوجيهات (<code>a</code> و<code>b</code> وحدود المصفوفة) بعد تنفيذ السطر الرابع (<code>arr[2].Add(4);</code>) وبعد تنفيذ السطر السادس، واكتبوا قيمة كلّ كائن في المرحلتين. <b>(10 درجات)</b></li>
<li>ما قيمة كلّ من <code>arr[0].GetValue()</code> و<code>arr[1].GetValue()</code> و<code>arr[2].GetValue()</code> و<code>b.GetValue()</code> في نهاية قطعة الكود؟ هل بقي الكائن الذي كان <code>arr[1]</code> يشير إليه قبل السطر الخامس مستعملًا (يشير إليه توجيه)؟ علّلوا. <b>(8 درجات)</b></li>
<li>اكتبوا سطرًا يعرّف <code>Counter c</code> يحمل <b>نسخة مستقلّة</b> من قيمة الكائن الذي يشير إليه <code>a</code> بالاستعانة بالعملية البنائية المعطاة. هل يغيّر <code>c.Add(1)</code> قيمة <code>a</code>؟ <b>(7 درجات)</b></li>
</ol>`,
    solution: `<table class="tr"><tr><th>المرحلة</th><th>الكائن (<code>a</code>)</th><th>الكائن (<code>b</code>)</th><th><code>arr[0]</code></th><th><code>arr[1]</code></th><th><code>arr[2]</code></th></tr>
<tr><td>بعد <code>arr[2].Add(4)</code></td><td>7</td><td>8</td><td>← <code>a</code></td><td>← <code>b</code></td><td>← <code>a</code></td></tr>
<tr><td>بعد <code>arr[1].Add(2)</code></td><td>9</td><td>8</td><td>← <code>a</code></td><td>← <code>a</code></td><td>← <code>a</code></td></tr></table>
<p>الحدّان <code>arr[0]</code> و<code>arr[2]</code> (وكذلك <code>a</code>) يشيران إلى الكائن نفسه، لذلك تغيير القيمة بواسطة <code>arr[2]</code> يظهر في <code>arr[0]</code>.</p>
<p><b>البند 2.</b> <code>arr[0].GetValue()</code> = 9، <code>arr[1].GetValue()</code> = 9، <code>arr[2].GetValue()</code> = 9، <code>b.GetValue()</code> = 8. الكائن الذي كان <code>arr[1]</code> يشير إليه (قيمته 8) ما زال يشير إليه التوجيه <code>b</code>، فلم يُهمَل ولم تتغيّر قيمته.</p>
<p><b>البند 3.</b></p>
<pre>Counter c = new Counter(a.GetValue());</pre>
<p>لا، <code>c.Add(1)</code> يغيّر الكائن الجديد فقط (تصبح قيمته 10 وتبقى قيمة <code>a</code> 9)، لأنّ <code>c</code> يشير إلى كائن مستقلّ.</p>
<span class="note">خطأ شائع: كتابة <code>Counter c = a;</code> فهذا ينسخ التوجيه ولا ينشئ كائنًا جديدًا.</span>`
  },
  {
    id: 'O09', track: 'oop', topic: 'الفئات المركّبة',
    title: 'نسخ طلبية',
    source: 'مستوحى من نموذج 899271، صيف 2024، سؤال 16',
    body: `<p>للفئة <code>Address</code> الصفتان <code>private string street</code> و<code>private int number</code>، وعمليتها البنائية <code>Address(string street, int number)</code>، والعمليات <code>GetStreet()</code> و<code>GetNumber()</code> و<code>SetStreet(string s)</code> و<code>SetNumber(int n)</code>. للفئة <code>Order</code> الصفتان <code>private int id</code> و<code>private Address address</code> (ليست <code>null</code> أبدًا)، وعمليتها البنائية <code>Order(int id, Address address)</code> وعمليتا القراءة <code>GetId()</code> و<code>GetAddress()</code>.</p>
<ol>
<li>اكتبوا في <code>Order</code> عملية بنائية ناسخة <code>public Order(Order other)</code> تنشئ طلبية بالقيم نفسها وبعنوان <b>جديد مستقلّ</b> يحمل قيم عنوان <code>other</code>. <b>(8 درجات)</b></li>
<li>كتب طالب العملية البنائية الناسخة بالشكل <code>this.id = other.id; this.address = other.address;</code>. ماذا يحدث؟ ارسموا الكائنات الناتجة. <b>(7 درجات)</b></li>
<li>اكتبوا تسلسل تعليمات في <code>Main</code> ينشئ طلبية <code>o1</code> ثم ينسخها إلى <code>o2</code> ويغيّر الشارع عبر <code>o2</code>، وفيه تعليمات طباعة تبيّن الفرق بين العملية الناسخة الصحيحة والعملية التي كتبها الطالب؛ اكتبوا المخرَج في الحالتين. <b>(10 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b></p>
<pre>public Order(Order other)
{
    this.id = other.id;
    this.address = new Address(other.address.GetStreet(),
                               other.address.GetNumber());
}</pre>
<p><b>البند 2.</b> تتشارك الطلبيّتان الكائن <code>Address</code> نفسه: <code>o1.address</code> و<code>o2.address</code> توجيهان إلى كائن واحد (نسخ سطحيّ). أيّ تغيير في العنوان بواسطة إحدى الطلبيّتين يظهر في الأخرى.</p>
<p><b>البند 3.</b></p>
<pre>Order o1 = new Order(1, new Address("Herzl", 5));
Order o2 = new Order(o1);
o2.GetAddress().SetStreet("Weizmann");
Console.WriteLine(o1.GetAddress().GetStreet() + " " +
                  o2.GetAddress().GetStreet());</pre>
<p>مع العملية الصحيحة: <code>Herzl Weizmann</code> (العنوانان كائنان مختلفان). مع عملية الطالب (<code>this.address = other.address</code>): <code>Weizmann Weizmann</code> (كائن واحد مشترك).</p>
<span class="note">العدد <code>number</code> ونصّ الشارع قيمتان تُنسخان مع الإنشاء؛ المهمّ نسخ <b>الكائن</b> <code>Address</code> نفسه.</span>`
  },
  {
    id: 'O10', track: 'oop', topic: 'الفئات المركّبة',
    title: 'أجور وسائل الدفع',
    source: 'مستوحى من نموذج 899381، صيف 2023، سؤال 13',
    body: `<p>في نظام دفع، عرّفوا الواجهة (<code>interface</code>) <code>IPayment</code> التي تتضمّن العملية <code>double Amount()</code>. الدفع النقديّ (<code>CashPayment</code>) له مبلغ ويعيد المبلغ كما هو. الدفع بالتطبيق (<code>AppPayment</code>) له مبلغ ورسم ثابت، ويعيد مجموعهما. جميع القيم أعداد حقيقيّة غير سالبة.</p>
<ol>
<li>اكتبوا الواجهة والفئتين <code>CashPayment</code> و<code>AppPayment</code> اللتين تطبّقان الواجهة، مع الصفات والعمليات البنائية اللازمة. <b>(12 درجة)</b></li>
<li>اكتبوا العملية الخارجية <code>static double Total(IPayment[] pay)</code> التي تعيد مجموع المبالغ لمصفوفة لا تحوي <code>null</code> (قد تكون فارغة)، باستدعاء عمليات الواجهة فقط. <b>(7 درجات)</b></li>
<li>تُضاف إلى النظام وسيلة دفع جديدة (<code>GiftCardPayment</code>). ماذا يجب كتابته لها؟ هل يجب تغيير العملية <code>Total</code>؟ علّلوا. <b>(6 درجات)</b></li>
</ol>`,
    solution: `<pre>public interface IPayment
{
    double Amount();
}
public class CashPayment : IPayment
{
    private double sum;
    public CashPayment(double sum) { this.sum = sum; }
    public double Amount() { return sum; }
}
public class AppPayment : IPayment
{
    private double sum;
    private double fee;
    public AppPayment(double sum, double fee)
    {
        this.sum = sum;
        this.fee = fee;
    }
    public double Amount() { return sum + fee; }
}

static double Total(IPayment[] pay)
{
    double sum = 0;
    for (int i = 0; i &lt; pay.Length; i++)
        sum = sum + pay[i].Amount();
    return sum;
}</pre>
<p><b>البند 3.</b> يجب كتابة فئة <code>GiftCardPayment : IPayment</code> تطبّق العملية <code>Amount()</code> (وإلّا لا تُترجَم: خطأ <code>CS0535</code>). لا حاجة إلى تغيير <code>Total</code> لأنّها تتعامل مع الواجهة وليس مع الفئات المحدّدة؛ يُختار التنفيذ حسب نمط الكائن وقت التشغيل.</p>
<span class="note">اختبار: <code>{ CashPayment(100), AppPayment(50, 2.5), GiftCardPayment(20) }</code> ← <code>172.5</code>؛ المصفوفة الفارغة ← <code>0</code>.</span>`
  },
  {
    id: 'O11', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'بواني الصندوق الملوّن',
    source: 'مستوحى من نموذج 899271، صيف 2026 ب، سؤال 10',
    body: `<p>معطاة الفئة <code>Box</code>:</p>
<pre>public class Box
{
    private int width;
    public Box(int width) { this.width = width; }
    public int GetWidth() { return width; }
    public void SetWidth(int w) { width = w; }
}</pre>
<p>الفئة <code>ColorBox</code> ترث <code>Box</code> وتضيف الصفة <code>private string color</code> والعملية <code>public string GetColor()</code> (تعيد اللون).</p>
<ol>
<li>اكتبوا عنوان الفئة <code>ColorBox</code> وصفتها والعملية البنائية <code>ColorBox(int width, string color)</code> التي تهيّئ الصفة الموروثة بواسطة <code>base</code>. <b>(6 درجات)</b></li>
<li>اكتبوا عملية بنائية ثانية <code>ColorBox(string color)</code> تستعمل العرض 1، بحيث تستدعي العملية البنائية السابقة ولا تكرّر شيفرتها. <b>(6 درجات)</b></li>
<li>تنفَّذ التعليمات الآتية:
<pre>Box[] boxes = new Box[2];
boxes[0] = new Box(4);
boxes[1] = new ColorBox(6, "red");
ColorBox c = new ColorBox("blue");</pre>
اعرضوا الكائنات التي تكوّنت (نمط التوجيه، نمط الكائن وقيم الصفات بما فيها الصفة الموروثة). <b>(7 درجات)</b></li>
<li>هل التعليمة <code>string s = boxes[1].GetColor();</code> سليمة؟ علّلوا. اكتبوا تعليمة سليمة تعيد لون الكائن الذي يشير إليه <code>boxes[1]</code>. <b>(6 درجات)</b></li>
</ol>`,
    solution: `<pre>public class ColorBox : Box
{
    private string color;
    public ColorBox(int width, string color) : base(width)
    {
        this.color = color;
    }
    public ColorBox(string color) : this(1, color) { }
    public string GetColor() { return color; }
}</pre>
<p><b>البند 2.</b> العبارة <code>: this(1, color)</code> تستدعي العملية البنائية الأولى من الفئة نفسها (بدل <code>base</code>)، فتُهيَّأ الصفة الموروثة عبر <code>base(width)</code> هناك.</p>
<p><b>البند 3.</b></p>
<table class="tr"><tr><th>التوجيه</th><th>نمط التوجيه</th><th>نمط الكائن</th><th>الصفات</th></tr>
<tr><td><code>boxes[0]</code></td><td><code>Box</code></td><td><code>Box</code></td><td><code>width = 4</code></td></tr>
<tr><td><code>boxes[1]</code></td><td><code>Box</code></td><td><code>ColorBox</code></td><td><code>width = 6</code>, <code>color = "red"</code></td></tr>
<tr><td><code>c</code></td><td><code>ColorBox</code></td><td><code>ColorBox</code></td><td><code>width = 1</code>, <code>color = "blue"</code></td></tr></table>
<p><b>البند 4.</b> غير سليمة (خطأ ترجمة): نمط التوجيه <code>Box</code> لا يحوي العملية <code>GetColor</code> رغم أنّ الكائن من النمط <code>ColorBox</code>. تعليمة سليمة:</p>
<pre>string s = ((ColorBox)boxes[1]).GetColor();   // "red"</pre>`
  },
  {
    id: 'O12', track: 'oop', topic: 'الفئات المركّبة',
    title: 'جدول مركبات',
    source: 'مستوحى من نموذج 899271، صيف 2024، سؤال 15',
    body: `<p>في شركة نقل، لكلّ مركبة (<code>Vehicle</code>) رقم وسعر يوميّ (عددان صحيحان موجبان)، وللفئة عمليّتا القراءة <code>GetNumber()</code> و<code>GetPrice()</code> وعملية بنائية <code>Vehicle(int number, int dailyPrice)</code>. العملية <code>public virtual int DailyCost()</code> في <code>Vehicle</code> تعيد السعر اليوميّ. الحافلة (<code>Bus</code>) هي مركبة ولها عدد مقاعد (عدد صحيح موجب) وعملية قراءة <code>GetSeats()</code>.</p>
<p>الفئة <code>Company</code> تحوي الصفة <code>private Vehicle[] fleet</code>؛ المصفوفة غير فارغة وجميع خاناتها مليئة ولا تحوي <code>null</code>.</p>
<ol>
<li>اكتبوا عنوان الفئة <code>Bus</code> وصفتها وعمليتها البنائية <code>Bus(int number, int dailyPrice, int seats)</code> التي تستدعي العملية البنائية للأساس. <b>(5 درجات)</b></li>
<li>أعيدوا تعريف <code>DailyCost()</code> في <code>Bus</code> بحيث تعيد السعر اليوميّ مضافًا إليه 5 لكلّ مقعد. <b>(5 درجات)</b></li>
<li>اكتبوا داخل <code>Company</code> العملية <code>public int CountBigBuses(int limit)</code> التي تعيد عدد الحافلات التي عدد مقاعدها أكبر من <code>limit</code>. <b>(8 درجات)</b></li>
<li>اكتبوا داخل <code>Company</code> العملية <code>public int TotalDailyCost()</code> التي تعيد مجموع كلفة اليوم لجميع المركبات بواسطة <code>DailyCost()</code> فقط، دون فحص نمط كلّ مركبة. <b>(7 درجات)</b></li>
</ol>`,
    solution: `<pre>public class Bus : Vehicle
{
    private int seats;
    public Bus(int number, int dailyPrice, int seats) : base(number, dailyPrice)
    {
        this.seats = seats;
    }
    public int GetSeats() { return seats; }
    public override int DailyCost()
    {
        return base.DailyCost() + 5 * seats;
    }
}

// داخل الفئة Company
public int CountBigBuses(int limit)
{
    int n = 0;
    for (int i = 0; i &lt; fleet.Length; i++)
        if (fleet[i] is Bus &amp;&amp; ((Bus)fleet[i]).GetSeats() &gt; limit)
            n++;
    return n;
}
public int TotalDailyCost()
{
    int sum = 0;
    for (int i = 0; i &lt; fleet.Length; i++)
        sum = sum + fleet[i].DailyCost();
    return sum;
}</pre>
<p>في <code>CountBigBuses</code> يلزم فحص النمط (<code>is</code>) والتحويل الصريح لأنّ <code>GetSeats()</code> غير موجودة في <code>Vehicle</code>؛ في <code>TotalDailyCost</code> يكفي الاستدعاء الافتراضيّ.</p>
<span class="note">اختبار: <code>Vehicle(1,200)</code>، <code>Bus(2,300,40)</code>، <code>Bus(3,250,20)</code>، <code>Vehicle(4,180)</code>: <code>CountBigBuses(30)</code> ← 1، <code>CountBigBuses(10)</code> ← 2، <code>CountBigBuses(40)</code> ← 0 (المقارنة «أكبر من» صارمة)؛ <code>TotalDailyCost()</code> = 200 + 500 + 350 + 180 = <code>1230</code>.</span>`
  },
  {
    id: 'O13', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'صفة مُخفاة وعملية افتراضية',
    source: 'مستوحى من نموذج 899381، صيف 2016، سؤال 16',
    body: `<p>معطاة الفئتان:</p>
<pre>public class Parent
{
    public int n = 2;
    public virtual int Get() { return n; }
}
public class Child : Parent
{
    public new int n = 5;
    public override int Get() { return n; }
}</pre>
<p>وأمامكم في العملية <code>Main</code>:</p>
<pre>Parent p = new Child();
Child c = (Child)p;
Console.WriteLine(p.n + " " + c.n + " " + p.Get() + " " + c.Get());
p.n = 9;
Console.WriteLine(p.n + " " + c.n + " " + p.Get() + " " + c.Get());</pre>
<ol>
<li>ارسموا الكائن الذي تكوّن (بما فيه جميع الصفات المحفوظة في ذاكرته) واكتبوا مخرَج السطر الأوّل من الطباعة. فسّروا قيمة كلّ من <code>p.n</code> و<code>c.n</code> و<code>p.Get()</code>. <b>(10 درجات)</b></li>
<li>اكتبوا مخرَج السطر الثاني من الطباعة وعلّلوه. <b>(7 درجات)</b></li>
<li>اشرحوا الفرق بين إخفاء الصفة بالكلمة <code>new</code> وإعادة تعريف عملية افتراضية بالكلمة <code>override</code>: متى يُحدَّد كلّ منهما وعلى ماذا يعتمد؟ <b>(8 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b> الكائن من النمط <code>Child</code> ويحوي <b>صفتين</b> باسم <code>n</code>: <code>Parent.n = 2</code> (الموروثة) و<code>Child.n = 5</code> (المُخفِية).</p>
<p>المخرَج: <code>2 5 5 5</code>.</p>
<table class="tr"><tr><th>التعبير</th><th>القيمة</th><th>التفسير</th></tr>
<tr><td><code>p.n</code></td><td>2</td><td>الوصول إلى الصفة يتحدّد بنمط التوجيه <code>Parent</code></td></tr>
<tr><td><code>c.n</code></td><td>5</td><td>نمط التوجيه <code>Child</code> فيُختار <code>Child.n</code></td></tr>
<tr><td><code>p.Get()</code></td><td>5</td><td>عملية افتراضية: يُنفَّذ <code>Child.Get</code> (نمط الكائن) وهي تقرأ <code>n</code> الخاصّة بـ<code>Child</code></td></tr>
<tr><td><code>c.Get()</code></td><td>5</td><td>كالسابق</td></tr></table>
<p><b>البند 2.</b> المخرَج: <code>9 5 5 5</code>. التعليمة <code>p.n = 9</code> تغيّر <code>Parent.n</code> فقط (نمط التوجيه <code>Parent</code>) فتصبح 9؛ الصفة <code>Child.n</code> تبقى 5، و<code>Get()</code> في <code>Child</code> تعيد <code>Child.n</code> ولذلك تبقى النتيجة 5.</p>
<p><b>البند 3.</b> إخفاء الصفة (<code>new</code>): يُحدَّد وقت الترجمة حسب <b>نمط التوجيه</b>، وتبقى الصفتان معًا في الكائن. إعادة التعريف (<code>override</code>): يُحدَّد وقت التشغيل حسب <b>نمط الكائن الفعلي</b>، وتستبدل العملية الجديدة القديمة لكلّ استدعاء، حتى عبر توجيه من نمط الأساس. لذلك الصفات لا تتصرّف بتعدّد الأشكال، أمّا العمليات <code>virtual</code> فتتصرّف.</p>`
  },
  {
    id: 'O14', track: 'oop', topic: 'التوريث والتصميم',
    title: 'أنواع اشتراك',
    source: 'مستوحى من نموذج 899271، صيف 2024، سؤال 15',
    body: `<p>لكلّ اشتراك عاديّ (<code>Subscription</code>) اسم (نصّ) ومبلغ شهريّ (عدد صحيح موجب). اشتراك الطالب (<code>StudentSub</code>) هو اشتراك وله نسبة تخفيض (عدد صحيح بين 0 و100). اشتراك العائلة (<code>FamilySub</code>) هو اشتراك وله عدد أفراد (عدد صحيح موجب). يجب تمثيل المعطيات المشتركة مرّة واحدة فقط. افترضوا أنّ <code>GetMonthly()</code> موجودة في الفئة <code>Subscription</code>.</p>
<ol>
<li>اكتبوا عناوين الفئات الثلاث وصفاتها وعملياتها البنائية (كلّ عملية بنائية تستقبل جميع قيم كائنها). <b>(8 درجات)</b></li>
<li>اكتبوا العملية الافتراضية <code>public virtual double Payment()</code> التي تعيد المبلغ الذي يدفعه المشترك شهريًّا: في الاشتراك العاديّ المبلغ الشهريّ، وفي اشتراك الطالب المبلغ الشهريّ بعد خصم نسبة التخفيض، وفي اشتراك العائلة المبلغ الشهريّ مضروبًا في عدد الأفراد. اكتبوا العملية في الفئات المناسبة فقط. <b>(8 درجات)</b></li>
<li>اكتبوا العملية <code>static double MaxPayment(Subscription[] arr)</code> التي تعيد أعلى مبلغ يدفعه مشترك في المصفوفة (لا تحوي <code>null</code>). إذا كانت المصفوفة فارغة (طولها 0) تعيد العملية <code>0</code>. لا تستعملوا <code>is</code> ولا <code>as</code>. <b>(9 درجات)</b></li>
</ol>`,
    solution: `<pre>public class Subscription
{
    private string name;
    private int monthly;
    public Subscription(string name, int monthly)
    {
        this.name = name;
        this.monthly = monthly;
    }
    public int GetMonthly() { return monthly; }
    public virtual double Payment() { return monthly; }
}
public class StudentSub : Subscription
{
    private int discount;
    public StudentSub(string name, int monthly, int discount) : base(name, monthly)
    {
        this.discount = discount;
    }
    public override double Payment()
    {
        return GetMonthly() * (100 - discount) / 100.0;
    }
}
public class FamilySub : Subscription
{
    private int members;
    public FamilySub(string name, int monthly, int members) : base(name, monthly)
    {
        this.members = members;
    }
    public override double Payment()
    {
        return base.Payment() * members;
    }
}

static double MaxPayment(Subscription[] arr)
{
    if (arr.Length == 0)
        return 0;
    double max = arr[0].Payment();
    for (int i = 1; i &lt; arr.Length; i++)
        if (arr[i].Payment() &gt; max)
            max = arr[i].Payment();
    return max;
}</pre>
<p>العملية <code>Payment()</code> في <code>Subscription</code> هي الأساس، وأُعيد تعريفها في <code>StudentSub</code> و<code>FamilySub</code> فقط. القسمة على <code>100.0</code> تمنع القسمة الصحيحة.</p>
<span class="note">اختبار: <code>Subscription("A",100)</code> ← 100، <code>StudentSub("B",100,25)</code> ← 75، <code>FamilySub("C",40,3)</code> ← 120؛ <code>MaxPayment</code> ← <code>120</code>. المصفوفة الفارغة ← <code>0</code>. البداية من <code>arr[0]</code> وليس من 0 مناسبة لأنّ كلّ المبالغ غير سالبة، لكنّها أسلم عمومًا.</span>`
  },
  {
    id: 'O15', track: 'oop', topic: 'الفئات المركّبة',
    title: 'فريق وأعضاء',
    source: 'مستوحى من نموذج 899271، صيف 2026، سؤال 10',
    body: `<p>للفئة <code>Member</code> الصفتان <code>private string name</code> و<code>private int points</code> (نقاط غير سالبة)، والعملية البنائية <code>Member(string name, int points)</code>، والعملية الافتراضية <code>public virtual int Points()</code> التي تعيد نقاط العضو. الفئة <code>Leader</code> ترث <code>Member</code> وتضيف مكافأة (عدد صحيح غير سالب)؛ نقاط القائد هي نقاط العضو مضافًا إليها المكافأة.</p>
<p>الفئة <code>Team</code> تحوي <code>private Member[] members</code> و<code>private int count</code>. العدد <code>count</code> هو عدد الأعضاء الموجودين؛ يشغلون الخانات <code>0 ... count-1</code> ولا يحوون <code>null</code>، وبقيّة الخانات <code>null</code>. لا حاجة لكتابة العملية البنائية للفئة <code>Team</code>.</p>
<ol>
<li>اكتبوا عنوان الفئة <code>Leader</code> وصفتها وعمليتها البنائية <code>Leader(string name, int points, int bonus)</code>، وأعيدوا تعريف <code>Points()</code> مستعملين تنفيذ الأساس. <b>(7 درجات)</b></li>
<li>اكتبوا داخل <code>Team</code> العملية <code>public int TotalPoints()</code> التي تعيد مجموع نقاط الأعضاء الموجودين، دون فحص نمط كلّ عضو. <b>(8 درجات)</b></li>
<li>اكتبوا داخل <code>Team</code> العملية <code>public int CountLeaders()</code> التي تعيد عدد القادة بين الأعضاء الموجودين. <b>(6 درجات)</b></li>
<li>لماذا يجب أن تمرّ الحلقتان في البندين السابقين حتى <code>count</code> وليس حتى <code>members.Length</code>؟ ماذا يحدث لو مرّتا حتى <code>members.Length</code> والمصفوفة ليست ممتلئة؟ <b>(4 درجات)</b></li>
</ol>`,
    solution: `<pre>public class Leader : Member
{
    private int bonus;
    public Leader(string name, int points, int bonus) : base(name, points)
    {
        this.bonus = bonus;
    }
    public override int Points()
    {
        return base.Points() + bonus;
    }
}

// داخل الفئة Team
public int TotalPoints()
{
    int sum = 0;
    for (int i = 0; i &lt; count; i++)
        sum = sum + members[i].Points();
    return sum;
}
public int CountLeaders()
{
    int n = 0;
    for (int i = 0; i &lt; count; i++)
        if (members[i] is Leader)
            n++;
    return n;
}</pre>
<p><b>البند 4.</b> الخانات من <code>count</code> فصاعدًا تحوي <code>null</code>. استدعاء <code>members[i].Points()</code> على <code>null</code> يسبّب خطأ تشغيل (<code>NullReferenceException</code>)، والفحص <code>null is Leader</code> يعطي <code>false</code> فقط.</p>
<span class="note">اختبار: <code>Member("Dana",10)</code>، <code>Leader("Omar",20,5)</code>، <code>Member("Lina",0)</code>، <code>Leader("Sami",7,0)</code> ← <code>TotalPoints()</code> = 10 + 25 + 0 + 7 = <code>42</code>، <code>CountLeaders()</code> = <code>2</code>. فريق فارغ ← 0 و0. قائد بمكافأة 0 ما زال قائدًا.</span>`
  },
  {
    id: 'O16', track: 'oop', topic: 'التوريث والتصميم',
    title: 'تذاكر وتخفيضات',
    source: 'مستوحى من نموذج 899381، صيف 2022، سؤال 16',
    body: `<p>في مسرح، لكلّ تذكرة (<code>Ticket</code>) اسم عرض (نصّ) وسعر (عدد صحيح موجب). تذكرة الأطفال (<code>ChildTicket</code>) هي تذكرة ثمنها <b>نصف</b> السعر. التذكرة المميّزة (<code>VipTicket</code>) هي تذكرة ولها رسم خدمة (عدد صحيح غير سالب) يُضاف إلى السعر. افترضوا أنّ <code>GetPrice()</code> موجودة في <code>Ticket</code>.</p>
<ol>
<li>اكتبوا عناوين الفئات الثلاث وصفاتها وعملياتها البنائية دون تكرار المعطيات المشتركة، وارسموا المخطَّط الهرميّ. <b>(6 درجات)</b></li>
<li>اكتبوا العملية الافتراضية <code>public virtual double FinalPrice()</code> التي تعيد السعر الذي يدفعه الزبون: في <code>Ticket</code> هو السعر، وفي <code>ChildTicket</code> نصفه، وفي <code>VipTicket</code> السعر مضافًا إليه رسم الخدمة. أضيفوا العملية في الفئات المناسبة فقط. <b>(8 درجات)</b></li>
<li>اكتبوا العملية <code>static double SumFinal(Ticket[] arr)</code> التي تعيد مجموع الأسعار النهائية لمصفوفة لا تحوي <code>null</code>، دون <code>is</code> ودون تحويل نمط. <b>(5 درجات)</b></li>
<li>اكتبوا العملية <code>static int CountAbove(Ticket[] arr, double limit)</code> التي تعيد عدد التذاكر التي سعرها النهائيّ أكبر من <code>limit</code> (أكبر تمامًا)، بالشروط نفسها. <b>(6 درجات)</b></li>
</ol>`,
    solution: `<p>المخطَّط: <code>ChildTicket</code> و<code>VipTicket</code> ترثان <code>Ticket</code>.</p>
<pre>public class Ticket
{
    private string show;
    private int price;
    public Ticket(string show, int price)
    {
        this.show = show;
        this.price = price;
    }
    public int GetPrice() { return price; }
    public virtual double FinalPrice() { return price; }
}
public class ChildTicket : Ticket
{
    public ChildTicket(string show, int price) : base(show, price) { }
    public override double FinalPrice() { return GetPrice() / 2.0; }
}
public class VipTicket : Ticket
{
    private int serviceFee;
    public VipTicket(string show, int price, int serviceFee) : base(show, price)
    {
        this.serviceFee = serviceFee;
    }
    public override double FinalPrice()
    {
        return base.FinalPrice() + serviceFee;
    }
}

static double SumFinal(Ticket[] arr)
{
    double sum = 0;
    for (int i = 0; i &lt; arr.Length; i++)
        sum = sum + arr[i].FinalPrice();
    return sum;
}
static int CountAbove(Ticket[] arr, double limit)
{
    int n = 0;
    for (int i = 0; i &lt; arr.Length; i++)
        if (arr[i].FinalPrice() &gt; limit)
            n++;
    return n;
}</pre>
<p>القسمة على <code>2.0</code> تمنع القسمة الصحيحة (فالسعر 75 يعطي 37.5).</p>
<span class="note">اختبار: <code>Ticket("Opera",80)</code> ← 80، <code>ChildTicket("Opera",75)</code> ← 37.5، <code>VipTicket("Opera",80,30)</code> ← 110، <code>ChildTicket("Circus",40)</code> ← 20؛ <code>SumFinal</code> = <code>247.5</code>؛ <code>CountAbove(arr, 50)</code> = 2، <code>CountAbove(arr, 110)</code> = 0 (110 ليست أكبر من 110)؛ مصفوفة فارغة ← 0.</span>`
  },
  {
    id: 'O17', track: 'oop', topic: 'التوريث والتصميم',
    title: 'شروط التخزين',
    source: 'مستوحى من نموذج 899381، صيف 2020 ب، سؤال 16',
    body: `<p>في مخزن، لكلّ صنف (<code>Item</code>) اسم (نصّ) وكمية (عدد صحيح) وحدّ أدنى للكمية (عدد صحيح غير سالب). العملية البنائية <code>Item(string name, int quantity, int min)</code> وعمليّتا القراءة <code>GetQuantity()</code> و<code>GetMin()</code> موجودة ولا حاجة لتطبيقها. الصنف المبرَّد (<code>ColdItem</code>) هو صنف وله حدّ حرارة أدنى <code>minTemp</code> وحدّ حرارة أعلى <code>maxTemp</code> (عددان حقيقيّان، الأدنى لا يتجاوز الأعلى).</p>
<ol>
<li>اكتبوا في الفئة <code>Item</code> العملية <code>public bool IsLow()</code> التي تعيد <code>true</code> إذا كانت الكمية أقلّ من الحدّ الأدنى. <b>(4 درجات)</b></li>
<li>اكتبوا عنوان الفئة <code>ColdItem</code> وصفتيها وعمليتها البنائية التي تستقبل جميع القيم. <b>(6 درجات)</b></li>
<li>اكتبوا العملية الافتراضية <code>public virtual bool CanStore(double temperature)</code> التي تعيد <code>true</code> إذا كان يمكن تخزين الصنف في درجة الحرارة المعطاة: الصنف العاديّ يقبل كلّ درجة حرارة، والصنف المبرَّد يقبل الدرجات الواقعة في المجال بين <code>minTemp</code> و<code>maxTemp</code> شاملةً الحدّين. اكتبوها في الفئات المناسبة فقط. <b>(8 درجات)</b></li>
<li>اكتبوا العملية <code>static int CountRejecting(Item[] arr, double temperature)</code> التي تعيد عدد الأصناف في المصفوفة (لا تحوي <code>null</code>) التي <b>لا</b> يمكن تخزينها في درجة الحرارة المعطاة، دون <code>is</code> ودون تحويل نمط. <b>(7 درجات)</b></li>
</ol>`,
    solution: `<pre>// داخل الفئة Item
public bool IsLow()
{
    return GetQuantity() &lt; GetMin();
}
public virtual bool CanStore(double temperature)
{
    return true;
}

public class ColdItem : Item
{
    private double minTemp;
    private double maxTemp;
    public ColdItem(string name, int quantity, int min, double minTemp, double maxTemp)
        : base(name, quantity, min)
    {
        this.minTemp = minTemp;
        this.maxTemp = maxTemp;
    }
    public override bool CanStore(double temperature)
    {
        return temperature &gt;= minTemp &amp;&amp; temperature &lt;= maxTemp;
    }
}

static int CountRejecting(Item[] arr, double temperature)
{
    int n = 0;
    for (int i = 0; i &lt; arr.Length; i++)
        if (!arr[i].CanStore(temperature))
            n++;
    return n;
}</pre>
<span class="note">اختبار: <code>Item("Rice",3,5)</code> (منخفض: 3 &lt; 5)، <code>ColdItem("Milk",10,4,1,6)</code>، <code>ColdItem("Ice",2,2,-20,-10)</code> (غير منخفض: 2 &lt; 2 خاطئ). <code>CountRejecting</code> عند <code>4</code> ← 1 (الجليد)، عند <code>-10</code> ← 1 (الحليب؛ الحدّ -10 مقبول)، عند <code>6</code> ← 1، عند <code>25</code> ← 2.</span>`
  },
  {
    id: 'O18', track: 'oop', topic: 'الفئات المركّبة',
    title: 'أنشطة مركز رياضي',
    source: 'مستوحى من نموذج 899271، صيف 2026، سؤال 10',
    body: `<p>في مركز رياضيّ، لكلّ نشاط (<code>Activity</code>) اسم (نصّ). النشاط الخارجيّ (<code>Outdoor</code>) هو نشاط وله صفة بولياني <code>needsField</code> تبيّن إن كان يحتاج إلى ملعب، والنشاط الداخليّ (<code>Indoor</code>) هو نشاط وله رقم قاعة (عدد صحيح). لكلّ مشارك (<code>Participant</code>) اسم (نصّ) ونشاط ليس <code>null</code>. افترضوا أنّ العمليات <code>GetActivity()</code> في <code>Participant</code> و<code>GetNeedsField()</code> في <code>Outdoor</code> موجودة.</p>
<p>الفئة <code>Center</code> تحوي <code>private Participant[] people</code> و<code>private int count</code> (عدد المشاركين الموجودين، يشغلون الخانات <code>0 ... count-1</code>). لا حاجة لكتابة العملية البنائية للفئة <code>Center</code>.</p>
<ol>
<li>ارسموا مخطَّطًا هرميًّا يصف العلاقة بين الفئات (توريث بسهم، واحتواء بإشارة مختلفة)، واكتبوا عناوين الفئات <code>Activity</code> و<code>Outdoor</code> و<code>Indoor</code> و<code>Participant</code> وصفاتها وعملياتها البنائية. <b>(9 درجات)</b></li>
<li>اكتبوا داخل <code>Center</code> العملية <code>public int CountFieldUsers()</code> التي تعيد عدد المشاركين في أنشطة خارجيّة تحتاج إلى ملعب. <b>(8 درجات)</b></li>
<li>اكتبوا داخل <code>Center</code> العملية <code>public bool Add(Participant p)</code> التي تضيف المشارك في أوّل خانة غير مستعملة وتعيد <code>true</code>؛ وإذا كانت المصفوفة ممتلئة تعيد <code>false</code> دون تغيير أيّ صفة في الفئة. <b>(8 درجات)</b></li>
</ol>`,
    solution: `<p><b>البند 1.</b> <code>Outdoor</code> و<code>Indoor</code> ترثان <code>Activity</code>؛ <code>Participant</code> تحتوي <code>Activity</code>؛ <code>Center</code> تحتوي مصفوفة <code>Participant</code>.</p>
<pre>public class Activity
{
    private string name;
    public Activity(string name) { this.name = name; }
}
public class Outdoor : Activity
{
    private bool needsField;
    public Outdoor(string name, bool needsField) : base(name)
    {
        this.needsField = needsField;
    }
    public bool GetNeedsField() { return needsField; }
}
public class Indoor : Activity
{
    private int hall;
    public Indoor(string name, int hall) : base(name)
    {
        this.hall = hall;
    }
}
public class Participant
{
    private string name;
    private Activity activity;
    public Participant(string name, Activity activity)
    {
        this.name = name;
        this.activity = activity;
    }
    public Activity GetActivity() { return activity; }
}

// داخل الفئة Center
public int CountFieldUsers()
{
    int n = 0;
    for (int i = 0; i &lt; count; i++)
    {
        Activity a = people[i].GetActivity();
        if (a is Outdoor &amp;&amp; ((Outdoor)a).GetNeedsField())
            n++;
    }
    return n;
}
public bool Add(Participant p)
{
    if (count == people.Length)
        return false;
    people[count] = p;
    count++;
    return true;
}</pre>
<span class="note">فحص <code>a is Outdoor</code> يسبق قراءة <code>GetNeedsField()</code> (الشرط <code>&amp;&amp;</code> قصير الدائرة)، فلا يحدث خطأ تحويل للأنشطة الداخليّة. اختبار: مركز بثلاث خانات، إضافة 3 مشاركين ← <code>true</code> ثلاث مرّات، الرابع ← <code>false</code>؛ مع نشاطين خارجيّين يحتاجان ملعبًا ونشاط داخليّ ← <code>CountFieldUsers()</code> = 2.</span>`
  },
  {
    id: 'O19', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'علاقات الأنماط',
    source: 'مستوحى من نموذج 899381، صيف 2017، سؤال 16',
    body: `<p>معطاة الفئات: <code>Tablet</code> و<code>Laptop</code>، وكلتاهما ترث الفئة <code>Computer</code>. العملية <code>Touch()</code> معرَّفة في <code>Tablet</code> فقط، والعملية <code>Open()</code> معرَّفة في <code>Laptop</code> فقط (كلّ منهما عامّة وتطبع كلمة). لكلّ فئة عملية بنائية عامّة دون وسائط. في العملية <code>Main</code>:</p>
<pre>Computer c1 = new Tablet();
Computer c2 = new Laptop();
Tablet t = new Tablet();</pre>
<ol>
<li>عوّضوا كلّ أمر من الأوامر الآتية على حدة بعد الأسطر الثلاثة (لا علاقة بين الأوامر). اكتبوا رقم الأمر واذكروا هل هو سليم، أو يفشل عند الترجمة، أو يُترجَم ويفشل عند التشغيل. <b>(12 درجة)</b>
<pre>1. Computer x = t;
2. Tablet y = c1;
3. Tablet z = (Tablet)c2;
4. Laptop l = (Laptop)t;
5. ((Tablet)c1).Touch();
6. c1.Touch();</pre></li>
<li>اكتبوا تعليمة <code>if</code> تستدعي <code>Touch()</code> للكائن الذي يشير إليه <code>c2</code> فقط إذا كان من النمط <code>Tablet</code>. ما قيمة التعبير <code>c2 is Tablet</code> هنا؟ <b>(6 درجات)</b></li>
<li>اشرحوا لماذا يرفض المترجِم الأمر 4، بينما يقبل المترجِم الأمر 3 ويفشل التشغيل. <b>(7 درجات)</b></li>
</ol>`,
    solution: `<table class="tr"><tr><th>الأمر</th><th>الحكم</th><th>السبب</th></tr>
<tr><td>1</td><td>سليم</td><td>تحويل صاعد من <code>Tablet</code> إلى <code>Computer</code> (ضمنيّ)</td></tr>
<tr><td>2</td><td>فشل ترجمة</td><td>تحويل هابط يتطلّب تحويلًا صريحًا <code>(Tablet)</code></td></tr>
<tr><td>3</td><td>يُترجَم، فشل تشغيل</td><td>الكائن من النمط <code>Laptop</code> لا يمكن تحويله إلى <code>Tablet</code>: <code>InvalidCastException</code></td></tr>
<tr><td>4</td><td>فشل ترجمة</td><td>لا علاقة توريث بين <code>Tablet</code> و<code>Laptop</code> (فئتان شقيقتان)</td></tr>
<tr><td>5</td><td>سليم</td><td>يُطبع ما تطبعه <code>Touch()</code> (الكائن فعلًا <code>Tablet</code>)</td></tr>
<tr><td>6</td><td>فشل ترجمة</td><td>نمط التوجيه <code>Computer</code> لا يحوي <code>Touch</code></td></tr></table>
<p><b>البند 2.</b></p>
<pre>if (c2 is Tablet)
    ((Tablet)c2).Touch();</pre>
<p>قيمة <code>c2 is Tablet</code> هي <code>false</code> (الكائن من النمط <code>Laptop</code>)، فلا يُستدعى شيء.</p>
<p><b>البند 3.</b> المترجِم لا يرى إلّا <b>أنماط التوجيه</b>: التحويل بين <code>Tablet</code> و<code>Laptop</code> مستحيل دائمًا لأنّه لا توجد علاقة توريث بينهما (الأمر 4). أمّا التحويل من <code>Computer</code> إلى <code>Tablet</code> فممكن من حيث المبدأ (لأنّ <code>Tablet</code> وارثة <code>Computer</code>)، فيقبله المترجِم؛ ويُفحص نمط الكائن الفعلي فقط وقت التشغيل، ولأنّه <code>Laptop</code> يفشل التحويل (الأمر 3).</p>`
  },
  {
    id: 'O20', track: 'oop', topic: 'التتبّع والتحويل',
    title: 'عدّادات البواني',
    source: 'مستوحى من نموذج 899271، صيف 2025 ب، سؤال 12',
    body: `<p>للفئة <code>Document</code> الصفة <code>private static int docCount</code> قيمتها الابتدائية 0، وتزداد بواحد في كلّ تنفيذ للعملية البنائية، والعملية <code>public static int GetDocCount()</code> تعيد قيمتها. الفئة <code>SignedDocument</code> ترث <code>Document</code>، ولها الصفة <code>private static int signedCount</code> قيمتها الابتدائية 0 وتزداد بواحد في كلّ تنفيذ لعمليتها البنائية، والعملية <code>public static int GetSignedCount()</code>؛ عمليتها البنائية تستدعي العملية البنائية للأساس.</p>
<ol>
<li>اكتبوا الفئتين <code>Document</code> و<code>SignedDocument</code>. <b>(8 درجات)</b></li>
<li>تنفَّذ في <code>Main</code> التعليمات: إنشاء كائنين من <code>Document</code> وثلاثة كائنات من <code>SignedDocument</code>. ما قيمة <code>Document.GetDocCount()</code> وقيمة <code>SignedDocument.GetSignedCount()</code> بعد ذلك؟ علّلوا. <b>(7 درجات)</b></li>
<li>تُنفَّذ بعد ذلك التعليمة <code>Document d3 = s1;</code> (<code>s1</code> أحد كائنات <code>SignedDocument</code>). هل تتغيّر قيمتا العدّادين؟ علّلوا. <b>(4 درجات)</b></li>
<li>اشرحوا لماذا لا يكون لكلّ كائن عدّاد مستقلّ، وكيف تُقرأ صفة <code>static</code> من خارج الفئة. <b>(6 درجات)</b></li>
</ol>`,
    solution: `<pre>public class Document
{
    private static int docCount = 0;
    public Document() { docCount++; }
    public static int GetDocCount() { return docCount; }
}
public class SignedDocument : Document
{
    private static int signedCount = 0;
    public SignedDocument() : base() { signedCount++; }
    public static int GetSignedCount() { return signedCount; }
}</pre>
<p><b>البند 2.</b> <code>GetDocCount()</code> = <code>5</code> و<code>GetSignedCount()</code> = <code>3</code>. كلّ إنشاء لكائن <code>SignedDocument</code> ينفّذ أوّلًا العملية البنائية للأساس (فيزداد <code>docCount</code>) ثمّ عمليّته البنائية (فيزداد <code>signedCount</code>)؛ لذلك <code>docCount</code> = 2 + 3 = 5 و<code>signedCount</code> = 3.</p>
<p><b>البند 3.</b> لا تتغيّر القيمتان (5 و3): التعليمة <code>Document d3 = s1;</code> تنسخ توجيهًا ولا تنشئ كائنًا ولا تستدعي عملية بنائية.</p>
<p><b>البند 4.</b> الصفة <code>static</code> تنتمي إلى الفئة وتوجد منها نسخة واحدة مشتركة بين جميع كائناتها (وكائنات الفئات الوارثة تزيدها عبر باني الأساس)، وليست جزءًا من ذاكرة كلّ كائن. تُقرأ من خارج الفئة بواسطة اسم الفئة وعملية <code>static</code>: <code>Document.GetDocCount()</code>؛ الوصول بواسطة كائن غير مسموح.</p>`
  }
];
