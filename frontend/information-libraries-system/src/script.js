const themeToggle = document.querySelector(".theme-toggle");
const savedTheme = localStorage.getItem("theme");

document.documentElement.dataset.theme = savedTheme === "dark" ? "dark" : "light";

function updateThemeButton() {
  const isDark = document.documentElement.dataset.theme === "dark";
  if (themeToggle) {
    themeToggle.textContent = isDark ? "Світла тема" : "Темна тема";
    themeToggle.setAttribute("aria-pressed", String(isDark));
  }
}

updateThemeButton();
if (themeToggle) {
  themeToggle.addEventListener("click", () => {
    const isDark = document.documentElement.dataset.theme !== "dark";
    document.documentElement.dataset.theme = isDark ? "dark" : "light";
    localStorage.setItem("theme", isDark ? "dark" : "light");
    updateThemeButton();
  });
}
