// Runs Unity web builds. Event delegation keeps it working after Blazor enhanced navigation.
(() => {
    let game = null; // { root, canvas, instance }

    const setState = (root, state) => root.setAttribute("data-state", state);

    const loadScript = (src) => new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = src;
        script.onload = resolve;
        script.onerror = () => reject(new Error(`Cannot load ${src}`));
        document.head.append(script);
        script.addEventListener("load", () => script.remove());
        script.addEventListener("error", () => script.remove());
    });

    // Unity expects Brotli files to unpack to five times their size. Game data unpack to much less,
    // so its progress stops early and has to be stretched by the real ratio.
    async function downloadShare(url) {
        const { ok, headers } = await fetch(url, { method: "HEAD" });
        if (!ok) throw new Error(`Cannot load ${url}`);
        const unpacked = Number(headers.get("X-Unpacked-Length"));
        return unpacked ? Math.min(1, unpacked / (5 * Number(headers.get("Content-Length")))) : 1;
    }

    function close(current, state) {
        if (document.fullscreenElement?.contains(current.canvas)) document.exitFullscreen();
        current.canvas.remove();
        game = null;
        document.body.removeAttribute("data-enhance-nav");
        setState(current.root, state);
    }

    async function start(root) {
        if (game) return;

        const canvas = document.createElement("canvas");
        canvas.id = "unity-canvas";
        canvas.tabIndex = 0;
        canvas.setAttribute("aria-label", "Hra");

        const current = game = { root, canvas, instance: null };
        // Only a full page load releases a running game, so links must not use enhanced navigation
        document.body.setAttribute("data-enhance-nav", "false");

        const progress = root.querySelector("[data-game-progress]");
        const build = root.dataset.build;

        progress.value = 0;
        setState(root, "loading");
        root.querySelector("[data-game-screen]").append(canvas);

        try {
            const share = await downloadShare(`${build}.data`);
            await loadScript(`${build}.loader.js`);
            current.instance = await createUnityInstance(canvas, {
                dataUrl: `${build}.data`,
                frameworkUrl: `${build}.framework.js`,
                codeUrl: `${build}.wasm`,
                companyName: "David Hykyš",
                productName: root.dataset.name,
                productVersion: build,
                cacheControl: () => "immutable",
                showBanner: (message, type) => console[type === "error" ? "error" : "warn"](message),
                // "Quit" in the game menu leads back to the start button
                onQuit: () => close(current, "idle")
            }, (value) => { progress.value = Math.min(1, value / 0.9 / share); });
        } catch (error) {
            console.error(error);
            close(current, "error");
            return;
        }

        setState(root, "running");
        canvas.focus();
    }

    async function stop() {
        const current = game;
        if (!current?.instance) return;
        await current.instance.Quit();
        if (game) close(current, "idle");
    }

    document.addEventListener("click", async (e) => {
        const root = e.target.closest("[data-game]");
        if (!root) return;

        if (e.target.closest("[data-game-start]")) {
            await start(root);
        } else if (e.target.closest("[data-game-restart]")) {
            await stop();
            await start(root);
        } else if (e.target.closest("[data-game-fullscreen]") && game) {
            await root.querySelector("[data-game-screen]").requestFullscreen();
            game?.canvas.focus();
        }
    });

    // Unity listens to the whole window. Leave it Tab and the keys pressed on other controls,
    // otherwise the rest of the page cannot be used from the keyboard.
    for (const type of ["keydown", "keypress", "keyup"]) {
        window.addEventListener(type, (e) => {
            if (game && (e.key === "Tab" || e.target.closest?.("a, button"))) e.stopImmediatePropagation();
        }, true);
    }

    // The back button still uses enhanced navigation
    Blazor.addEventListener("enhancedload", () => {
        if (game && !game.canvas.isConnected) location.reload();
    });
})();
