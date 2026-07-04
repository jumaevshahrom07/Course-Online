/* ============================================================
   ONLINE COURSES ADMIN — SITE.JS  v2
   ============================================================ */

/* ── i18n строки интерфейса (топбар, футер, уведомления) ── */
const I18N_UI = {
  ru: {
    search_placeholder: 'Поиск…',
    notif_title:   'Уведомления',
    notif_clear:   'Очистить все',
    notif_empty:   'Нет новых уведомлений',
    footer_status: 'Система активна',
    footer_copy:   '© 2025 Online Courses',
    toast_theme_light: 'Включена светлая тема',
    toast_theme_dark:  'Включена тёмная тема',
    logout: 'Выйти',
  },
  en: {
    search_placeholder: 'Search…',
    notif_title:   'Notifications',
    notif_clear:   'Clear all',
    notif_empty:   'No new notifications',
    footer_status: 'System online',
    footer_copy:   '© 2025 Online Courses',
    toast_theme_light: 'Light theme enabled',
    toast_theme_dark:  'Dark theme enabled',
    logout: 'Logout',
  },
  tj: {
    search_placeholder: 'Ҷустуҷӯ…',
    notif_title:   'Огоҳиномаҳо',
    notif_clear:   'Ҳамаро тоза кун',
    notif_empty:   'Огоҳиномаҳои нав нест',
    footer_status: 'Система фаъол аст',
    footer_copy:   '© 2025 Идораи Курсҳои Онлайн',
    toast_theme_light: 'Мавзӯи равшан фаъол аст',
    toast_theme_dark:  'Мавзӯи торик фаъол аст',
    logout: 'Хуруҷ',
  }
};

const LANG_META = {
  ru: { label: 'Русский' },
  en: { label: 'English' },
  tj: { label: 'Тоҷикӣ' },
};

/* ── State ─────────────────────────────────────────────── */
let currentLang  = localStorage.getItem('oc_lang')  || 'ru';
let currentTheme = localStorage.getItem('oc_theme') || 'dark';
let notifications = JSON.parse(localStorage.getItem('oc_notifs') || 'null') || [
  { id:1, type:'success', icon:'bi-check-circle-fill', title:'Новый студент',  msg:'Ivan I. записался на курс Python.',   time:'2 мин назад', unread:true  },
  { id:2, type:'info',    icon:'bi-info-circle-fill',  title:'Новый отзыв',    msg:'Курс "JS Pro" получил 5★.',           time:'14 мин назад', unread:true  },
  { id:3, type:'warning', icon:'bi-exclamation-circle-fill', title:'Курс ожидает', msg:'Курс "Docker" ещё не опубликован.', time:'1 ч назад',  unread:false },
];

/* ── Helpers ─────────────────────────────────────────────── */
const t  = key => (I18N_UI[currentLang] || I18N_UI.ru)[key] || key;
const $  = id  => document.getElementById(id);
const $$ = sel => document.querySelectorAll(sel);

/* ── Progress bar ─────────────────────────────────────────── */
function showProgress(pct) {
  const bar = $('page-progress');
  if (!bar) return;
  bar.style.width = pct + '%';
  if (pct >= 100) setTimeout(() => { bar.style.width = '0%'; }, 400);
}

/* ── Theme ────────────────────────────────────────────────── */
function applyTheme(theme) {
  currentTheme = theme;
  document.documentElement.setAttribute('data-theme', theme);
  document.documentElement.setAttribute('data-bs-theme', theme === 'dark' ? 'dark' : 'light');
  localStorage.setItem('oc_theme', theme);
  const icon = $('themeIcon');
  if (icon) icon.className = theme === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-fill';
}

window.toggleTheme = function () {
  const next = currentTheme === 'dark' ? 'light' : 'dark';
  applyTheme(next);
  showToast('info', t(next === 'dark' ? 'toast_theme_dark' : 'toast_theme_light'));
};

/* ── Language ─────────────────────────────────────────────── */
function applyLang(lang) {
  currentLang = lang;
  localStorage.setItem('oc_lang', lang);
  document.documentElement.setAttribute('lang', lang === 'tj' ? 'tg' : lang);
  renderLangBtn();
  renderLangOptions();
  applyUIStrings();      // обновляем топбар/футер/уведомления
  updateNotifPanel();
  // Переводим весь DOM через i18n.js (для всех языков, включая ru)
  if (typeof window.i18nApply === 'function') {
    window.i18nApply(lang);
  }
}

function renderLangBtn() {
  const btnLbl  = $('langBtnLabel');
  if (btnLbl)  btnLbl.textContent  = currentLang.toUpperCase();
}

