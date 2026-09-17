# Resume Template and ATS Policy

## Default template

`jakes-ats-v1` is the only first-release template. It is an MIT-licensed derivative of [Jake's Resume](https://github.com/jakegut/resume), with attribution and the license notice committed with the source.

Do not replace this template with a marketplace theme or a generic visual builder. Its visual standard is concise, editorial, and professional: a strong name header, calm section hierarchy, compact spacing, and simple bullets.

## Parser-safe source rules

- one reading order and one text column for generated content;
- standard text headings: Professional Summary, Technical Skills, Experience, Projects, Education, Certifications;
- no portrait, icon fonts, progress bars, charts, text boxes, sidebars, or generated content tables;
- standard Unicode mapping through `\pdfgentounicode=1`;
- no unescaped candidate text in LaTeX;
- no generated fact unless its claim and at least one evidence record are still verified.

## Release verification

The isolated LaTeX worker must compile a fixture resume and run `pdftotext` against the output before a template change can ship. The extracted text must contain the candidate name, every heading, and every rendered claim line in a stable reading order. The API already stores the expected plain-text projection for this comparison.
