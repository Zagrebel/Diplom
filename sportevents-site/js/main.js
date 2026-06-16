// Хранилище данных
let eventsData = [];
let reviewsData = [];
let currentUser = null;

// Резервные данные (все мероприятия показываются)
const fallbackEvents = [
    {id: 1, name: "🏆 Футбольный турнир 'Кубок Победы'", date: "2026-06-15T10:00:00", location: "Стадион 'Динамо'", capacity: 100, status: "Запланировано", price: 50000},
    {id: 2, name: "🏀 Баскетбольный матч 'Звезды vs Легенды'", date: "2026-07-20T15:00:00", location: "Спорткомплекс 'Олимпийский'", capacity: 50, status: "Активно", price: 35000},
    {id: 3, name: "🏐 Волейбольный турнир", date: "2026-08-10T09:00:00", location: "Спортзал 'Чемпион'", capacity: 80, status: "Запланировано", price: 28000},
    {id: 4, name: "🏃 Легкоатлетический кросс", date: "2026-09-05T11:00:00", location: "Парк 'Спортивный'", capacity: 200, status: "Активно", price: 1000},
    {id: 5, name: "🎾 Теннисный турнир", date: "2026-10-12T13:00:00", location: "Теннисный центр 'Большой шлем'", capacity: 32, status: "Запланировано", price: 45000},
    {id: 6, name: "🏊‍♂️ Заплыв на открытой воде", date: "2026-07-05T08:00:00", location: "Пляж 'Солнечный'", capacity: 150, status: "Активно", price: 2000},
    {id: 7, name: "🥊 Боксерский вечер 'Битва чемпионов'", date: "2026-07-25T19:00:00", location: "Дворец спорта 'Ледовый'", capacity: 500, status: "Запланировано", price: 150000},
    {id: 8, name: "🏒 Хоккейный матч 'Кубок Открытия'", date: "2026-09-20T18:00:00", location: "Ледовая арена 'Торпедо'", capacity: 300, status: "Активно", price: 80000},
    {id: 9, name: "🧗‍♂️ Скалолазный фестиваль", date: "2026-08-25T10:00:00", location: "Скалодром 'Вершина'", capacity: 100, status: "Запланировано", price: 5000},
    {id: 10, name: "🚴‍♂️ Велосипедный марафон", date: "2026-07-15T09:00:00", location: "Парк 'Лесной'", capacity: 200, status: "Активно", price: 3000},
    {id: 11, name: "🤸‍♀️ Спортивная гимнастика 'Гран-при'", date: "2026-09-05T14:00:00", location: "Дворец гимнастики", capacity: 80, status: "Запланировано", price: 25000},
    {id: 12, name: "🥋 Турнир по карате 'Кубок Дружбы'", date: "2026-08-18T11:00:00", location: "Спортивный комплекс 'Будо'", capacity: 120, status: "Запланировано", price: 20000},
    {id: 13, name: "🏋️‍♂️ Чемпионат по пауэрлифтингу", date: "2026-10-05T10:00:00", location: "СК 'Атлет'", capacity: 60, status: "Активно", price: 30000},
    {id: 14, name: "🏸 Любительский турнир по бадминтону", date: "2026-06-25T13:00:00", location: "Центр бадминтона 'Волан'", capacity: 40, status: "Запланировано", price: 15000},
    {id: 15, name: "🎯 Турнир по дартсу 'Меткий стрелок'", date: "2026-06-30T18:00:00", location: "Бар 'Мишень'", capacity: 30, status: "Активно", price: 5000},
    {id: 16, name: "🏄‍♂️ Турнир по серфингу 'Волна'", date: "2026-08-10T09:00:00", location: "Серф-парк 'Волна'", capacity: 50, status: "Запланировано", price: 40000},
    {id: 17, name: "🥌 Кубок по керлингу", date: "2026-09-15T14:00:00", location: "Ледовый комплекс 'Керлинг Центр'", capacity: 48, status: "Запланировано", price: 35000},
    {id: 18, name: "🏎️ Картинг-турнир 'Скорость'", date: "2026-07-18T16:00:00", location: "Картинг-центр 'Формула'", capacity: 30, status: "Активно", price: 25000}
    
];

const fallbackReviews = [
    {id: 1, customerName: "Алексей Иванов", rating: 5, text: "Отличная организация! Всё прошло на высшем уровне!", date: "2025-06-20"},
    {id: 2, customerName: "Мария Петрова", rating: 4, text: "Хорошее мероприятие, всё понравилось!", date: "2025-07-25"},
    {id: 3, customerName: "Дмитрий Сидоров", rating: 5, text: "Замечательный кросс! Обязательно приду еще!", date: "2025-09-10"}
];

