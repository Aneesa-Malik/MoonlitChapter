// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

/* MOONLIT CHAPTER - SLIDESHOW AND LIVE CLOCK */

document.addEventListener("DOMContentLoaded", function () {

    // Prevent duplicate initialization
    if (document.documentElement.dataset.moonlitReady === "true") {
        return;
    }

    document.documentElement.dataset.moonlitReady = "true";

    /* AUTOMATIC FULL-PAGE BACKGROUND */

    const firstSlide = document.querySelector(".slide-one");
    const secondSlide = document.querySelector(".slide-two");

    const images = [
        "/images/library1.jpeg",
        "/images/library2.jpeg",
        "/images/library3.jpeg",
        "/images/library4.jpeg",
        "/images/library5.jpeg"
    ];

    if (firstSlide && secondSlide) {

        let currentIndex = 0;
        let firstIsVisible = true;

        firstSlide.style.backgroundImage =
            `url("${images[0]}")`;

        firstSlide.classList.add("active");

        images.forEach(function (path) {
            const image = new Image();
            image.src = path;
        });

        setInterval(function () {

            currentIndex = (currentIndex + 1) % images.length;

            const next = firstIsVisible ? secondSlide : firstSlide;
            const previous = firstIsVisible ? firstSlide : secondSlide;

            next.style.backgroundImage =
                `url("${images[currentIndex]}")`;

            next.classList.add("active");
            previous.classList.remove("active");

            firstIsVisible = !firstIsVisible;

        }, 5000);
    }

    /* LIVE PAKISTAN TIME */

    function updatePakistanClock() {

        const now = new Date();

        const time = new Intl.DateTimeFormat("en-PK", {
            timeZone: "Asia/Karachi",
            hour: "2-digit",
            minute: "2-digit",
            second: "2-digit",
            hour12: true
        });

        const date = new Intl.DateTimeFormat("en-PK", {
            timeZone: "Asia/Karachi",
            weekday: "long",
            day: "numeric",
            month: "long",
            year: "numeric"
        });

        const clockElement = document.getElementById("liveClock");
        const dateElement = document.getElementById("liveDate");

        if (clockElement) {
            clockElement.textContent = time.format(now);
        }

        if (dateElement) {
            dateElement.textContent = date.format(now);
        }
    }

    updatePakistanClock();
    setInterval(updatePakistanClock, 1000);

});
