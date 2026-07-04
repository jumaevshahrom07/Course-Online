/* =============================================================
   i18n.js — Полный перевод всех страниц
   Подключить в _Layout.cshtml ПЕРЕД site.js:
   <script src="~/js/i18n.js" asp-append-version="true"></script>
   ============================================================= */

window.OC_TRANSLATIONS = {

  /* ── Sidebar / Topbar ────────────────────────────────── */
  ru: {
    // Sidebar
    'Dashboard':   'Панель',
    'Categories':  'Категории',
    'Courses':     'Курсы',
    'Lessons':     'Уроки',
    'Users':       'Пользователи',
    'Enrollments': 'Записи',
    'Reviews':     'Отзывы',
    'Logout':      'Выйти',
    'Online Courses Admin': 'Онлайн Курсы Админ',

    // Topbar / footer
    'search_placeholder': 'Поиск…',
    'notif_title':   'Уведомления',
    'notif_clear':   'Очистить все',
    'notif_empty':   'Нет новых уведомлений',
    'footer_status': 'Система активна',
    'footer_copy':   '© 2025 Online Courses',
    'toast_theme_light': 'Включена светлая тема',
    'toast_theme_dark':  'Включена тёмная тема',

    // Common buttons
    'Cancel':  'Отмена',
    'Delete':  'Удалить',
    'Edit':    'Редактировать',
    'Save':    'Сохранить',
    'Upload':  'Загрузить',
    'Search':  'Поиск',
    'Filter':  'Фильтр',
    'Reset':   'Сброс',
    'Back':    'Назад',
    'Actions': 'Действия',
    'Details': 'Детали',
    'Create':  'Создать',

    // Common labels
    'Name':        'Название',
    'Description': 'Описание',
    'Title':       'Заголовок',
    'Category':    'Категория',
    'Instructor':  'Инструктор',
    'Price':       'Цена',
    'Level':       'Уровень',
    'Published':   'Опубликован',
    'Draft':       'Черновик',
    'Created':     'Создано',
    'Status':      'Статус',
    'Actions':     'Действия',
    'Course':      'Курс',
    'Student':     'Студент',
    'Rating':      'Рейтинг',
    'Comment':     'Комментарий',
    'Email':       'Email',
    'Role':        'Роль',
    'Roles':       'Роли',
    'Order':       'Порядок',
    'Duration':    'Длительность',
    'Content':     'Содержание',
    'Progress':    'Прогресс',
    'Image':       'Изображение',
    'Revenue':     'Доход',

    // Pages — Categories
    'New Category':      'Новая категория',
    'Search by name...': 'Поиск по названию...',
    'No categories found': 'Категории не найдены',
    'Back to Categories':  'Назад к категориям',

    // Pages — Courses
    'New Course':       'Новый курс',
    'All categories':   'Все категории',
    'Any level':        'Любой уровень',
    'Any status':       'Любой статус',
    'No courses found': 'Курсы не найдены',
    'Edit Course':      'Редактировать курс',
    'Back to Courses':  'Назад к курсам',
    'Upload Thumbnail': 'Загрузить обложку',
    'View Lessons':     'Просмотр уроков',
    'Choose an image':  'Выберите изображение',
    'Select category':  'Выберите категорию',
    'Title...':         'Название...',
    'Lessons':          'Уроки',
    'Enrollments':      'Записи',
    'Average Rating':   'Средний рейтинг',
    'Page':             'Страница',
    'of':               'из',
    'total':            'всего',

    // Pages — Lessons
    'New Lesson':      'Новый урок',
    'All courses':     'Все курсы',
    'No lessons found': 'Уроки не найдены',
    'Back to Lessons': 'Назад к урокам',
    'Back to Course':  'Назад к курсу',
    'Select course':   'Выберите курс',
    'min':             'мин',
    'minutes':         'минут',

    // Pages — Enrollments
    'Student or course...': 'Студент или курс...',
    'Active':    'Активный',
    'Completed': 'Завершён',
    'Cancelled': 'Отменён',
    'Enrolled At':    'Дата записи',
    'No enrollments found': 'Записи не найдены',
    'Set Active':    'Сделать активным',
    'Set Completed': 'Отметить завершённым',
    'Set Cancelled': 'Отменить',

    // Pages — Reviews
    'All courses': 'Все курсы',
    'Any rating':  'Любой рейтинг',
    'No reviews found': 'Отзывы не найдены',

    // Pages — Users
    'Full Name':    'Полное имя',
    'Name or email...': 'Имя или email...',
    'All roles':    'Все роли',
    'No users found': 'Пользователи не найдены',
    'Edit Role':    'Редактировать роль',
    'Back to Users': 'Назад к пользователям',

    // Dashboard
    'Total Courses':       'Всего курсов',
    'Published Courses':   'Опубликованных',
    'Total Students':      'Всего студентов',
    'Total Instructors':   'Всего инструкторов',
    'Total Enrollments':   'Всего записей',
    'Active Enrollments':  'Активных записей',
    'Completed Enrollments': 'Завершённых записей',
    'Total Reviews':       'Всего отзывов',
    'Total Revenue':       'Общий доход',
    'Average Rating':      'Средний рейтинг',
    'Top Courses':         'Топ курсов',
    'Revenue by Category': 'Доход по категориям',
    'No data yet':         'Нет данных',

    // Delete confirmations
    'Вы уверены, что хотите удалить эту категорию? Это действие необратимо.':
      'Вы уверены, что хотите удалить эту категорию? Это действие необратимо.',
    'Вы уверены, что хотите удалить этот курс вместе со всеми его уроками? Это действие необратимо.':
      'Вы уверены, что хотите удалить этот курс вместе со всеми его уроками? Это действие необратимо.',
    'Вы уверены, что хотите удалить этот урок?':
      'Вы уверены, что хотите удалить этот урок?',

    // Login
    'Войдите, используя учётную запись администратора':
      'Войдите, используя учётную запись администратора',
    'Доступ запрещён': 'Доступ запрещён',
    'У вашей учётной записи нет прав администратора для доступа к этой панели.':
      'У вашей учётной записи нет прав администратора для доступа к этой панели.',
    'Вернуться ко входу': 'Вернуться ко входу',
    'Sign in': 'Войти',
  },

  en: {
    // Sidebar
    'Dashboard':   'Dashboard',
    'Categories':  'Categories',
    'Courses':     'Courses',
    'Lessons':     'Lessons',
    'Users':       'Users',
    'Enrollments': 'Enrollments',
    'Reviews':     'Reviews',
    'Logout':      'Logout',
    'Online Courses Admin': 'Online Courses Admin',

    // Topbar / footer
    'search_placeholder': 'Search…',
    'notif_title':   'Notifications',
    'notif_clear':   'Clear all',
    'notif_empty':   'No new notifications',
    'footer_status': 'System online',
    'footer_copy':   '© 2025 Online Courses',
    'toast_theme_light': 'Light theme enabled',
    'toast_theme_dark':  'Dark theme enabled',

    // Common buttons
    'Cancel':  'Cancel',
    'Delete':  'Delete',
    'Edit':    'Edit',
    'Save':    'Save',
    'Upload':  'Upload',
    'Search':  'Search',
    'Filter':  'Filter',
    'Reset':   'Reset',
    'Back':    'Back',
    'Actions': 'Actions',
    'Details': 'Details',
    'Create':  'Create',

    // Common labels
    'Name':        'Name',
    'Description': 'Description',
    'Title':       'Title',
    'Category':    'Category',
    'Instructor':  'Instructor',
    'Price':       'Price',
    'Level':       'Level',
    'Published':   'Published',
    'Draft':       'Draft',
    'Created':     'Created',
    'Status':      'Status',
    'Course':      'Course',
    'Student':     'Student',
    'Rating':      'Rating',
    'Comment':     'Comment',
    'Email':       'Email',
    'Role':        'Role',
    'Roles':       'Roles',
    'Order':       'Order',
    'Duration':    'Duration',
    'Content':     'Content',
    'Progress':    'Progress',
    'Image':       'Image',
    'Revenue':     'Revenue',

    // Pages — Categories
    'New Category':      'New Category',
    'Search by name...': 'Search by name...',
    'No categories found': 'No categories found',
    'Back to Categories':  'Back to Categories',

    // Pages — Courses
    'New Course':       'New Course',
    'All categories':   'All categories',
    'Any level':        'Any level',
    'Any status':       'Any status',
    'No courses found': 'No courses found',
    'Edit Course':      'Edit Course',
    'Back to Courses':  'Back to Courses',
    'Upload Thumbnail': 'Upload Thumbnail',
    'View Lessons':     'View Lessons',
    'Choose an image':  'Choose an image',
    'Select category':  'Select category',
    'Title...':         'Title...',
    'Lessons':          'Lessons',
    'Enrollments':      'Enrollments',
    'Average Rating':   'Average Rating',
    'Page':             'Page',
    'of':               'of',
    'total':            'total',

    // Pages — Lessons
    'New Lesson':      'New Lesson',
    'All courses':     'All courses',
    'No lessons found': 'No lessons found',
    'Back to Lessons': 'Back to Lessons',
    'Back to Course':  'Back to Course',
    'Select course':   'Select course',
    'min':             'min',
    'minutes':         'minutes',

    // Pages — Enrollments
    'Student or course...': 'Student or course...',
    'Active':    'Active',
    'Completed': 'Completed',
    'Cancelled': 'Cancelled',
    'Enrolled At':    'Enrolled At',
    'No enrollments found': 'No enrollments found',
    'Set Active':    'Set Active',
    'Set Completed': 'Set Completed',
    'Set Cancelled': 'Set Cancelled',

    // Pages — Reviews
    'Any rating':  'Any rating',
    'No reviews found': 'No reviews found',

    // Pages — Users
    'Full Name':    'Full Name',
    'Name or email...': 'Name or email...',
    'All roles':    'All roles',
    'No users found': 'No users found',
    'Edit Role':    'Edit Role',
    'Back to Users': 'Back to Users',

    // Dashboard
    'Total Courses':       'Total Courses',
    'Published Courses':   'Published Courses',
    'Total Students':      'Total Students',
    'Total Instructors':   'Total Instructors',
    'Total Enrollments':   'Total Enrollments',
    'Active Enrollments':  'Active Enrollments',
    'Completed Enrollments': 'Completed Enrollments',
    'Total Reviews':       'Total Reviews',
    'Total Revenue':       'Total Revenue',
    'Top Courses':         'Top Courses',
    'Revenue by Category': 'Revenue by Category',
    'No data yet':         'No data yet',

    // Delete confirmations
    'Вы уверены, что хотите удалить эту категорию? Это действие необратимо.':
      'Are you sure you want to delete this category? This action is irreversible.',
    'Вы уверены, что хотите удалить этот курс вместе со всеми его уроками? Это действие необратимо.':
      'Are you sure you want to delete this course along with all its lessons? This action is irreversible.',
    'Вы уверены, что хотите удалить этот урок?':
      'Are you sure you want to delete this lesson?',

    // Login
    'Войдите, используя учётную запись администратора':
      'Sign in using your administrator account',
    'Доступ запрещён': 'Access Denied',
    'У вашей учётной записи нет прав администратора для доступа к этой панели.':
      'Your account does not have administrator rights to access this panel.',
    'Вернуться ко входу': 'Return to login',
    'Sign in': 'Sign in',
  },

  tj: {
    // Sidebar
    'Dashboard':   'Панел',
    'Categories':  'Категорияҳо',
    'Courses':     'Курсҳо',
    'Lessons':     'Дарсҳо',
    'Users':       'Корбарон',
    'Enrollments': 'Ба қайд',
    'Reviews':     'Шарҳҳо',
    'Logout':      'Хуруҷ',
    'Online Courses Admin': 'Идораи Курсҳои Онлайн',

    // Topbar / footer
    'search_placeholder': 'Ҷустуҷӯ…',
    'notif_title':   'Огоҳиномаҳо',
    'notif_clear':   'Ҳамаро тоза кун',
    'notif_empty':   'Огоҳиномаҳои нав нест',
    'footer_status': 'Система фаъол аст',
    'footer_copy':   '© 2025 Идораи Курсҳои Онлайн',
    'toast_theme_light': 'Мавзӯи равшан фаъол аст',
    'toast_theme_dark':  'Мавзӯи торик фаъол аст',

    // Common buttons
    'Cancel':  'Бекор кардан',
    'Delete':  'Нест кардан',
    'Edit':    'Таҳрир',
    'Save':    'Захира кардан',
    'Upload':  'Боргузорӣ',
    'Search':  'Ҷустуҷӯ',
    'Filter':  'Филтр',
    'Reset':   'Барқарор кардан',
    'Back':    'Бозгашт',
    'Actions': 'Амалҳо',
    'Details': 'Тафсилот',
    'Create':  'Эҷод кардан',

    // Common labels
    'Name':        'Ном',
    'Description': 'Тавсиф',
    'Title':       'Сарлавҳа',
    'Category':    'Категория',
    'Instructor':  'Омӯзгор',
    'Price':       'Нарх',
    'Level':       'Сатҳ',
    'Published':   'Нашр шудааст',
    'Draft':       'Пешнавис',
    'Created':     'Сохта шудааст',
    'Status':      'Ҳолат',
    'Course':      'Курс',
    'Student':     'Донишҷӯ',
    'Rating':      'Рейтинг',
    'Comment':     'Шарҳ',
    'Email':       'Почтаи электронӣ',
    'Role':        'Нақш',
    'Roles':       'Нақшҳо',
    'Order':       'Тартиб',
    'Duration':    'Давомнокӣ',
    'Content':     'Мундариҷа',
    'Progress':    'Пешрафт',
    'Image':       'Тасвир',
    'Revenue':     'Даромад',

    // Pages — Categories
    'New Category':      'Категорияи нав',
    'Search by name...': 'Ҷустуҷӯ аз рӯи ном...',
    'No categories found': 'Категорияҳо ёфт нашуданд',
    'Back to Categories':  'Бозгашт ба категорияҳо',

    // Pages — Courses
    'New Course':       'Курси нав',
    'All categories':   'Ҳамаи категорияҳо',
    'Any level':        'Ҳар сатҳ',
    'Any status':       'Ҳар ҳолат',
    'No courses found': 'Курсҳо ёфт нашуданд',
    'Edit Course':      'Таҳрири курс',
    'Back to Courses':  'Бозгашт ба курсҳо',
    'Upload Thumbnail': 'Боргузории тасвир',
    'View Lessons':     'Дидани дарсҳо',
    'Choose an image':  'Тасвир интихоб кунед',
    'Select category':  'Категория интихоб кунед',
    'Title...':         'Сарлавҳа...',
    'Lessons':          'Дарсҳо',
    'Average Rating':   'Рейтинги миёна',
    'Page':             'Саҳифа',
    'of':               'аз',
    'total':            'ҳамагӣ',

    // Pages — Lessons
    'New Lesson':      'Дарси нав',
    'All courses':     'Ҳамаи курсҳо',
    'No lessons found': 'Дарсҳо ёфт нашуданд',
    'Back to Lessons': 'Бозгашт ба дарсҳо',
    'Back to Course':  'Бозгашт ба курс',
    'Select course':   'Курс интихоб кунед',
    'min':             'дақ',
    'minutes':         'дақиқа',

    // Pages — Enrollments
    'Student or course...': 'Донишҷӯ ё курс...',
    'Active':    'Фаъол',
    'Completed': 'Анҷом ёфтааст',
    'Cancelled': 'Бекор шудааст',
    'Enrolled At':    'Санаи қайд',
    'No enrollments found': 'Қайдҳо ёфт нашуданд',
    'Set Active':    'Фаъол кардан',
    'Set Completed': 'Анҷом ёфта нишон додан',
    'Set Cancelled': 'Бекор кардан',

    // Pages — Reviews
    'Any rating':  'Ҳар рейтинг',
    'No reviews found': 'Шарҳҳо ёфт нашуданд',

    // Pages — Users
    'Full Name':    'Номи пурра',
    'Name or email...': 'Ном ё почта...',
    'All roles':    'Ҳамаи нақшҳо',
    'No users found': 'Корбарон ёфт нашуданд',
    'Edit Role':    'Таҳрири нақш',
    'Back to Users': 'Бозгашт ба корбарон',

    // Dashboard
    'Total Courses':       'Ҳамаи курсҳо',
    'Published Courses':   'Курсҳои нашршуда',
    'Total Students':      'Ҳамаи донишҷӯён',
    'Total Instructors':   'Ҳамаи омӯзгорон',
    'Total Enrollments':   'Ҳамаи қайдҳо',
    'Active Enrollments':  'Қайдҳои фаъол',
    'Completed Enrollments': 'Қайдҳои анҷомёфта',
    'Total Reviews':       'Ҳамаи шарҳҳо',
    'Total Revenue':       'Умумии даромад',
    'Average Rating':      'Рейтинги миёна',
    'Top Courses':         'Беҳтарин курсҳо',
    'Revenue by Category': 'Даромад аз рӯи категория',
    'No data yet':         'Маълумот нест',

    // Delete confirmations
    'Вы уверены, что хотите удалить эту категорию? Это действие необратимо.':
      'Оё шумо мутмаинед, ки мехоҳед ин категорияро нест кунед? Ин амал бебозгашт аст.',
    'Вы уверены, что хотите удалить этот курс вместе со всеми его уроками? Это действие необратимо.':
      'Оё шумо мутмаинед, ки мехоҳед ин курсро бо ҳамаи дарсҳояш нест кунед? Ин амал бебозгашт аст.',
    'Вы уверены, что хотите удалить этот урок?':
      'Оё шумо мутмаинед, ки мехоҳед ин дарсро нест кунед?',

    // Login
    'Войдите, используя учётную запись администратора':
      'Бо ҳисоби корбарии маъмур ворид шавед',
    'Доступ запрещён': 'Дастрасӣ манъ аст',
    'У вашей учётной записи нет прав администратора для доступа к этой панели.':
      'Ҳисоби корбарии шумо барои дастрасӣ ба ин панел ҳуқуқи маъмурӣ надорад.',
    'Вернуться ко входу': 'Бозгашт ба вуруд',
    'Sign in': 'Ворид шавед',
  }
};

