(() => {
    const form = document.getElementById("productSearchForm");
    const search = document.getElementById("productSearch");
    const select = document.getElementById("categoryFilter");
    const cards = [...document.querySelectorAll(".fh-product-card")];
    const count = document.getElementById("productCount");
    const empty = document.getElementById("noResults");
    if (!form || !search || !select) return;

    form.addEventListener("submit", event => event.preventDefault());
    function filterCards() {
        const query = search.value.trim().toLowerCase();
        let visible = 0;
        cards.forEach(card => {
            const matches = (card.dataset.search || "").includes(query);
            card.hidden = !matches;
            if (matches) visible++;
        });
        count.textContent = visible;
        empty.hidden = visible !== 0;
    }
    search.addEventListener("input", filterCards);
    select.addEventListener("change", () => {
        if (select.value === "all") {
            window.location.href = "/Products";
        } else {
            window.location.href = "/Products/" + encodeURIComponent(select.value);
        }
    });
})();
