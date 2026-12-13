// AI chat: sends the question to the server with fetch and shows the JSON answer
const aiDrawer = document.getElementById('ai-drawer');
const aiScrim = document.getElementById('ai-scrim');
const aiChat = document.getElementById('ai-chat');
const aiForm = document.getElementById('ai-form');
const aiInput = document.getElementById('ai-input');

function setAi(open) {
    if (open) setCart(false); // only one drawer at a time (setCart is in site.js)
    aiDrawer.classList.toggle('open', open);
    aiScrim.hidden = !open;
}

document.getElementById('ai-open').addEventListener('click', () => setAi(true));
document.getElementById('ai-close').addEventListener('click', () => setAi(false));
aiScrim.addEventListener('click', () => setAi(false));

// textContent (not innerHTML) so typed text is never run as HTML
function add(parent, tag, className, text) {
    const element = document.createElement(tag);
    if (className) element.className = className;
    if (text !== undefined) element.textContent = text;
    parent.appendChild(element);
    return element;
}

async function ask(question) {
    add(aiChat, 'div', 'message user', question);

    const typing = add(aiChat, 'div', 'message typing');
    for (let i = 0; i < 3; i++) add(typing, 'i');

    try {
        const response = await fetch('/Ai/Ask', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': aiForm.querySelector('[name="__RequestVerificationToken"]').value
            },
            body: JSON.stringify({ question })
        });
        const data = await response.json();
        typing.remove();
        show(data, !response.ok);
    } catch {
        typing.remove();
        show({ message: 'The AI service is unavailable. You can keep shopping.' }, true);
    }
    aiChat.scrollTop = aiChat.scrollHeight;
}

function show(data, isError) {
    const box = add(aiChat, 'div', isError ? 'message error-message' : 'message');
    add(box, 'p', '', data.message);

    (data.products || []).forEach(p => {
        const card = add(box, 'a', 'ai-product');
        card.href = '/Products/Details/' + p.id;
        add(card, 'img').src = p.imageUrl;
        const info = add(card, 'div');
        add(info, 'strong', '', p.name);
        add(info, 'span', '', `$${p.price.toFixed(2)} · ${p.stock} in stock`);
        add(info, 'small', '', p.specifications);
    });

    if (data.comparison) {
        box.classList.add('compare');
        const head = add(box, 'div', 'compare-head');
        data.comparison.names.forEach(name => add(head, 'span', '', name));
        data.comparison.rows.forEach(row => {
            const line = add(box, 'div');
            add(line, 'b', '', row.label);
            add(line, 'span', '', row.a);
            add(line, 'span', '', row.b);
        });
    }
}

aiForm.addEventListener('submit', event => {
    event.preventDefault();
    const question = aiInput.value.trim();
    if (!question) return;
    aiInput.value = '';
    ask(question);
});

document.querySelectorAll('.suggestions button').forEach(button =>
    button.addEventListener('click', () => ask(button.dataset.question)));