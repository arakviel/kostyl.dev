const USER_ID = 1;
const status = document.querySelector('#status');
const enable = document.querySelector('#enable');
const disable = document.querySelector('#disable');

async function refresh() {
    if (!('serviceWorker' in navigator) || !('PushManager' in window)) {
        status.textContent = 'Браузер не підтримує Web Push';
        return;
    }

    const registration = await navigator.serviceWorker.register('/sw.js');
    const subscription = await registration.pushManager.getSubscription();

    status.textContent = Notification.permission === 'denied'
        ? 'Сповіщення заблоковані в налаштуваннях браузера'
        : subscription ? 'Push увімкнено' : 'Push вимкнено';
    enable.disabled = !!subscription || Notification.permission === 'denied';
    disable.disabled = !subscription;

    const shown = await registration.getNotifications();
    document.querySelector('#shown').replaceChildren(...shown.map(n => {
        const item = document.createElement('li');
        item.textContent = `${n.title}: ${n.body}`;
        return item;
    }));
}

// Дозвіл запитується лише у відповідь на клік
enable.addEventListener('click', async () => {
    if (await Notification.requestPermission() !== 'granted') return refresh();

    const { publicKey } = await (await fetch('/push/public-key')).json();
    const registration = await navigator.serviceWorker.ready;

    const subscription = await registration.pushManager.subscribe({
        userVisibleOnly: true,            // кожен push покаже сповіщення
        applicationServerKey: publicKey   // підписка прив'язана до нашого сервера
    });

    const { endpoint, keys } = subscription.toJSON();
    await fetch('/push/subscriptions', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ userId: USER_ID, endpoint, p256dh: keys.p256dh, auth: keys.auth })
    });

    await refresh();
});

disable.addEventListener('click', async () => {
    const registration = await navigator.serviceWorker.ready;
    const subscription = await registration.pushManager.getSubscription();
    if (!subscription) return refresh();

    await fetch('/push/subscriptions', {
        method: 'DELETE',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ endpoint: subscription.endpoint })
    });
    await subscription.unsubscribe();
    await refresh();
});

refresh();
setInterval(refresh, 2000);
