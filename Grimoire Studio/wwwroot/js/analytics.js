// Cloudflare Web Analytics: page views without cookies, also the app's own navigation (spa). Local builds are not
// counted. The token names the site in Cloudflare; it is public (it ends up in the page anyway).
export function start(token) {
    const local = ['localhost', '127.0.0.1', '[::1]'].includes(location.hostname);
    if (!token || local || document.querySelector('script[data-cf-beacon]')) {
        return;
    }

    const script = document.createElement('script');
    script.defer = true;
    script.src = 'https://static.cloudflareinsights.com/beacon.min.js';
    script.setAttribute('data-cf-beacon', JSON.stringify({ token, spa: true }));
    document.head.appendChild(script);
}