// Загрузка мероприятий
async function loadEvents() {
    try {
        const response = await fetch('data/events.json');
        if (!response.ok) throw new Error();
        const data = await response.json();
        eventsData = data.events;
        console.log('Мероприятия загружены из JSON, количество:', eventsData.length);
    } catch (error) {
        console.warn('Ошибка загрузки events.json, используются резервные данные');
        eventsData = fallbackEvents;
    }
    displayEvents();
}

function displayEvents() {
    const eventsGrid = document.getElementById('eventsGrid');
    if (!eventsGrid) return;
    
    // Показываем ВСЕ мероприятия, без фильтрации
    if (eventsData.length === 0) {
        eventsGrid.innerHTML = '<div class="loading-spinner">📭 Нет доступных мероприятий</div>';
        return;
    }
    
    eventsGrid.innerHTML = eventsData.map(event => `
        <div class="event-card">
            <div class="event-date">
                <i class="far fa-calendar-alt"></i> ${new Date(event.date).toLocaleDateString('ru-RU', {day:'numeric', month:'long', year:'numeric'})}
            </div>
            <div class="event-content">
                <h3 class="event-title">${event.name}</h3>
                <div class="event-location">
                    <i class="fas fa-map-marker-alt"></i> ${event.location}
                </div>
                <p>👥 Вместимость: ${event.capacity} человек</p>
                <p>💰 Стоимость: от ${event.price.toLocaleString()} ₽</p>
                <span class="event-status">${event.status}</span>
            </div>
        </div>
    `).join('');
    
    // Заполняем select в форме заявки
    const eventSelect = document.getElementById('eventSelect');
    if (eventSelect) {
        eventSelect.innerHTML = '<option value="">🏟️ Выберите мероприятие</option>' +
            eventsData.map(event => `<option value="${event.id}">${event.name} - ${new Date(event.date).toLocaleDateString('ru-RU')} (${event.price.toLocaleString()} ₽)</option>`).join('');
    }
}

// Загрузка отзывов
async function loadReviews() {
    try {
        const response = await fetch('data/reviews.json');
        if (!response.ok) throw new Error();
        const data = await response.json();
        reviewsData = data.reviews;
        console.log('Отзывы загружены из JSON');
    } catch (error) {
        console.warn('Ошибка загрузки reviews.json, используются резервные данные');
        reviewsData = fallbackReviews;
    }
    displayReviews();
}

function displayReviews() {
    const reviewsGrid = document.getElementById('reviewsGrid');
    if (!reviewsGrid) return;
    
    if (reviewsData.length === 0) {
        reviewsGrid.innerHTML = '<div class="loading-spinner">📭 Нет отзывов</div>';
        return;
    }
    
    reviewsGrid.innerHTML = reviewsData.slice(0, 6).map(review => `
        <div class="review-card">
            <div class="review-header">
                <div class="review-avatar"><i class="fas fa-user"></i></div>
                <div class="review-author">
                    <h4>${review.customerName}</h4>
                    <div class="review-stars">${'<i class="fas fa-star"></i>'.repeat(review.rating)}${'<i class="far fa-star"></i>'.repeat(5-review.rating)}</div>
                </div>
            </div>
            <p class="review-text">"${review.text}"</p>
            <small style="color: #7F8C8D; margin-top: 10px; display: block;">📅 ${review.date}</small>
        </div>
    `).join('');
}

// Остальной код (мобильное меню, скролл, модальное окно и т.д.) остается без изменений
// ... (весь остальной код из предыдущего main.js)

// Инициализация
loadEvents();
loadReviews();

console.log('Сайт SportEvents Management успешно загружен!');
    
    // Заполняем select в форме заявки
    const eventSelect = document.getElementById('eventSelect');
    if (eventSelect) {
        eventSelect.innerHTML = '<option value="">🏟️ Выберите мероприятие</option>' +
            eventsData.map(event => `<option value="${event.id}">${event.name} - ${new Date(event.date).toLocaleDateString('ru-RU')} (${event.price.toLocaleString()} ₽)</option>`).join('');
    }


// ================= ЗАГРУЗКА ОТЗЫВОВ =================
async function loadReviews() {
    try {
        const response = await fetch('data/reviews.json');
        if (!response.ok) throw new Error('HTTP error');
        const data = await response.json();
        reviewsData = data.reviews;
        console.log('Отзывы загружены из JSON');
    } catch (error) {
        console.warn('Ошибка загрузки reviews.json, используются резервные данные:', error);
        reviewsData = fallbackReviews;
    }
    displayReviews();
}

