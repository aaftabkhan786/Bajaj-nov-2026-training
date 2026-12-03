# Bajaj — A legacy in motion

An independent learning portfolio built with HTML, CSS, JavaScript and Bootstrap 5. It is not an official Bajaj website and does not accept financial applications.

## Open the project

Open `dist/index.html` in a modern browser. No installation or build is needed. An internet connection loads Bootstrap and Google Fonts; the custom CSS and JavaScript are local. For an offline presentation, download those external stylesheets and font assets and update the links in the HTML.

## Files

- `dist/index.html`: page content, semantic structure, Bootstrap grid and accessible controls.
- `dist/styles.css`: design tokens, responsive layouts, CSS illustrations, hover effects, keyframes and reduced-motion support.
- `dist/script.js`: mobile menu, product filters, milestone updates and learning dialog.

## Explain it to your trainer

1. Start with the HTML: `header`, `nav`, `main`, `section`, `article` and `footer` describe each part of the page. The viewport meta tag allows a responsive mobile layout.
2. Explain Bootstrap: `container` centres the content, `row` creates a grid, `col-md-4` gives each product one-third of the row on medium screens, and `col-lg-6` divides the desktop hero into two halves. Below those breakpoints the columns stack. Bootstrap JavaScript is unnecessary because the interactions use our own code.
3. Explain CSS: variables in `:root` make colours reusable. Flexbox and Grid align elements. Gradients and pseudo-elements draw the staircase and product illustrations. `transform` changes position and angle; `@keyframes` animates the hero. Media queries adjust smaller screens and respect reduced motion.
4. Explain JavaScript with the filter example: `querySelectorAll` finds buttons, `addEventListener` waits for clicks, `dataset` reads a category, and `hidden` shows or hides cards. `classList` updates the selected button's design; `aria-pressed` communicates its state to assistive technology.
5. Explain the timeline: one object contains the milestones. Clicking a year selects that entry and assigns its text using `textContent`. This separates content from repeated event handling.
6. Demonstrate: resize the browser, filter Borrow and Save & grow, select all milestone years, open Behind the build, close with Escape, and navigate using Tab.

## Customise

Edit the vision paragraph to introduce yourself. Change colours in `:root`. Edit cards in HTML; add a `data-category` that matches a filter. To add a milestone, add a `data-year` button and a matching entry in the `milestones` object.

## Content sources

- Bajaj Finance history: https://www.aboutbajajfinserv.com/finance-about-us
- Historical company filing (1998 registration): https://www.sebi.gov.in/sebi_data/attachdocs/1346904141214.pdf
- Group founder: https://www.bajajgroup.company/blog/2026/11/04/remembering-jamnalal-bajaj-the-man-behind-100-years-of-the-bajaj-group/
- Foundation: https://www.bajajgroup.company/core-companies/jamnalal-bajaj-foundation/
- Product pages are linked on each card. The selection is illustrative, not a ranking. No live rates, statistics or approval guarantees are included.

Jamnalal Bajaj is identified as the Bajaj Group founder; he is not presented as the founder of Bajaj Finance. The legacy artwork uses original interpretive copy, explicitly not a historical quotation.
