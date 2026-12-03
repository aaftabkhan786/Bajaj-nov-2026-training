let currentPage = 1;
let pageSize = 8;
let searchTimer;

async function loadProducts(pageNumber = 1) {

    const filters = getFilters();

    const params = new URLSearchParams({
        pageNumber: pageNumber,
        pageSize: pageSize
    });

    // Add non-empty filters
    for (const key in filters) {

        if (filters[key] !== "") {
            params.append(key, filters[key]);
        }
    }

    try {

        const response = await fetch(
            `/Home/GetFilteredProducts?${params}`
        );

        if (!response.ok) {
            throw new Error(`HTTP Error: ${response.status}`);
        }

        const data = await response.json();

        currentPage = data.pageNumber;

        renderProducts(data.items);

        renderPagination(data);


    } catch (error) {

        console.error("Error loading products:", error);
        const container = document.getElementById("productContainer");
        if (container) {
            container.innerHTML = '<p class="text-center text-danger py-5">Products could not be loaded. Please try again.</p>';
        }
    }
}
document.addEventListener("DOMContentLoaded", function () {

    document.getElementById("search")
        .addEventListener("input", function () {

            clearTimeout(searchTimer);

            searchTimer = setTimeout(function () {

                loadProducts(1);

            }, 500);
        });
    // Initial product loading
    loadProducts(1);

    document.getElementById("sortBy")
        .addEventListener("change", function () {

            loadProducts(1);
        });

    // Apply filters
    document.getElementById("applyFilters")
        .addEventListener("click", function () {

            loadProducts(1);
        });

    // Reset filters
    document.getElementById("resetFilters")
        .addEventListener("click", function () {

            document.getElementById("search").value = "";

            document.getElementById("categoryId").value = "";

            document.getElementById("gender").value = "";

            document.getElementById("minPrice").value = "";

            document.getElementById("maxPrice").value = "";

            document.getElementById("shoeType").value = "";

            document.getElementById("sortBy").value = "";

            loadProducts(1);
        });
});

function renderProducts(products) {

    const container = document.getElementById("productContainer");

    container.replaceChildren();

    if (products.length === 0) {
        container.innerHTML = `
            <p class="text-center text-muted">
                No products found.
            </p>`;
        return;
    }

    products.forEach(p => {

        const finalPrice =
            p.unitPrice - (p.unitPrice * p.discount / 100);

        const column = document.createElement("div");

        column.className = "col-6 col-md-4 col-lg-3 fs-product";

        column.innerHTML = `
            <div class="thumb">

                ${p.discount > 0
                ? `<span class="fs-off">${p.discount}% off</span>`
                : ""}

                <a href="/Products/Home/Details/${p.productId}"
                   class="fs-view">
                    ⤢
                </a>

                <a href="/Carts/Home/AddToCart?productId=${p.productId}"
                   class="fs-view fs-cart">
                    👜
                </a>

                <img loading="lazy" />

            </div>

            <div class="mt-2 px-1">

                <small class="text-muted product-category"></small>

                <a href="/Products/Home/Details/${p.productId}"
                   class="d-block fw-semibold text-dark
                          text-decoration-none product-name">
                </a>

                <div class="fw-semibold">

                    $${finalPrice.toFixed(2)}

                    ${p.discount > 0
                ? `<span class="fs-old">
                            $${p.unitPrice.toFixed(2)}
                           </span>`
                : ""}

                </div>

            </div>
        `;

        const image = column.querySelector("img");

        image.src = getProductImage(p.picture);
        image.alt = p.productName;
        image.decoding = "async";

        column.querySelector(".product-name")
            .textContent = p.productName;

        column.querySelector(".product-category")
            .textContent = p.categoryName || "";

        container.appendChild(column);
    });
} function renderPagination(data) {

    const container = document.getElementById(
        "paginationContainer"
    );

    container.replaceChildren();

    if (data.totalPages <= 1) {
        return;
    }

    // Previous button
    createPageButton(
        "Previous",
        data.pageNumber - 1,
        !data.hasPreviousPage
    );

    // Page number buttons
    for (let i = 1; i <= data.totalPages; i++) {

        createPageButton(
            i,
            i,
            false,
            i === data.pageNumber
        );
    }

    // Next button
    createPageButton(
        "Next",
        data.pageNumber + 1,
        !data.hasNextPage
    );
}
function createPageButton(
    text,
    pageNumber,
    disabled = false,
    active = false
) {
    const container = document.getElementById(
        "paginationContainer"
    );

    const li = document.createElement("li");
    li.className = "page-item";

    if (disabled) {
        li.classList.add("disabled");
    }

    if (active) {
        li.classList.add("active");
    }

    const button = document.createElement("button");

    button.className = "page-link";
    button.type = "button";
    button.textContent = text;
    button.disabled = disabled || active;

    button.addEventListener("click", function () {
        loadProducts(pageNumber);
    });

    li.appendChild(button);

    container.appendChild(li);
}

function getFilters() {

    return {
        search: document.getElementById("search").value.trim(),

        categoryId: document.getElementById("categoryId").value,

        gender: document.getElementById("gender").value,

        minPrice: document.getElementById("minPrice").value,

        maxPrice: document.getElementById("maxPrice").value,

        shoeType: document.getElementById("shoeType").value.trim(),

        sortBy: document.getElementById("sortBy").value
    };
}
function getProductImage(picture) {

    if (!picture || picture.trim() === "") {
        return "/images/no-image.png";
    }

    if (picture.startsWith("http://") ||
        picture.startsWith("https://")) {
        return picture;
    }

    if (picture.startsWith("~/")) {
        return picture.substring(1);
    }

    if (picture.startsWith("/")) {
        return picture;
    }

    return "/" + picture;
}