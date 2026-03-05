function updateNav() {
    const user = JSON.parse(localStorage.getItem('user'));
    const userInfo = document.getElementById('user-info');
    const usernameDisplay = document.getElementById('username-display');
    const loginLink = document.getElementById('login-link');
    const registerLink = document.getElementById('register-link');
    const logoutLink = document.getElementById('logout-link');
    const postLink = document.getElementById('post-link');

    if (user) {
        if (userInfo) {
            userInfo.classList.remove('hidden');
            usernameDisplay.textContent = user.username;
        }
        if (loginLink) loginLink.classList.add('hidden');
        if (registerLink) registerLink.classList.add('hidden');
        if (logoutLink) logoutLink.classList.remove('hidden');
        if (postLink) postLink.classList.remove('hidden');
    } else {
        if (userInfo) userInfo.classList.add('hidden');
        if (loginLink) loginLink.classList.remove('hidden');
        if (registerLink) registerLink.classList.remove('hidden');
        if (logoutLink) logoutLink.classList.add('hidden');
        if (postLink) postLink.classList.add('hidden');
    }
}

const logoutBtn = document.getElementById('logout-link');
if (logoutBtn) {
    logoutBtn.addEventListener('click', (e) => {
        e.preventDefault();
        localStorage.removeItem('user');
        window.location.href = 'index.html';
    });
}

// Global function for updateNav if needed
window.updateNav = updateNav;
