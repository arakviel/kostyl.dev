// Service worker: працює окремо від сторінки і прокидається на події

self.addEventListener('install', () => self.skipWaiting());          // лише для розробки
self.addEventListener('activate', event => event.waitUntil(clients.claim()));

// Прийшов push: браузер міг не мати жодної відкритої вкладки сайту
self.addEventListener('push', event => {
    const data = event.data?.json() ?? { title: 'Нотифікація', body: '', url: '/' };

    // waitUntil не дає браузеру зупинити worker до завершення Promise
    event.waitUntil(
        self.registration.showNotification(data.title, {
            body: data.body,
            icon: '/icon-192.png',
            tag: `notification-${data.id}`,   // однаковий tag замінює сповіщення
            data: { url: data.url }
        })
    );
});

self.addEventListener('notificationclick', event => {
    event.notification.close();
    const url = new URL(event.notification.data?.url ?? '/', self.location.origin).href;

    event.waitUntil((async () => {
        const windows = await clients.matchAll({ type: 'window' });
        const opened = windows.find(client => client.url === url);
        return opened ? opened.focus() : clients.openWindow(url);
    })());
});