function renderLangOptions() {
  const container = $('langOptions');
  if (!container) return;
  // Показываем только те языки, на которые ещё можно переключиться,
  // чтобы текущий язык не отображался одновременно и на кнопке, и в списке.
  container.innerHTML = Object.entries(LANG_META)
    .filter(([code]) => code !== currentLang)
    .map(([code, meta]) => `
      <div class="lang-option" onclick="selectLang('${code}')">
        <span class="lang-option-code">${code.toUpperCase()}</span><span>${meta.label}</span>
      </div>
    `).join('');
}

function applyUIStrings() {
  // Поиск placeholder
  const inp = $('topbarSearch');
  if (inp) inp.placeholder = t('search_placeholder');
  // Футер
  const fs = $('footerStatus');
  if (fs) fs.textContent = t('footer_status');
  const fc = $('footerCopy');
  if (fc) fc.textContent = t('footer_copy');
}

window.selectLang = function (lang) {
  applyLang(lang);
  closeLangDropdown();
};

/* ── Notifications ────────────────────────────────────────── */
function unreadCount() { return notifications.filter(n => n.unread).length; }

function renderNotifBadge() {
  const badge = $('notifBadge');
  if (!badge) return;
  badge.style.display = unreadCount() > 0 ? 'block' : 'none';
}

function updateNotifPanel() {
  const list = $('notifList');
  if (!list) return;
  if (notifications.length === 0) {
    list.innerHTML = `<div class="p-3 text-center" style="color:var(--muted);font-size:.83rem;">${t('notif_empty')}</div>`;
  } else {
    list.innerHTML = notifications.map(n => `
      <div class="notif-item ${n.unread ? 'unread' : ''}" onclick="markRead(${n.id})">
        <div class="notif-icon bg-soft-${n.type}"><i class="bi ${n.icon}"></i></div>
        <div>
          <div class="fw-semibold" style="font-size:.83rem;">${n.title}</div>
          <div class="notif-time">${n.msg}</div>
          <div class="notif-time mt-1">${n.time}</div>
        </div>
      </div>
    `).join('');
  }
  const title = $('notifTitle');
  if (title) title.textContent = t('notif_title');
  const clear = $('notifClear');
  if (clear) clear.textContent = t('notif_clear');
  renderNotifBadge();
}

window.markRead = function (id) {
  notifications = notifications.map(n => n.id === id ? { ...n, unread: false } : n);
  localStorage.setItem('oc_notifs', JSON.stringify(notifications));
  updateNotifPanel();
};

window.clearNotifs = function () {
  notifications = [];
  localStorage.setItem('oc_notifs', JSON.stringify(notifications));
  updateNotifPanel();
};

window.toggleNotifPanel = function () {
  const panel = $('notifPanel');
  if (!panel) return;
  const isOpen = panel.classList.contains('open');
  closeLangDropdown();
  closeUserPanel();
  panel.classList.toggle('open', !isOpen);
  if (!isOpen) {
    notifications = notifications.map(n => ({ ...n, unread: false }));
    localStorage.setItem('oc_notifs', JSON.stringify(notifications));
    renderNotifBadge();
  }
};

/* ── Clock ────────────────────────────────────────────────── */
function updateClock() {
  const cl = $('footerClock');
  const dl = $('footerDate');
  if (!cl) return;
  const now = new Date();
  cl.textContent = [now.getHours(), now.getMinutes(), now.getSeconds()]
    .map(n => String(n).padStart(2, '0')).join(':');
  if (dl) {
    dl.textContent = now.toLocaleDateString(
      currentLang === 'ru' ? 'ru-RU' : currentLang === 'tj' ? 'tg-TJ' : 'en-GB',
      { day: 'numeric', month: 'short', year: 'numeric' }
    );
  }
}

/* ── Toast ────────────────────────────────────────────────── */
const TOAST_ICONS = { success:'bi-check-circle-fill', error:'bi-x-circle-fill',
                      warning:'bi-exclamation-circle-fill', info:'bi-info-circle-fill' };
const TOAST_TITLES = { ru:{success:'Успех',error:'Ошибка',warning:'Внимание',info:'Инфо'},
                       en:{success:'Success',error:'Error',warning:'Warning',info:'Info'},
                       tj:{success:'Муваффақият',error:'Хато',warning:'Огоҳӣ',info:'Маълумот'} };

window.showToast = function (type, message, title) {
  const container = $('toast-container');
  if (!container) return;
  const id = 'toast-' + Date.now();
  const icon = TOAST_ICONS[type] || TOAST_ICONS.info;
  const titles = TOAST_TITLES[currentLang] || TOAST_TITLES.ru;
  const titleText = title || titles[type];
  const el = document.createElement('div');
  el.className = `toast-item toast-${type}`;
  el.id = id;
  el.innerHTML = `
    <i class="bi ${icon} toast-icon"></i>
    <div class="toast-body">
      <div class="toast-title">${titleText}</div>
      <div class="toast-msg">${message}</div>
    </div>
    <button class="toast-close" onclick="dismissToast('${id}')"><i class="bi bi-x-lg"></i></button>
  `;
  container.appendChild(el);
  setTimeout(() => dismissToast(id), 5000);
};

