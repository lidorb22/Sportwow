// Opens and closes the cart drawer (replaces the "drawer" state in App.tsx)
const drawer = document.getElementById('cart-drawer');
const scrim = document.getElementById('cart-scrim');

function setCart(open) {
    drawer.classList.toggle('open', open);
    scrim.hidden = !open;
}

document.getElementById('cart-button').addEventListener('click', () => setCart(true));
document.getElementById('cart-close').addEventListener('click', () => setCart(false));
scrim.addEventListener('click', () => setCart(false));

// Keep the scroll position after a cart form reloads the page
document.querySelectorAll('form[action^="/Cart"]').forEach(form =>
    form.addEventListener('submit', () => sessionStorage.setItem('scroll', window.scrollY)));

const saved = sessionStorage.getItem('scroll');
if (saved !== null) {
    sessionStorage.removeItem('scroll');
    window.scrollTo({ top: Number(saved), behavior: 'instant' });
}