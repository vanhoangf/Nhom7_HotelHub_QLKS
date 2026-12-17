document.addEventListener('click', e => {
  const btn = e.target.closest('[data-confirm]');
  if (btn && !confirm(btn.dataset.confirm || 'Bạn chắc chắn?')) e.preventDefault();
});
