// Visit statistics. Local builds (localhost) are never counted.
const local = ['localhost', '127.0.0.1', '[::1]'].includes(location.hostname);

// Cloudflare Web Analytics: page views without cookies, also the app's own navigation (spa). Ad blockers often stop
// it; the site's own counter (hit) is what the admin panel shows. The token names the site in Cloudflare and is public.
export function start(token) {
    if (!token || local || document.querySelector('script[data-cf-beacon]')) {
        return;
    }

    const script = document.createElement('script');
    script.defer = true;
    script.src = 'https://static.cloudflareinsights.com/beacon.min.js';
    script.setAttribute('data-cf-beacon', JSON.stringify({ token, spa: true }));
    document.head.appendChild(script);
}

// The site's own counter: one page view to the site's own API (/api/hit), nothing about the visitor. The first page in
// a browser tab starts a visit; sessionStorage only remembers that here and is never sent.
export function hit(path) {
    if (local || !navigator.sendBeacon) {
        return;
    }

    let visit = false;
    try {
        visit = !sessionStorage.getItem('grimoire-studio.visit');
        sessionStorage.setItem('grimoire-studio.visit', '1');
    } catch {
        // Storage refused (private mode): every page counts as a view only.
    }

    navigator.sendBeacon('api/hit', JSON.stringify({ path, visit }));
}
