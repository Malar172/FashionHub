(() => {
    document.querySelectorAll(".fh-collections-page").forEach(page => {
        const input = page.querySelector(".fh-collection-search input");
        const cards = [...page.querySelectorAll(".fh-collection-card")];
        const count = page.querySelector(".fh-collection-toolbar strong");
        const empty = page.querySelector(".fh-collection-empty");
        if (input) input.addEventListener("input", () => {
            const query = input.value.trim().toLowerCase();
            let visible = 0;
            cards.forEach(card => {
                const matches = (card.textContent + " " + (card.dataset.search || "")).toLowerCase().includes(query);
                card.hidden = !matches;
                if (matches) visible++;
            });
            if (count) count.textContent = visible;
            if (empty) empty.hidden = visible !== 0;
        });
        page.querySelectorAll(".fh-collection-heart").forEach(button => button.addEventListener("click", () => {
            const saved = button.classList.toggle("is-saved");
            button.textContent = saved ? "♥" : "♡";
            button.setAttribute("aria-pressed", saved ? "true" : "false");
        }));
    });
})();
