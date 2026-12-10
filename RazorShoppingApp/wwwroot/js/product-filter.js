document.getElementById("product-filters")
    .addEventListener("submit", function () {
        this.querySelectorAll("input, select").forEach(element => {
            if (element.value === "") {
                element.disabled = true
            }

            if (element.name === "Sorting" && element.value === "Default") {
                element.disabled = true;
            }
        })
    })