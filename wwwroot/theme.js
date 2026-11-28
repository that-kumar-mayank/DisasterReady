
(function () {

    // Unique key used to store the theme preference.
    const storageKey = "disasterready-theme";

    // Detect the operating system's preferred theme.
    const systemTheme = window.matchMedia(
        "(prefers-color-scheme: dark)"
    );

    let temporaryTheme = null;

    // =========================================
    // RETRIEVE SAVED THEME
    // =========================================

    function getSavedTheme() {

        try {

            const savedTheme =
                localStorage.getItem(storageKey);

            if (savedTheme === "dark" ||
                savedTheme === "light") {

                return savedTheme;
            }

        } catch {

            // Continue working if storage is unavailable.
        }

        return temporaryTheme;
    }

    // =========================================
    // DETERMINE ACTIVE THEME
    // =========================================

    function getPreferredTheme() {

        const savedTheme = getSavedTheme();

        if (savedTheme) {

            return savedTheme;
        }

        return systemTheme.matches
            ? "dark"
            : "light";
    }

    // =========================================
    // APPLY THEME
    // =========================================

    function applyTheme(theme) {

        document.documentElement.setAttribute(
            "data-theme",
            theme
        );

        updateThemeButtons(theme);
    }

    // =========================================
    // SAVE THEME
    // =========================================

    function saveTheme(theme) {

        temporaryTheme = theme;

        try {

            localStorage.setItem(
                storageKey,
                theme
            );

        } catch {

            // The theme remains active for this page.
        }
    }

    // =========================================
    // UPDATE TOGGLE ACCESSIBILITY
    // =========================================

    function updateThemeButtons(theme) {

        const buttons = document.querySelectorAll(
            "[data-theme-toggle]"
        );

        buttons.forEach(function (button) {

            const darkMode = theme === "dark";

            const label = darkMode
                ? "Switch to light mode"
                : "Switch to dark mode";

            button.setAttribute(
                "aria-label",
                label
            );

            button.setAttribute(
                "title",
                label
            );

            button.setAttribute(
                "aria-pressed",
                darkMode ? "true" : "false"
            );
        });
    }

    // =========================================
    // TOGGLE BETWEEN LIGHT AND DARK
    // =========================================

    function toggleTheme() {

        const currentTheme = getPreferredTheme();

        const nextTheme =
            currentTheme === "dark"
                ? "light"
                : "dark";

        saveTheme(nextTheme);

        applyTheme(nextTheme);
    }

    // =========================================
    // HANDLE THEME BUTTON CLICKS
    // =========================================

    // Event delegation also supports Blazor navigation.

    document.addEventListener(
        "click",
        function (event) {

            if (!(event.target instanceof Element)) {
                return;
            }

            const button = event.target.closest(
                "[data-theme-toggle]"
            );

            if (button) {

                toggleTheme();
            }
        }
    );

    // =========================================
    // DETECT SYSTEM THEME CHANGES
    // =========================================

    systemTheme.addEventListener(
        "change",
        function () {

            if (!getSavedTheme()) {

                applyTheme(getPreferredTheme());
            }
        }
    );

    // =========================================
    // SYNCHRONISE MULTIPLE BROWSER TABS
    // =========================================

    window.addEventListener(
        "storage",
        function (event) {

            if (event.key === storageKey ||
                event.key === null) {

                temporaryTheme = null;

                applyTheme(getPreferredTheme());
            }
        }
    );

    // =========================================
    // SUPPORT BLAZOR ENHANCED NAVIGATION
    // =========================================

    function initialiseTheme() {

        applyTheme(getPreferredTheme());

        if (window.Blazor &&
            typeof window.Blazor.addEventListener
            === "function") {

            window.Blazor.addEventListener(
                "enhancedload",
                function () {

                    applyTheme(getPreferredTheme());
                }
            );
        }
    }

    // Apply the theme before the page finishes loading.
    applyTheme(getPreferredTheme());

    if (document.readyState === "loading") {

        document.addEventListener(
            "DOMContentLoaded",
            initialiseTheme,
            { once: true }
        );

    } else {

        initialiseTheme();
    }

})();
