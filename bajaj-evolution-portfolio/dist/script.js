/* Keep this file beginner friendly: select an element, listen for an event,
   then change its text, class, or attribute. No framework is needed. */

// 1. Open and close the navigation on a phone.
const menuButton = document.querySelector('.menu-toggle');
const navigation = document.querySelector('#nav-links');
menuButton.addEventListener('click', () => {
  const isOpen = navigation.classList.toggle('open');
  menuButton.setAttribute('aria-expanded', String(isOpen));
});
navigation.querySelectorAll('a').forEach((link) => {
  link.addEventListener('click', () => {
    navigation.classList.remove('open');
    menuButton.setAttribute('aria-expanded', 'false');
  });
});

// 2. Show cards whose data-category matches the selected filter.
const filterButtons = document.querySelectorAll('[data-filter]');
const products = document.querySelectorAll('.product-item');
filterButtons.forEach((button) => {
  button.addEventListener('click', () => {
    filterButtons.forEach((item) => {
      item.classList.remove('active');
      item.setAttribute('aria-pressed', 'false');
    });
    button.classList.add('active');
    button.setAttribute('aria-pressed', 'true');
    products.forEach((product) => {
      product.hidden = button.dataset.filter !== 'all' && product.dataset.category !== button.dataset.filter;
    });
  });
});

// 3. An object stores the timeline content. Keeping data separate makes editing easier.
const milestones = {
  '1987': { label: 'WHERE IT ALL BEGAN', title: 'A first step. A world of potential.', text: 'Incorporated on 25 March 1987 as Bajaj Auto Finance Private Limited, the business began with vehicle finance — helping people take their next step.' },
  '1998': { label: 'A REGULATED FOUNDATION', title: 'Building on a stronger foundation.', text: 'Bajaj Auto Finance was registered as a Non-Banking Financial Company with the Reserve Bank of India with effect from 5 March 1998, as recorded in the 2012 regulatory filing linked below.' },
  '2010': { label: 'AN IDENTITY THAT LOOKS AHEAD', title: 'A new name for a broader ambition.', text: 'On 6 September 2010, the company changed its name to Bajaj Finance Limited, reflecting its diversification beyond vehicle finance.' },
  'today': { label: 'AN EXPANDING FINANCIAL STORY', title: 'More ways to meet everyday ambitions.', text: 'The journey now includes consumer lending, personal finance and deposits, with digital channels connecting customers to services. Explore the official website for the latest portfolio.' }
};
document.querySelectorAll('[data-year]').forEach((button) => {
  button.addEventListener('click', () => {
    const selected = milestones[button.dataset.year];
    document.querySelector('#milestone-year').textContent = button.dataset.year === 'today' ? 'Today' : button.dataset.year;
    document.querySelector('#milestone-label').textContent = selected.label;
    document.querySelector('#milestone-title').textContent = selected.title;
    document.querySelector('#milestone-text').textContent = selected.text;
    document.querySelectorAll('[data-year]').forEach((item) => {
      const isSelected = item === button;
      item.classList.toggle('active', isSelected);
      item.setAttribute('aria-pressed', String(isSelected));
    });
  });
});

// 4. The native dialog already handles Escape and keyboard focus.
const learningDialog = document.querySelector('#learning-dialog');
document.querySelector('#notes-open').addEventListener('click', () => learningDialog.showModal());
document.querySelector('.dialog-close').addEventListener('click', () => learningDialog.close());
learningDialog.addEventListener('click', (event) => {
  if (event.target === learningDialog) {
    const box = learningDialog.getBoundingClientRect();
    if (event.clientX < box.left || event.clientX > box.right || event.clientY < box.top || event.clientY > box.bottom) learningDialog.close();
  }
});