/* =============================================================
   DOM Translation Engine
   Обходит дерево и переводит текстовые узлы + атрибуты.

   Важное отличие от старой версии: у каждого узла оригинальный
   (исходный, написанный в .cshtml на английском) текст один раз
   сохраняется прямо на узле (через WeakMap), и перевод всегда
   делается ОТ этого оригинала. Раньше "ru" обрабатывался как
   "восстановить исходный текст" — из-за этого русский язык
   фактически никогда не переводился. Теперь "ru" — обычный язык
   перевода, как "en" и "tj".
   ============================================================= */
(function () {
  'use strict';

  // Элементы, которые НЕ трогаем
  const SKIP_TAGS = new Set(['SCRIPT', 'STYLE', 'NOSCRIPT', 'TEMPLATE', 'CODE', 'PRE']);

  // Атрибуты для перевода
  const TRANSLATE_ATTRS = ['placeholder', 'title', 'aria-label'];

  let currentLang = 'ru';

  // Храним оригинальный (исходный) текст/атрибуты узлов, чтобы
  // перевод всегда отталкивался от одного и того же источника,
  // независимо от того, сколько раз и в каком порядке менялся язык.
  const originalText = new WeakMap();      // TextNode -> string
  const originalAttrs = new WeakMap();     // Element  -> { attr: string }

  /* ── Нормализация ──────────────────────────────────────── */
  function normalize(s) {
    return s.replace(/\s+/g, ' ').trim();
  }

  /* ── Перевод одной строки по ключу (исходному тексту) ───── */
  function tr(key, lang) {
    const dict = window.OC_TRANSLATIONS[lang];
    if (!dict) return null;
    return dict[key] || null;
  }

  /* ── Перевод текстового узла ──────────────────────────────── */
  function translateTextNode(node, lang) {
    if (!originalText.has(node)) {
      const raw = node.textContent;
      if (normalize(raw).length < 2) return; // слишком короткий / пустой — игнор
      originalText.set(node, raw);
    }
    const orig = originalText.get(node);
    const key = normalize(orig);
    const translated = tr(key, lang);
    const leading = orig.match(/^\s*/)[0];
    const trailing = orig.match(/\s*$/)[0];
    node.textContent = leading + (translated || key) + trailing;
  }

  /* ── Перевод атрибутов элемента ───────────────────────────── */
  function translateAttrs(el, lang) {
    if (!originalAttrs.has(el)) {
      const stored = {};
      TRANSLATE_ATTRS.forEach(attr => {
        const val = el.getAttribute(attr);
        if (val) stored[attr] = val;
      });
      originalAttrs.set(el, stored);
    }
    const stored = originalAttrs.get(el);
    Object.keys(stored).forEach(attr => {
      const origVal = stored[attr];
      const key = normalize(origVal);
      const translated = tr(key, lang);
      el.setAttribute(attr, translated || origVal);
    });
  }

  /* ── Рекурсивный обход дерева ──────────────────────────────── */
  function translateNode(node, lang) {
    if (node.nodeType === Node.TEXT_NODE) {
      translateTextNode(node, lang);
    } else if (node.nodeType === Node.ELEMENT_NODE) {
      if (SKIP_TAGS.has(node.tagName)) return;
      translateAttrs(node, lang);
      node.childNodes.forEach(child => translateNode(child, lang));
    }
  }

  /* ── Применение языка ────────────────────────────────────── */
  function applyTranslation(lang) {
    if (!window.OC_TRANSLATIONS[lang]) return;
    currentLang = lang;
    translateNode(document.body, lang);
  }

  /* ── MutationObserver — переводим новые узлы ─────────────── */
  let observer = null;

  function startObserver() {
    if (observer) return;
    observer = new MutationObserver(mutations => {
      mutations.forEach(m => {
        m.addedNodes.forEach(node => {
          if (node.nodeType === Node.TEXT_NODE || node.nodeType === Node.ELEMENT_NODE) {
            translateNode(node, currentLang);
          }
        });
      });
    });
    observer.observe(document.body, { childList: true, subtree: true, characterData: false });
  }

  /* ── Публичный API ───────────────────────────────────────── */
  window.i18nApply = function (lang) {
    applyTranslation(lang);
  };

  /* ── Init ────────────────────────────────────────────────── */
  function init() {
    startObserver();
    const savedLang = localStorage.getItem('oc_lang') || 'ru';
    applyTranslation(savedLang);
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else {
    init();
  }
})();