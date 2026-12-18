$(document).ready(function () {

    // Обработка нажатия на кнопки пейджера.
    // Делегирование нужно, потому что пейджер обновляется через AJAX.
    $(document).on("click", "#product-list .page-link", function (event) {

        event.preventDefault();

        const url = $(this).attr("href");

        if (!url || url === "#") {
            return;
        }

        $("#product-list").load(url, function (response, status) {

            if (status === "error") {
                console.error("Не удалось загрузить страницу каталога.");
            }
        });

        // Обновляем адресную строку без полной перезагрузки.
        window.history.pushState({}, "", url);
    });

});