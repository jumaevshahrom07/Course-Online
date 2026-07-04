// ════════════════════════════════════════════════════════
// Простая клиентская мультиязычность (RU / EN / TJ)
// Подключается ОДИН раз в _AdminLayout.cshtml
// Использование в разметке:
//   <span data-i18n="nav.dashboard">Dashboard</span>
//   <input data-i18n-placeholder="topbar.search" placeholder="Search..." />
// ════════════════════════════════════════════════════════
(function (window) {
  const dict = {
    ru: {
      "brand.sub": "Платформа онлайн-курсов",
      "nav.overview": "Обзор",
      "nav.dashboard": "Дашборд",
      "nav.management": "Управление",
      "nav.users": "Пользователи",
      "nav.courses": "Курсы",
      "nav.enrollments": "Записи",
      "nav.reviews": "Отзывы",
      "nav.system": "Система",
      "nav.settings": "Настройки",
      "topbar.search": "Поиск страниц, курсов...",
      "topbar.role.admin": "Администратор",
      "notif.title": "Уведомления",
      "notif.markAllRead": "Прочитать все",
      "notif.empty": "Новых уведомлений нет",
      "search.noResults": "Ничего не найдено",
      "search.pages": "Страницы",
      "toast.jsError": "Произошла ошибка на странице",
      "toast.networkError": "Ошибка сети. Попробуйте снова.",
      "dash.title": "Дашборд",
      "dash.subtitle": "Сводка по платформе",
      "dash.totalCourses": "Всего курсов",
      "dash.totalStudents": "Всего студентов",
      "dash.totalInstructors": "Всего инструкторов",
      "dash.totalEnrollments": "Записей на курсы",
      "dash.totalRevenue": "Доход",
      "dash.totalReviews": "Отзывов"
    },
    en: {
      "brand.sub": "Online Courses Platform",
      "nav.overview": "Overview",
      "nav.dashboard": "Dashboard",
      "nav.management": "Management",
      "nav.users": "Users",
      "nav.courses": "Courses",
      "nav.enrollments": "Enrollments",
      "nav.reviews": "Reviews",
      "nav.system": "System",
      "nav.settings": "Settings",
      "topbar.search": "Search pages, courses...",
      "topbar.role.admin": "Administrator",
      "notif.title": "Notifications",
      "notif.markAllRead": "Mark all read",
      "notif.empty": "No new notifications",
      "search.noResults": "No results found",
      "search.pages": "Pages",
      "toast.jsError": "Something went wrong on this page",
      "toast.networkError": "Network error. Please try again.",
      "dash.title": "Dashboard",
      "dash.subtitle": "Platform overview",
      "dash.totalCourses": "Total Courses",
      "dash.totalStudents": "Total Students",
      "dash.totalInstructors": "Total Instructors",
      "dash.totalEnrollments": "Enrollments",
      "dash.totalRevenue": "Revenue",
      "dash.totalReviews": "Reviews"
    },
    tj: {
      "brand.sub": "Платформаи курсҳои онлайн",
      "nav.overview": "Дидгоҳ",
      "nav.dashboard": "Дашборд",
      "nav.management": "Идоракунӣ",
      "nav.users": "Корбарон",
      "nav.courses": "Курсҳо",
      "nav.enrollments": "Бақайдгирӣ",
      "nav.reviews": "Шарҳҳо",
      "nav.system": "Система",
      "nav.settings": "Танзимот",
      "topbar.search": "Ҷустуҷӯи саҳифаҳо, курсҳо...",
      "topbar.role.admin": "Маъмур",
      "notif.title": "Огоҳиномаҳо",
      "notif.markAllRead": "Ҳама хонда шуд",
      "notif.empty": "Огоҳиномаи нав нест",
      "search.noResults": "Чизе ёфт нашуд",
      "search.pages": "Саҳифаҳо",
      "toast.jsError": "Дар саҳифа хатогӣ рух дод",
      "toast.networkError": "Хатои шабака. Дубора кӯшиш кунед.",
      "dash.title": "Дашборд",
      "dash.subtitle": "Дидгоҳи платформа",
      "dash.totalCourses": "Ҳамагӣ курсҳо",
      "dash.totalStudents": "Ҳамагӣ донишҷӯён",
      "dash.totalInstructors": "Ҳамагӣ омӯзгорон",
      "dash.totalEnrollments": "Бақайдгириҳо",
      "dash.totalRevenue": "Даромад",
      "dash.totalReviews": "Шарҳҳо"
    }
  };

  function t(key, lang) {
    const l = lang || localStorage.getItem("lang") || "ru";
    return (dict[l] && dict[l][key]) || (dict.ru[key]) || key;
  }

  function applyLanguage(lang) {
    document.querySelectorAll("[data-i18n]").forEach((el) => {
      el.textContent = t(el.getAttribute("data-i18n"), lang);
    });
    document.querySelectorAll("[data-i18n-placeholder]").forEach((el) => {
      el.setAttribute("placeholder", t(el.getAttribute("data-i18n-placeholder"), lang));
    });
    document.documentElement.setAttribute("lang", lang === "tj" ? "tg" : lang);
  }

  window.I18N = { t, applyLanguage, dict };
})(window);