window.dismissToast = function (id) {
  const el = $(id);
  if (!el) return;
  el.classList.add('toast-exit');
  setTimeout(() => el.remove(), 260);
};

/* ── Search focus ─────────────────────────────────────────── */
function focusSearch() {
  const inp = $('topbarSearch');
  if (inp) { inp.focus(); inp.select(); }
}

/* ── Sidebar ──────────────────────────────────────────────── */
function initSidebar() {
  const btn     = $('sidebarToggle');
  const sidebar = $('appSidebar');
  if (!btn || !sidebar) return;

  // На десктопе кнопка сужает сайдбар до иконок, на мобильном — выезжает оверлеем.
  const isMobile = () => window.innerWidth <= 900;

  // Восстанавливаем сохранённое состояние свёрнутости (только для десктопа)
  if (localStorage.getItem('oc_sidebar_collapsed') === 'true' && !isMobile()) {
    sidebar.classList.add('collapsed');
  }

  btn.addEventListener('click', () => {
    if (isMobile()) {
      sidebar.classList.toggle('show');
    } else {
      const collapsed = sidebar.classList.toggle('collapsed');
      localStorage.setItem('oc_sidebar_collapsed', collapsed ? 'true' : 'false');
    }
  });

  document.addEventListener('click', e => {
    if (!isMobile()) return; // на десктопе клик снаружи не должен сворачивать сайдбар
    if (!sidebar.contains(e.target) && !btn.contains(e.target)) {
      sidebar.classList.remove('show');
    }
  });
}

/* ── Dropdowns ────────────────────────────────────────────── */
function closeLangDropdown() {
  const dd = $('langDropdown');
  if (dd) dd.classList.remove('open');
}
function closeNotifPanel() {
  const p = $('notifPanel');
  if (p) p.classList.remove('open');
}
function closeUserPanel() {
  const p = $('userPanel');
  if (p) p.classList.remove('open');
}

window.toggleLangDropdown = function () {
  const dd = $('langDropdown');
  if (!dd) return;
  closeNotifPanel();
  closeUserPanel();
  dd.classList.toggle('open');
};

window.toggleUserPanel = function () {
  const p = $('userPanel');
  if (!p) return;
  closeNotifPanel();
  closeLangDropdown();
  p.classList.toggle('open');
};

document.addEventListener('click', e => {
  const langPicker = document.querySelector('.lang-picker');
  const userPicker = document.querySelector('.user-picker');
  const notifBtn   = $('notifBtn');
  const notifPanel = $('notifPanel');
  if (langPicker && !langPicker.contains(e.target)) closeLangDropdown();
  if (userPicker && !userPicker.contains(e.target)) closeUserPanel();
  if (notifPanel && notifBtn && !notifPanel.contains(e.target) && !notifBtn.contains(e.target)) {
    closeNotifPanel();
  }
});

/* ── Keyboard shortcuts ───────────────────────────────────── */
document.addEventListener('keydown', e => {
  if ((e.ctrlKey || e.metaKey) && e.key === '/') { e.preventDefault(); focusSearch(); }
  if ((e.ctrlKey || e.metaKey) && e.shiftKey && e.key === 'D') { e.preventDefault(); window.toggleTheme(); }
  if (e.key === 'Escape') { closeLangDropdown(); closeNotifPanel(); closeUserPanel(); }
});

/* ── Alerts autohide ──────────────────────────────────────── */
function initAlerts() {
  $$('.alert[data-autohide="true"]').forEach(el => {
    setTimeout(() => {
      el.classList.remove('show');
      el.classList.add('fade');
      setTimeout(() => el.remove(), 300);
    }, 4000);
  });
}

/* ── INIT ─────────────────────────────────────────────────── */
document.addEventListener('DOMContentLoaded', () => {
  applyTheme(currentTheme);
  renderLangBtn();
  renderLangOptions();
  applyUIStrings();
  initSidebar();
  initAlerts();
  updateNotifPanel();
  updateClock();
  setInterval(updateClock, 1000);
  showProgress(30);
  setTimeout(() => showProgress(70), 100);
  setTimeout(() => showProgress(100), 400);

  // Toast для TempData алертов
  $$('.alert-success span').forEach(el => showToast('success', el.textContent.trim()));
  $$('.alert-danger span').forEach(el => showToast('error', el.textContent.trim()));

  // Применяем перевод всей страницы для текущего языка (в т.ч. для ru)
  document.documentElement.setAttribute('lang', currentLang === 'tj' ? 'tg' : currentLang);
  if (typeof window.i18nApply === 'function') {
    window.i18nApply(currentLang);
  }
});