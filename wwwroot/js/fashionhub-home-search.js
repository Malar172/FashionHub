(() => {
    const section = document.getElementById("homeSearch");
    const results = document.getElementById("fhHomeSearchResults");
    const message = document.getElementById("fhHomeSearchMessage");

    if (!section || !results || !message) return;

    const term = new URLSearchParams(window.location.search)
        .get("q")?.trim().toLowerCase();

    if (!term) return;

    const root = section.dataset.appRoot || "/";

    // Matches the ten cards in your current static Products catalog.
    const products = [
        { name: "Party Dress", category: "dress dresses", image: "partydress.jpg", price: "SEK 399", page: "Dresses" },
        { name: "Fashion Bag", category: "bag bags", image: "slingbag.jpg", price: "SEK 200", page: "Bags" },
        { name: "Classic Shoes", category: "shoe shoes boots", image: "classicboots.jpg", price: "SEK 400", page: "Shoes" },
        { name: "Silk Scarf", category: "scarf accessories", image: "slikscarf.jpg", price: "SEK 120", page: "Accessories" },
        { name: "RayBan Sunglass", category: "sunglasses accessories", image: "Rayban.jpg", price: "SEK 2,999", page: "Accessories" },
        { name: "Leather Jacket", category: "jacket jackets outerwear", image: "jacket.jpg", price: "SEK 799", page: "Jackets" },
        { name: "Classic Jeans", category: "jeans denim", image: "jeans.jpg", price: "SEK 449", page: "Index" },
        { name: "Fashion Sneakers", category: "sneaker sneakers shoes", image: "sneakers.jpg", price: "SEK 599", page: "Shoes" },
        { name: "Luxury Watch", category: "watch watches", image: "watch.jpg", price: "SEK 599", page: "Watches" },
        { name: "Leather Watch", category: "watch watches", image: "leatherwatch.jpg", price: "SEK 999", page: "Watches" }
    ];

    const matches = products.filter(product =>
        `${product.name} ${product.category}`.toLowerCase().includes(term)
    );

    section.hidden = false;
    message.textContent = matches.length
        ? `${matches.length} matching product${matches.length === 1 ? "" : "s"} for “${term}”`
        : `No products found for “${term}”.`;

    for (const product of matches) {
        const card = document.createElement("a");
        card.className = "fh-home-result";
        card.href = `${root}Products/${product.page}`;

        const image = document.createElement("img");
        image.src = `${root}images/products/${product.image}`;
        image.alt = product.name;
        image.loading = "lazy";

        const name = document.createElement("strong");
        name.textContent = product.name;

        const price = document.createElement("span");
        price.textContent = product.price;

        card.append(image, name, price);
        results.append(card);
    }

    const navInput = document.getElementById("fhNavSearchInput");
    if (navInput) navInput.value = new URLSearchParams(window.location.search).get("q") || "";

    section.scrollIntoView({ block: "start" });
})();