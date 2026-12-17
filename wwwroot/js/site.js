// Open / close the menu on small screens
var btnMenu = document.getElementById("btnMenu");
var backdrop = document.getElementById("backdrop");

function toggleMenu() {
    document.body.classList.toggle("menu-open");
}

if (btnMenu) btnMenu.addEventListener("click", toggleMenu);
if (backdrop) backdrop.addEventListener("click", toggleMenu);

// Confirmation before a dangerous action: <button data-confirm="Are you sure?">
document.addEventListener("click", function (e) {
    var button = e.target.closest("[data-confirm]");
    if (button && !confirm(button.getAttribute("data-confirm"))) {
        e.preventDefault();
    }
});

// Shows the chosen photo in the car form: <input type="file" data-preview="#imgId">
var fileInput = document.querySelector("input[data-preview]");
if (fileInput) {
    fileInput.addEventListener("change", function () {
        var img = document.querySelector(fileInput.getAttribute("data-preview"));
        if (img && fileInput.files.length > 0) {
            img.src = URL.createObjectURL(fileInput.files[0]);
        }
    });
}
