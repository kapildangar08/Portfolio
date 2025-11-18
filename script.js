const navToggle = document.querySelector(".nav__toggle");
const navLinks = document.querySelector(".nav__links");
const currentYearEl = document.getElementById("current-year");

if (navToggle && navLinks) {
  navToggle.addEventListener("click", () => {
    navLinks.classList.toggle("is-open");
    navToggle.setAttribute(
      "aria-expanded",
      navLinks.classList.contains("is-open")
    );
  });

  navLinks.addEventListener("click", (event) => {
    const target = event.target;
    if (target instanceof HTMLAnchorElement && navLinks.classList.contains("is-open")) {
      navLinks.classList.remove("is-open");
      navToggle.setAttribute("aria-expanded", "false");
    }
  });
}

if (currentYearEl) {
  currentYearEl.textContent = `${new Date().getFullYear()}`;
}

const revealElements = document.querySelectorAll(".reveal");

const observer = new IntersectionObserver(
  (entries) => {
    entries.forEach((entry) => {
      if (entry.isIntersecting) {
        entry.target.classList.add("reveal--visible");
        observer.unobserve(entry.target);
      }
    });
  },
  {
    threshold: 0.15,
    rootMargin: "0px 0px -40px 0px",
  }
);

revealElements.forEach((el) => observer.observe(el));

const navObserver = new IntersectionObserver(
  (entries) => {
    entries.forEach((entry) => {
      if (entry.target.id === "home") {
        document.body.classList.toggle("nav-overlay", !entry.isIntersecting);
      }
    });
  },
  {
    threshold: 0.1,
  }
);

const homeSection = document.getElementById("home");
if (homeSection) {
  navObserver.observe(homeSection);
}


