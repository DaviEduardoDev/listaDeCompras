// O Blazor Server requer conexão ativa, então este Service Worker serve apenas para
// satisfazer o requisito mínimo do Chrome/Android para habilitar o prompt de "Adicionar à Tela Inicial".

self.addEventListener('install', event => {
    console.log('Service worker installed.');
    self.skipWaiting();
});

self.addEventListener('activate', event => {
    console.log('Service worker activated.');
});

// Intercepta fetches mas sempre vai para a rede.
// Sem cache offline, pois o SignalR precisa de conexão viva.
self.addEventListener('fetch', event => {
    event.respondWith(fetch(event.request));
});
