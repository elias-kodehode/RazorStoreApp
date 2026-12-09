async function showBasket() {
    const response = await fetch('/Basket?handler=Preview')

    if (!response.ok) {
        alert("Could not load basket.");
        return
    }

    if (response.redirected) {
        window.location.href = response.url;
        return;
    }
    const html = await response.text()

    const modalContent = document.getElementById("basketModalContent")
    modalContent.innerHTML = html

    const modal = bootstrap.Modal.getOrCreateInstance(
        document.getElementById("basket-modal")
    )

    modal.show()
}