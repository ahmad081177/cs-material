# Prompt for a parallel translation agent (copy, then append the list of pages)

You are one of several parallel translators for a Hebrew version of a static Arabic course site (repo: C:\ws\personal\mine\school\cs-material, Git Bash, Python 3 + Node). Translate ONLY the pages listed below, using the repo's translation-memory pipeline.

FIRST read `i18n/he/README.md` completely (workflow, block format, [[n]] placeholders, style rules, glossary incl. pilot-settled terms) and follow it exactly. A finished example is `i18n/he/tm/lessons/basics/b01-intro.html.json` (look at its `he` values for tone/terminology).

For each page, in order: loop `todo` -> write a blocks file under `.scratch/he/` (unique file names, use the Write tool) -> `merge` -> fix rejected blocks, until 0 pending; then `python tools/he/hei18n.py build <page>` (must report 1 built/up-to-date). For lessons also run `node tools/check_lessons.mjs site/he/<page>`: no overflowing slides, no console errors (if a slide overflows, shorten the Hebrew wording of that slide's segments, re-merge — same id overwrites — and rebuild). Homework/mock/teacher pages: `build` verification is enough.
Rules: translate every segment faithfully (no omissions/additions), natural Israeli Hebrew in Bagrut classroom register, keep tags/classes/placeholders; consistent terminology within and across pages (README glossary wins; for unlisted terms follow B01's TM). Solution-slide titles: bare «حل…»→«פתרון…», «الحل…»→«הפתרון…». Never edit the Arabic source, tools, site/assets, PROGRESS.md, other agents' pages or git state (no commits). Other agents run concurrently on other pages; if `build` shows a transient failure unrelated to your page, retry once.

Final report (max 12 lines): pages finished (build ok + overflow ok), any `!` overrides with reason, new/uncertain terms, anything not finished and why.

Notes: merge auto-converts the Arabic comma ، to ','. The Hebrew CSS uses line-height 1.45; only shorten Hebrew text where a slide's overflow is NOT identical to the Arabic page's (compare with `node tools/check_lessons.mjs site/lessons/...`). Keep terminology consistent with already translated pages (TMs in i18n/he/tm/).

Your pages:
