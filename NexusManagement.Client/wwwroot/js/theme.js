
window.nexusTheme = {
    get: function () {
        return localStorage.getItem("nexus-theme") || "light";
    },

    set: function (theme) {
        localStorage.setItem("nexus-theme", theme);
    }
};
