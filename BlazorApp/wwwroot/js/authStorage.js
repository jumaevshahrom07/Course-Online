// ============================================================
// AUTH STORAGE — persists the logged-in session in a cookie.
// ============================================================
// BlazorAuthState lives in server memory, scoped to one circuit. Blazor
// Web's "enhanced navigation" (NavigationManager.NavigateTo from an
// InteractiveServer component) does its own server round-trip in a fresh
// request scope, separate from the live circuit's scope — so the moment
// login redirects to the dashboard via enhanced nav, the freshly-set
// in-memory AuthState is invisible to that request and it bounces back
// to /login. A cookie (unlike localStorage) rides along automatically
// with that round-trip, so MainLayout can rehydrate AuthState from it
// synchronously via the HttpContext cascading parameter.
window.ocAuth = {
  save(data) {
    const json = encodeURIComponent(JSON.stringify(data));
    document.cookie = `oc_auth=${json}; path=/; max-age=2592000; samesite=lax`;
  },
  clear() {
    document.cookie = 'oc_auth=; path=/; max-age=0; samesite=lax';
  }
};
