window.smartClinic = {
    toggleTheme: function () {
        const root = document.documentElement;
        const next = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
        root.setAttribute('data-theme', next);
        try { localStorage.setItem('sc-theme', next); } catch (e) {}
        return next;
    },
    initTheme: function () {
        try {
            const saved = localStorage.getItem('sc-theme');
            if (saved === 'dark') document.documentElement.setAttribute('data-theme', 'dark');
        } catch (e) {}
    },
    downloadBase64: function (fileName, contentType, base64Data) {
        const link = document.createElement('a');
        link.href = 'data:' + contentType + ';base64,' + base64Data;
        link.download = fileName;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    },
    printPage: function () {
        window.print();
    },
    copyText: async function (text) {
        try {
            await navigator.clipboard.writeText(text);
            return true;
        } catch (e) {
            return false;
        }
    }
};
window.smartClinic.setLanguage = function (lang) {
    const isUrdu = lang === 'ur';
    document.documentElement.setAttribute('dir', isUrdu ? 'rtl' : 'ltr');
    document.documentElement.setAttribute('lang', isUrdu ? 'ur' : 'en');
    try { localStorage.setItem('sc-lang', isUrdu ? 'ur' : 'en'); } catch (e) {}
    return isUrdu ? 'ur' : 'en';
};
window.smartClinic.getSavedLanguage = function () {
    try { return localStorage.getItem('sc-lang') || 'en'; } catch (e) { return 'en'; }
};
window.smartClinic.initTheme();
window.smartClinic.setLanguage(window.smartClinic.getSavedLanguage());
