(() => {
    function initializeCarousel() {
        const carousel = document.querySelector("[data-fashion-carousel]");
        if (!carousel) return;

        const slides = [...carousel.querySelectorAll(".fh-slide")];
        const dots = [...carousel.querySelectorAll(".fh-dots button")];
        const status = carousel.querySelector(".fh-slide-status");

        if (slides.length < 2) return;

        let active = slides.findIndex(slide =>
            slide.classList.contains("is-active")
        );

        if (active < 0) active = 0;

        function showSlide(index) {
            active = (index + slides.length) % slides.length;

            slides.forEach((slide, i) => {
                slide.classList.toggle("is-active", i === active);
                slide.setAttribute(
                    "aria-hidden",
                    i === active ? "false" : "true"
                );
            });

            dots.forEach((dot, i) => {
                dot.classList.toggle("is-active", i === active);
                dot.setAttribute(
                    "aria-current",
                    i === active ? "true" : "false"
                );
            });

            if (status?.firstChild) {
                status.firstChild.textContent =
                    String(active + 1).padStart(2, "0") + " ";
            }
        }

        carousel.querySelector(".fh-prev")
            ?.addEventListener("click", () => showSlide(active - 1));

        carousel.querySelector(".fh-next")
            ?.addEventListener("click", () => showSlide(active + 1));

        dots.forEach((dot, i) => {
            dot.addEventListener("click", () => showSlide(i));
        });

        // Automatically advance slides; hover does not pause the timer.
        setInterval(() => showSlide(active + 1), 4500);
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initializeCarousel);
    } else {
        initializeCarousel();
    }
})();