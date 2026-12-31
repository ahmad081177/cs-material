(function () {
  'use strict';

  var TRACKS = {
    basics: 'أساسيات علوم الحاسوب',
    ds: 'مبانِ المعطيات',
    oop: 'البرمجة الموجّهة كائنات'
  };
  var questions = Array.isArray(window.BAGRUT_QUESTIONS) ? window.BAGRUT_QUESTIONS : [];
  var list = document.getElementById('questions');
  var trackFilter = document.getElementById('track-filter');
  var topicFilter = document.getElementById('topic-filter');
  var searchFilter = document.getElementById('search-filter');
  var count = document.getElementById('question-count');
  var trackCounts = document.getElementById('track-counts');
  var clearFilters = document.getElementById('clear-filters');
  var printButton = document.getElementById('print-bank');

  function text(value) {
    return value == null ? '' : String(value);
  }

  function normalize(value) {
    var result = text(value).toLocaleLowerCase('ar');
    if (result.normalize) result = result.normalize('NFKD');
    return result.replace(/[\u064B-\u065F\u0670\u06D6-\u06ED]/g, '');
  }

  function bodyText(html) {
    var holder = document.createElement('div');
    holder.innerHTML = html;
    return holder.textContent || holder.innerText || '';
  }

  function questionTopic(question) {
    return text(question.topic).trim();
  }

  function selectedQuestions() {
    var track = trackFilter.value;
    var topic = topicFilter.value;
    var query = normalize(searchFilter.value.trim());
    return questions.filter(function (question) {
      if (track !== 'all' && question.track !== track) return false;
      if (topic !== 'all' && questionTopic(question) !== topic) return false;
      if (!query) return true;
      var haystack = [
        question.id,
        question.title,
        question.topic,
        question.source,
        bodyText(question.body)
      ].map(normalize).join(' ');
      return haystack.indexOf(query) !== -1;
    });
  }

  function refreshTopics() {
    var previous = topicFilter.value;
    var track = trackFilter.value;
    var topics = [];
    questions.forEach(function (question) {
      var topic = questionTopic(question);
      if (topic && (track === 'all' || question.track === track) && topics.indexOf(topic) === -1) {
        topics.push(topic);
      }
    });
    topics.sort(function (a, b) { return a.localeCompare(b, 'ar'); });

    topicFilter.textContent = '';
    var all = document.createElement('option');
    all.value = 'all';
    all.textContent = 'كل الموضوعات';
    topicFilter.appendChild(all);
    topics.forEach(function (topic) {
      var option = document.createElement('option');
      option.value = topic;
      option.textContent = topic;
      topicFilter.appendChild(option);
    });
    topicFilter.value = topics.indexOf(previous) !== -1 ? previous : 'all';
  }

  function makeBadge(value) {
    var badge = document.createElement('span');
    badge.className = 'question-badge';
    badge.textContent = value;
    return badge;
  }

  function makeQuestion(question, index) {
    var article = document.createElement('article');
    article.className = 'question-card';
    article.id = 'question-' + text(question.id || index + 1).replace(/[^A-Za-z0-9_-]/g, '-');

    var header = document.createElement('header');
    header.className = 'question-card__header';
    var headingBox = document.createElement('div');
    var heading = document.createElement('h2');
    heading.id = article.id + '-title';
    heading.textContent = text(question.title);
    var meta = document.createElement('div');
    meta.className = 'question-card__meta';
    meta.appendChild(makeBadge(TRACKS[question.track] || text(question.track)));
    if (questionTopic(question)) meta.appendChild(makeBadge(questionTopic(question)));
    headingBox.appendChild(heading);
    headingBox.appendChild(meta);

    var id = document.createElement('span');
    id.className = 'question-card__id';
    id.textContent = text(question.id);
    id.title = 'معرّف السؤال';
    header.appendChild(headingBox);
    header.appendChild(id);
    article.setAttribute('aria-labelledby', heading.id);
    article.appendChild(header);

    var body = document.createElement('div');
    body.className = 'question-body';
    body.innerHTML = text(question.body);
    article.appendChild(body);

    if (text(question.solution).trim()) {
      var solution = document.createElement('details');
      solution.className = 'sol';
      var summary = document.createElement('summary');
      var btn = document.createElement('span');
      btn.className = 'btn';
      btn.textContent = 'إظهار الحل';
      summary.appendChild(btn);
      solution.appendChild(summary);
      var solBody = document.createElement('div');
      solBody.className = 'sol-body';
      solBody.innerHTML = text(question.solution);
      solution.appendChild(solBody);
      article.appendChild(solution);
    }

    var source = document.createElement('p');
    source.className = 'question-source';
    if (text(question.source).trim()) {
      source.textContent = 'مصدر الإلهام: ' + text(question.source).trim() + '. هذا توثيق للمصدر العام للفكرة، وليس سؤالًا رسميًا أو نسخة مطابقـة.';
    } else {
      source.textContent = 'سؤال أصلي مستقل، وليست له نسبة إلى امتحان بعينه.';
    }
    article.appendChild(source);
    return article;
  }

  function render() {
    var filtered = selectedQuestions();
    list.textContent = '';
    if (!questions.length) {
      var unavailable = document.createElement('p');
      unavailable.className = 'practice-state';
      unavailable.textContent = 'تعذّر تحميل بنك الأسئلة. تأكّد من وجود ملف questions.js ثم أعد فتح الصفحة.';
      list.appendChild(unavailable);
    } else if (!filtered.length) {
      var empty = document.createElement('p');
      empty.className = 'practice-state';
      empty.textContent = 'لا توجد أسئلة تطابق المرشّحات الحالية.';
      list.appendChild(empty);
    } else {
      var fragment = document.createDocumentFragment();
      filtered.forEach(function (question, index) {
        fragment.appendChild(makeQuestion(question, index));
      });
      list.appendChild(fragment);
    }

    count.textContent = 'يُعرض ' + filtered.length + ' من أصل ' + questions.length + ' سؤالًا';
    list.setAttribute('aria-busy', 'false');
  }

  function renderTrackCounts() {
    var totals = { basics: 0, ds: 0, oop: 0 };
    questions.forEach(function (question) {
      if (Object.prototype.hasOwnProperty.call(totals, question.track)) totals[question.track] += 1;
    });
    trackCounts.textContent = Object.keys(TRACKS).map(function (track) {
      return TRACKS[track] + ': ' + totals[track];
    }).join(' · ');
  }

  function updateUrl() {
    if (!window.history || !window.history.replaceState) return;
    var url = new URL(window.location.href);
    if (trackFilter.value === 'all') url.searchParams.delete('track');
    else url.searchParams.set('track', trackFilter.value);
    window.history.replaceState(null, '', url);
  }

  var requestedTrack = new URLSearchParams(window.location.search).get('track');
  trackFilter.value = Object.prototype.hasOwnProperty.call(TRACKS, requestedTrack) ? requestedTrack : 'all';
  refreshTopics();
  renderTrackCounts();
  render();

  trackFilter.addEventListener('change', function () {
    refreshTopics();
    updateUrl();
    render();
  });
  topicFilter.addEventListener('change', render);
  searchFilter.addEventListener('input', render);
  clearFilters.addEventListener('click', function () {
    trackFilter.value = 'all';
    topicFilter.value = 'all';
    searchFilter.value = '';
    refreshTopics();
    updateUrl();
    render();
    trackFilter.focus();
  });
  printButton.addEventListener('click', function () { window.print(); });
})();