function displayReviews() {
    const reviewsGrid = document.getElementById('reviewsGrid');
    if (!reviewsGrid) return;
    
    if (reviewsData.length === 0) {
        reviewsGrid.innerHTML = '<div class="loading-spinner">📭 Нет отзывов</div>';
        return;
    }
    
    reviewsGrid.innerHTML = reviewsData.slice(0, 6).map(review => `
        <div class="review-card">
            <div class="review-header">
                <div class="review-avatar">
                    <i class="fas fa-user"></i>
                </div>
                <div class="review-author">
                    <h4>${review.customerName}</h4>
                    <div class="review-stars">
                        ${'<i class="fas fa-star"></i>'.repeat(review.rating)}
                        ${'<i class="far fa-star"></i>'.repeat(5 - review.rating)}
                    </div>
                </div>
            </div>
            <p class="review-text">"${review.text}"</p>
            <small style="color: #7F8C8D; margin-top: 10px; display: block;">📅 ${review.date}</small>
        </div>
    `).join('');
}

// ================= МОБИЛЬНОЕ МЕНЮ =================
const mobileMenuBtn = document.querySelector('.mobile-menu-btn');
const nav = document.querySelector('.nav');

if (mobileMenuBtn) {
    mobileMenuBtn.addEventListener('click', () => {
        nav.classList.toggle('active');
    });
}

// ================= HEADER SCROLL EFFECT =================
window.addEventListener('scroll', () => {
    const header = document.querySelector('.header');
    if (window.scrollY > 50) {
        header.classList.add('scrolled');
    } else {
        header.classList.remove('scrolled');
    }
});

// ================= ПЛАВНАЯ ПРОКРУТКА =================
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({ behavior: 'smooth' });
            if (nav) nav.classList.remove('active');
        }
    });
});

// ================= МОДАЛЬНОЕ ОКНО ЛИЧНОГО КАБИНЕТА =================
const modal = document.getElementById('userModal');
const userProfileBtn = document.getElementById('userProfileBtn');
const closeBtn = document.querySelector('.close');

if (userProfileBtn) {
    userProfileBtn.onclick = () => {
        modal.style.display = 'block';
        if (currentUser) {
            showUserProfile();
        } else {
            showLoginForm();
        }
    };
}

if (closeBtn) {
    closeBtn.onclick = () => {
        modal.style.display = 'none';
    };
}

window.onclick = (event) => {
    if (event.target == modal) {
        modal.style.display = 'none';
    }
};

function showLoginForm() {
    const loginForm = document.getElementById('loginForm');
    const registerForm = document.getElementById('registerForm');
    const userProfile = document.getElementById('userProfile');
    if (loginForm) loginForm.style.display = 'block';
    if (registerForm) registerForm.style.display = 'none';
    if (userProfile) userProfile.style.display = 'none';
}

function showRegisterForm() {
    const loginForm = document.getElementById('loginForm');
    const registerForm = document.getElementById('registerForm');
    const userProfile = document.getElementById('userProfile');
    if (loginForm) loginForm.style.display = 'none';
    if (registerForm) registerForm.style.display = 'block';
    if (userProfile) userProfile.style.display = 'none';
}

function showUserProfile() {
    const loginForm = document.getElementById('loginForm');
    const registerForm = document.getElementById('registerForm');
    const userProfile = document.getElementById('userProfile');
    
    if (loginForm) loginForm.style.display = 'none';
    if (registerForm) registerForm.style.display = 'none';
    if (userProfile) userProfile.style.display = 'block';
    
    const profileName = document.getElementById('profileName');
    const profileEmail = document.getElementById('profileEmail');
    if (profileName) profileName.textContent = currentUser.name;
    if (profileEmail) profileEmail.textContent = currentUser.email;
    
    // Загружаем заявки пользователя
    const userOrders = JSON.parse(localStorage.getItem('userOrders') || '{}');
    const orders = userOrders[currentUser.email] || [];
    const ordersDiv = document.getElementById('userOrders');
    
    if (ordersDiv) {
        if (orders.length === 0) {
            ordersDiv.innerHTML = '<p>📭 У вас пока нет заявок</p>';
        } else {
            ordersDiv.innerHTML = orders.map(order => `
                <div class="order-item">
                    <p><strong>🏟️ ${order.eventName}</strong></p>
                    <p>📅 Дата заказа: ${order.date}</p>
                    <p>📊 Статус: <span style="color: #F39C12;">${order.status}</span></p>
                </div>
            `).join('');
        }
    }
}

