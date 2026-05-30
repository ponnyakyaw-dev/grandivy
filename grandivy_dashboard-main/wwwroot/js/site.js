// Place your site-specific JavaScript here

window.changeTheme = function (themePath) {
    let existingLink = document.querySelector('link[href^="css/material3"]');
    if (existingLink) {
        existingLink.href = themePath;
    }
};
