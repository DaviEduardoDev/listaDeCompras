const CACHE_NAME = 'shopping-list-cache-v2';
const OFFLINE_URL = '/';

self.addEventListener('install', event => {
    event.waitUntil(
        caches.open(CACHE_NAME).then(cache => {
            // Faz o cache da página inicial e ícones para passar na auditoria de PWA do Chrome.
            return cache.addAll([
                OFFLINE_URL,
                'manifest.json',
                'icon-192.png',
                'icon-512.png'
            ]);
        }).then(() => self.skipWaiting())
    );
});

self.addEventListener('activate', event => {
    event.waitUntil(
        caches.keys().then(cacheNames => {
            return Promise.all(
                cacheNames.map(cacheName => {
                    if (cacheName !== CACHE_NAME) {
                        return caches.delete(cacheName);
                    }
                })
            );
        }).then(() => self.clients.claim())
    );
});

self.addEventListener('fetch', event => {
    // Apenas requisições GET
    if (event.request.method !== 'GET') return;

    if (event.request.mode === 'navigate') {
        event.respondWith(
            fetch(event.request).catch(() => {
                // Se offline, retorna a página inicial do cache (que mostrará a UI de Reconexão do Blazor)
                return caches.match(OFFLINE_URL);
            })
        );
    } else {
        event.respondWith(
            caches.match(event.request).then(response => {
                return response || fetch(event.request);
            })
        );
    }
});