// ================= РЕГИСТРАЦИЯ =================
const registerBtn = document.getElementById('registerBtn');
if (registerBtn) {
    registerBtn.addEventListener('click', () => {
        const name = document.getElementById('regName').value;
        const email = document.getElementById('regEmail').value;
        const phone = document.getElementById('regPhone').value;
        const password = document.getElementById('regPassword').value;
        const confirmPassword = document.getElementById('regConfirmPassword').value;
        
        if (!name || !email || !phone || !password) {
            alert('❌ Заполните все поля!');
            return;
        }
        
        if (password !== confirmPassword) {
            alert('❌ Пароли не совпадают!');
            return;
        }
        
        if (password.length < 4) {
            alert('❌ Пароль должен быть не менее 4 символов!');
            return;
        }
        
        // Сохраняем пользователя
        const users = JSON.parse(localStorage.getItem('users') || '[]');
        if (users.find(u => u.email === email)) {
            alert('❌ Пользователь с таким email уже существует!');
            return;
        }
        
        users.push({ name, email, phone, password });
        localStorage.setItem('users', JSON.stringify(users));
        
        alert('✅ Регистрация успешна! Теперь вы можете войти.');
        showLoginForm();
        
        // Очищаем форму
        document.getElementById('regName').value = '';
        document.getElementById('regEmail').value = '';
        document.getElementById('regPhone').value = '';
        document.getElementById('regPassword').value = '';
        document.getElementById('regConfirmPassword').value = '';
    });
}

// ================= ВХОД =================
const loginBtn = document.getElementById('loginBtn');
if (loginBtn) {
    loginBtn.addEventListener('click', () => {
        const email = document.getElementById('loginEmail').value;
        const password = document.getElementById('loginPassword').value;
        
        const users = JSON.parse(localStorage.getItem('users') || '[]');
        const user = users.find(u => u.email === email && u.password === password);
        
        if (user) {
            currentUser = user;
            showUserProfile();
            alert(`✅ Добро пожаловать, ${user.name}!`);
            
            // Очищаем форму входа
            document.getElementById('loginEmail').value = '';
            document.getElementById('loginPassword').value = '';
        } else {
            alert('❌ Неверный email или пароль!');
        }
    });
}

// ================= ВЫХОД =================
const logoutBtn = document.getElementById('logoutBtn');
if (logoutBtn) {
    logoutBtn.addEventListener('click', () => {
        currentUser = null;
        showLoginForm();
        alert('✅ Вы вышли из системы');
    });
}

// ================= ПЕРЕКЛЮЧЕНИЕ ФОРМ =================
const showRegisterLink = document.getElementById('showRegister');
const showLoginLink = document.getElementById('showLogin');

if (showRegisterLink) {
    showRegisterLink.addEventListener('click', (e) => {
        e.preventDefault();
        showRegisterForm();
    });
}

if (showLoginLink) {
    showLoginLink.addEventListener('click', (e) => {
        e.preventDefault();
        showLoginForm();
    });
}

// ================= ОТПРАВКА ЗАЯВКИ =================
const orderForm = document.getElementById('orderForm');
if (orderForm) {
    orderForm.addEventListener('submit', (e) => {
        e.preventDefault();
        
        const name = document.getElementById('name').value;
        const email = document.getElementById('email').value;
        const phone = document.getElementById('phone').value;
        const eventId = document.getElementById('eventSelect').value;
        const message = document.getElementById('message').value;
        
        if (!name || !email || !phone || !eventId) {
            alert('❌ Пожалуйста, заполните все обязательные поля!');
            return;
        }
        
        const event = eventsData.find(e => e.id == eventId);
        
        const order = {
            id: Date.now(),
            customerName: name,
            email: email,
            phone: phone,
            eventId: eventId,
            eventName: event ? event.name : 'Неизвестно',
            message: message,
            date: new Date().toLocaleDateString('ru-RU'),
            status: 'Новая'
        };
        
        // Сохраняем заявку
        const userOrders = JSON.parse(localStorage.getItem('userOrders') || '{}');
        if (!userOrders[email]) userOrders[email] = [];
        userOrders[email].push(order);
        localStorage.setItem('userOrders', JSON.stringify(userOrders));
        
        // Если пользователь авторизован, обновляем его профиль
        if (currentUser && currentUser.email === email) {
            showUserProfile();
        }
        
        alert('✅ Заявка успешно отправлена! Мы свяжемся с вами в ближайшее время.');
        
        // Очищаем форму
        document.getElementById('name').value = '';
        document.getElementById('email').value = '';
        document.getElementById('phone').value = '';
        document.getElementById('eventSelect').value = '';
        document.getElementById('message').value = '';
    });
}

// ================= КНОПКИ МАГАЗИНОВ =================
const playMarketBtn = document.getElementById('playMarketBtn');
const appStoreBtn = document.getElementById('appStoreBtn');

if (playMarketBtn) {
    playMarketBtn.addEventListener('click', (e) => {
        e.preventDefault();
        alert('📱 Приложение скоро появится в Google Play! Следите за новостями.');
    });
}

if (appStoreBtn) {
    appStoreBtn.addEventListener('click', (e) => {
        e.preventDefault();
        alert('📱 Приложение скоро появится в App Store! Следите за новостями.');
    });
}

// ================= ИНИЦИАЛИЗАЦИЯ =================
loadEvents();
loadReviews();

console.log('Сайт SportEvents Management успешно загружен!');