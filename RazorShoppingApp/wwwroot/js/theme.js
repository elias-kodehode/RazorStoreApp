const themeToggle = document.getElementById("theme-toggle")
const themeIcon = document.getElementById("theme-icon")
const themeLabel = document.getElementById("theme-label")

function setTheme(theme) {
    document.documentElement.setAttribute("data-bs-theme", theme)
    localStorage.setItem("theme", theme)

    const isDark = theme === "dark"

    themeIcon.className = isDark ? "bi bi-sun" : "bi bi-moon-stars"
    const label = isDark ? "Switch to light mode" : "Switch to dark mode"

    themeLabel.textContent = label
    themeToggle.title = label
    themeToggle.setAttribute("aria-label", label)
}

themeToggle.addEventListener("click", () => {
    const currentTheme = document.documentElement.getAttribute("data-bs-theme")

    const newTheme = currentTheme === "dark" ? "light" : "dark"

    setTheme(newTheme)
})

setTheme(document.documentElement.getAttribute("data-bs-theme"))