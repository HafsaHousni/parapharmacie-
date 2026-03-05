// ====================== RECHERCHE ======================
const icon = document.getElementById("searchIcon");
const input = document.getElementById("searchInput");
const results = document.getElementById("searchResults");

icon.addEventListener("click", () => {
    if (input.style.width === "0px" || input.style.width === "") {
        input.style.width = "220px";
        input.style.opacity = "1";
        input.focus();
    } else {
        input.style.width = "0";
        input.style.opacity = "0";
        results.style.display = "none";
        input.value = "";
    }
});

input.addEventListener("keyup", function () {
    const term = this.value.trim();

    if (term.length < 1) {
        results.style.display = "none";
        return;
    }

    fetch(`/Produits/Search?term=${encodeURIComponent(term)}`)
        .then(res => res.json())
        .then(data => {
            results.innerHTML = "";

            if (data.length === 0) {
                results.style.display = "none";
                return;
            }

            data.forEach(p => {
                const div = document.createElement("div");
                div.className = "d-flex align-items-center p-2 border-bottom search-item";

                div.innerHTML = `
                    <img src="${p.image}" style="width:45px;height:45px;object-fit:cover;border-radius:6px;margin-right:10px">
                    <div>
                        <div class="fw-bold">${p.nom}</div>
                        <div class="text-success">${p.prix} DH</div>
                    </div>
                `;

                div.onclick = () => {
                    window.location.href = `/Produits/Details/${p.id}`;
                };

                results.appendChild(div);
            });

            results.style.display = "block";
        });
});

// Cacher si clic ailleurs
document.addEventListener("click", function (e) {
    if (!icon.contains(e.target) &&
        !input.contains(e.target) &&
        !results.contains(e.target)) {
        results.style.display = "none";
        input.style.width = "0";
        input.style.opacity = "0";
    }
});


// ====================== MENU BURGER ======================
const menuToggle = document.getElementById('menuToggle'); // ☰
const sideMenu = document.getElementById('sideMenu');
const menuOverlay = document.getElementById('menuOverlay');
const closeMenu = document.getElementById('closeMenu');

// Ouvrir le menu
menuToggle.addEventListener('click', () => {
    sideMenu.classList.add('active');
    menuOverlay.classList.add('active');
});

// Fermer le menu via overlay ou croix
menuOverlay.addEventListener('click', () => {
    sideMenu.classList.remove('active');
    menuOverlay.classList.remove('active');
});
closeMenu.addEventListener('click', () => {
    sideMenu.classList.remove('active');
    menuOverlay.classList.remove('active');
});

// Sous-menus dynamiques
const menuItems = document.querySelectorAll('.menu-item.has-sub .menu-title');
menuItems.forEach(item => {
    item.addEventListener('click', () => {
        const parent = item.parentElement;
        parent.classList.toggle('open'); // active la rotation de la flèche et ouvre le submenu
    });
});
