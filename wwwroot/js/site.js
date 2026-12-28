function handleImageFallback(img) {
    if (!img || img.dataset.fallbackApplied === "true") {
        return;
    }

    img.dataset.fallbackApplied = "true";
    img.onerror = null;
    img.classList.add("d-none");

    var mode = img.dataset.fallbackMode || "card";

    if (mode === "hero") {
        var hero = img.closest(".gr-hero, .gr-city-banner");
        if (hero) {
            hero.classList.add("hero-no-photo");
        }
        return;
    }

    var container = img.parentElement;
    if (!container) {
        return;
    }

    if (mode === "thumb") {
        var thumbFallback = document.createElement("div");
        thumbFallback.className = "gr-thumb-fallback";
        thumbFallback.textContent = "Görsel";
        container.appendChild(thumbFallback);
        return;
    }

    var title = img.dataset.fallbackTitle || img.alt || "GeziRotam";
    var fallback = document.createElement("div");
    fallback.className = "gr-photo-fallback";

    var titleEl = document.createElement("div");
    titleEl.className = "gr-photo-fallback-title";
    titleEl.textContent = title;

    var noteEl = document.createElement("div");
    noteEl.className = "gr-photo-fallback-note";
    noteEl.textContent = "Fotoğraf yakında eklenecek";

    fallback.appendChild(titleEl);
    fallback.appendChild(noteEl);
    container.appendChild(fallback);
}

function showNotice(message, isError) {
    var host = document.getElementById("grApiNoticeHost");
    if (!host || !message) {
        return;
    }
    host.innerHTML = "";
    var alertEl = document.createElement("div");
    alertEl.className = isError ? "gr-alert gr-alert-error mb-4" : "gr-alert mb-4";
    alertEl.setAttribute("role", isError ? "alert" : "status");
    alertEl.textContent = message;
    host.appendChild(alertEl);
}

function escapeHtml(text) {
    var div = document.createElement("div");
    div.textContent = text == null ? "" : String(text);
    return div.innerHTML;
}

function formatFee(fee) {
    var num = Number(fee || 0);
    if (num <= 0) {
        return "Ücretsiz";
    }
    return num.toLocaleString("tr-TR", { maximumFractionDigits: 0 }) + " TL";
}

function initFallbackImages(root) {
    var scope = root || document;
    var images = scope.querySelectorAll("img[data-fallback-img]");
    images.forEach(function (img) {
        if (img.complete && img.naturalWidth === 0) {
            handleImageFallback(img);
        }
    });
}

function buildPlaceCardHtml(place, isAuthenticated, isInRoute, currentUrl) {
    var actionHtml = "";
    if (isAuthenticated) {
        if (isInRoute) {
            actionHtml = '<a href="/Routes" class="btn btn-sm btn-gr-subtle w-100">Rotanızda – Rotayı Gör</a>';
        } else {
            actionHtml =
                '<form action="/Routes/Add" method="post" class="m-0" data-api-add-route="' + place.placeID + '">' +
                '<input type="hidden" name="placeId" value="' + place.placeID + '" />' +
                '<button type="submit" class="btn btn-sm btn-gr-accent w-100">Rotama Ekle (+)</button>' +
                '</form>';
        }
    } else {
        actionHtml =
            '<a href="/Account/Login?returnUrl=' + encodeURIComponent(currentUrl) + '" class="btn btn-sm btn-gr-accent w-100">Rotama Ekle (+)</a>';
    }

    return (
        '<div class="col">' +
        '<article class="gr-card h-100">' +
        '<div class="gr-card-media">' +
        '<img src="' + escapeHtml(place.imageUrl) + '" alt="' + escapeHtml(place.placeName) + '" class="gr-card-img" data-fallback-img data-fallback-title="' + escapeHtml(place.placeName) + '" onerror="handleImageFallback(this)" />' +
        '</div>' +
        '<div class="gr-card-body">' +
        '<div class="d-flex justify-content-between align-items-center mb-2">' +
        '<span class="gr-tag">' + escapeHtml(place.category) + '</span>' +
        '<span class="gr-fee">' + escapeHtml(formatFee(place.entranceFee)) + '</span>' +
        '</div>' +
        '<h3 class="gr-card-title">' + escapeHtml(place.placeName) + '</h3>' +
        '<p class="gr-card-text">' + escapeHtml(place.description) + '</p>' +
        '<p class="gr-meta-line"><strong>Adres:</strong> ' + escapeHtml(place.address) + '</p>' +
        '<div class="mt-auto pt-2">' + actionHtml + '</div>' +
        '</div>' +
        '</article>' +
        '</div>'
    );
}

function renderRouteStops(routeData) {
    var container = document.getElementById("grRouteList");
    var summary = document.getElementById("grRouteSummary");
    var countEl = document.getElementById("grRouteCount");
    var feeEl = document.getElementById("grRouteTotalFee");

    if (!container) {
        return;
    }

    var stops = routeData.stops || [];
    if (countEl) {
        countEl.textContent = String(routeData.count || 0);
    }
    if (feeEl) {
        feeEl.textContent = formatFee(routeData.totalFee || 0);
    }

    if (stops.length === 0) {
        if (summary) {
            summary.classList.add("d-none");
        }
        container.innerHTML =
            '<div class="gr-panel text-center py-5">' +
            '<h2 class="h5 mb-2">Gezi rotanızda henüz durak bulunmuyor</h2>' +
            '<p class="text-muted mb-4">Şehir sayfalarından beğendiğiniz mekanları ekleyerek kendi rotanızı planlamaya başlayın.</p>' +
            '<a href="/" class="btn btn-gr-primary">Şehirleri Keşfet</a>' +
            '</div>';
        return;
    }

    if (summary) {
        summary.classList.remove("d-none");
    }

    var html = stops.map(function (stop, idx) {
        var isFirst = idx === 0;
        var isLast = idx === stops.length - 1;
        var feeHtml = stop.category !== "Restoran"
            ? '<span class="gr-fee">' + escapeHtml(formatFee(stop.entranceFee)) + '</span>'
            : '';

        return (
            '<article class="gr-stop-card">' +
            '<div class="row g-0 align-items-stretch">' +
            '<div class="col-md-4 col-lg-3">' +
            '<div class="gr-stop-media h-100">' +
            '<img src="' + escapeHtml(stop.imageUrl) + '" alt="' + escapeHtml(stop.placeName) + '" class="gr-card-img h-100" data-fallback-img data-fallback-title="' + escapeHtml(stop.placeName) + '" onerror="handleImageFallback(this)" />' +
            '</div>' +
            '</div>' +
            '<div class="col-md-8 col-lg-9">' +
            '<div class="p-3 p-md-4 d-flex flex-column h-100">' +
            '<div class="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-2">' +
            '<div class="d-flex flex-wrap align-items-center gap-2">' +
            '<span class="gr-stop-badge">' + (idx + 1) + '. Durak</span>' +
            '<span class="gr-tag">' + escapeHtml(stop.category) + '</span>' +
            '<a href="/Cities/Details/' + stop.cityID + '" class="small text-muted">' + escapeHtml(stop.cityName) + '</a>' +
            '</div>' +
            feeHtml +
            '</div>' +
            '<h2 class="h5 fw-semibold mb-2">' + escapeHtml(stop.placeName) + '</h2>' +
            '<p class="gr-card-text mb-2">' + escapeHtml(stop.description) + '</p>' +
            '<p class="gr-meta-line mb-3"><strong>Adres:</strong> ' + escapeHtml(stop.address) + '</p>' +
            '<div class="mt-auto pt-2 d-flex flex-wrap justify-content-between align-items-center gap-2 border-top" style="border-color: var(--gr-border) !important;">' +
            '<div class="d-flex gap-2">' +
            '<form action="/Routes/MoveUp" method="post" class="m-0" data-api-move-route="' + stop.routeID + '" data-api-direction="UP">' +
            '<button type="submit" class="btn btn-sm btn-gr-subtle"' + (isFirst ? ' disabled' : '') + '>&uarr; Yukarı Taşı</button>' +
            '</form>' +
            '<form action="/Routes/MoveDown" method="post" class="m-0" data-api-move-route="' + stop.routeID + '" data-api-direction="DOWN">' +
            '<button type="submit" class="btn btn-sm btn-gr-subtle"' + (isLast ? ' disabled' : '') + '>&darr; Aşağı Taşı</button>' +
            '</form>' +
            '</div>' +
            '<form action="/Routes/Remove" method="post" class="m-0" data-api-remove-route="' + stop.routeID + '">' +
            '<button type="submit" class="btn btn-sm btn-outline-danger">Rotadan Çıkar</button>' +
            '</form>' +
            '</div>' +
            '</div>' +
            '</div>' +
            '</div>' +
            '</article>'
        );
    }).join("");

    container.innerHTML = html;
    initFallbackImages(container);
}

document.addEventListener("DOMContentLoaded", function () {
    initFallbackImages(document);

    // 1. Şehir detayında kategori filtreleme -> GET /api/cities/{id}?category=...
    document.addEventListener("click", async function (event) {
        var filterLink = event.target.closest("a[data-api-filter-city]");
        if (!filterLink) {
            return;
        }

        event.preventDefault();
        var cityId = filterLink.dataset.apiFilterCity;
        var category = filterLink.dataset.apiCategory || "Tümü";
        var grid = document.getElementById("grPlacesGrid");
        if (!grid) {
            window.location.href = filterLink.href;
            return;
        }

        try {
            var url = "/api/cities/" + encodeURIComponent(cityId) +
                (category && category !== "Tümü" ? "?category=" + encodeURIComponent(category) : "");
            var response = await fetch(url, { headers: { "Accept": "application/json" } });
            if (!response.ok) {
                window.location.href = filterLink.href;
                return;
            }

            var data = await response.json();
            var routeIds = new Set(data.userRoutePlaceIds || []);
            var currentUrl = window.location.pathname + (category !== "Tümü" ? "?category=" + encodeURIComponent(category) : "");

            document.querySelectorAll("a[data-api-filter-city]").forEach(function (btn) {
                var active = btn.dataset.apiCategory === category;
                btn.classList.toggle("btn-gr-primary", active);
                btn.classList.toggle("btn-gr-outline", !active);
            });

            if (!data.places || data.places.length === 0) {
                grid.className = "";
                grid.innerHTML =
                    '<div class="gr-panel text-center py-4">' +
                    '<p class="text-muted mb-3">Bu kategoride listelenecek mekan bulunamadı.</p>' +
                    '<a href="/Cities/Details/' + cityId + '" class="btn btn-sm btn-gr-outline" data-api-filter-city="' + cityId + '" data-api-category="Tümü">Tüm Mekanları Göster</a>' +
                    '</div>';
            } else {
                grid.className = "row row-cols-1 row-cols-md-2 row-cols-lg-3 g-4";
                grid.innerHTML = data.places.map(function (place) {
                    return buildPlaceCardHtml(place, data.isAuthenticated, routeIds.has(place.placeID), currentUrl);
                }).join("");
                initFallbackImages(grid);
            }

            if (window.history && window.history.replaceState) {
                window.history.replaceState(null, "", currentUrl);
            }
        } catch (err) {
            window.location.href = filterLink.href;
        }
    });

    // 2. Rotaya ekleme, durak taşıma/silme ve Yönetim Paneli API aksiyonları
    document.addEventListener("submit", async function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement)) {
            return;
        }

        // Rotama Ekle (+) -> POST /api/routes (Stored Procedure çağırır)
        if (form.dataset.apiAddRoute) {
            event.preventDefault();
            var placeId = parseInt(form.dataset.apiAddRoute, 10);
            var btn = form.querySelector("button[type='submit']");
            if (btn) {
                btn.disabled = true;
            }

            try {
                var res = await fetch("/api/routes", {
                    method: "POST",
                    headers: { "Content-Type": "application/json", "Accept": "application/json" },
                    body: JSON.stringify({ placeId: placeId })
                });

                if (res.status === 401) {
                    window.location.href = "/Account/Login?returnUrl=" + encodeURIComponent(window.location.pathname + window.location.search);
                    return;
                }

                var payload = await res.json();
                if (res.ok || res.status === 409) {
                    var link = document.createElement("a");
                    link.href = "/Routes";
                    link.className = "btn btn-sm btn-gr-subtle w-100";
                    link.textContent = "Rotanızda – Rotayı Gör";
                    form.replaceWith(link);
                    showNotice(payload.message || "Gezi rotanız güncellendi.", false);
                } else {
                    if (btn) btn.disabled = false;
                    showNotice(payload.message || "İşlem tamamlanamadı.", true);
                }
            } catch (err) {
                if (btn) btn.disabled = false;
                form.submit();
            }
            return;
        }

        // Durak Yukarı / Aşağı Taşı -> PUT /api/routes/{id}/move (Stored Procedure çağırır)
        if (form.dataset.apiMoveRoute) {
            event.preventDefault();
            var routeId = parseInt(form.dataset.apiMoveRoute, 10);
            var direction = form.dataset.apiDirection || "UP";

            try {
                var moveRes = await fetch("/api/routes/" + routeId + "/move", {
                    method: "PUT",
                    headers: { "Content-Type": "application/json", "Accept": "application/json" },
                    body: JSON.stringify({ direction: direction })
                });
                if (moveRes.ok) {
                    var routeData = await moveRes.json();
                    renderRouteStops(routeData);
                } else {
                    var moveErr = await moveRes.json();
                    showNotice(moveErr.message || "Durak sırası güncellenemedi.", true);
                }
            } catch (err) {
                form.submit();
            }
            return;
        }

        // Durak Rotadan Çıkar -> DELETE /api/routes/{id} (AFTER DELETE Trigger çalıştırır)
        if (form.dataset.apiRemoveRoute) {
            event.preventDefault();
            var delRouteId = parseInt(form.dataset.apiRemoveRoute, 10);

            try {
                var delRes = await fetch("/api/routes/" + delRouteId, {
                    method: "DELETE",
                    headers: { "Accept": "application/json" }
                });
                if (delRes.ok) {
                    var delData = await delRes.json();
                    if (delData.route) {
                        renderRouteStops(delData.route);
                    }
                    showNotice(delData.message || "Durak rotanızdan çıkarıldı.", false);
                } else {
                    var delErr = await delRes.json();
                    showNotice(delErr.message || "Durak çıkarılamadı.", true);
                }
            } catch (err) {
                form.submit();
            }
            return;
        }

        // Admin: Mekan Pasife Al / Aktif Et -> PATCH /api/places/{id}/toggle-status
        if (form.dataset.apiTogglePlace) {
            event.preventDefault();
            var togglePlaceId = parseInt(form.dataset.apiTogglePlace, 10);
            var toggleBtn = form.querySelector("button[type='submit']");
            if (toggleBtn) toggleBtn.disabled = true;

            try {
                var tRes = await fetch("/api/places/" + togglePlaceId + "/toggle-status", {
                    method: "PATCH",
                    headers: { "Accept": "application/json" }
                });
                var tData = await tRes.json();
                if (tRes.ok) {
                    var row = form.closest("tr");
                    if (row) {
                        row.classList.toggle("opacity-75", !tData.isActive);
                        var statusBadge = row.querySelector("[data-place-status]");
                        if (statusBadge) {
                            statusBadge.className = tData.isActive ? "gr-status-active" : "gr-status-passive";
                            statusBadge.textContent = tData.isActive ? "Aktif" : "Pasif";
                        }
                    }
                    if (toggleBtn) {
                        toggleBtn.disabled = false;
                        toggleBtn.className = tData.isActive ? "btn btn-sm btn-gr-subtle" : "btn btn-sm btn-gr-primary";
                        toggleBtn.textContent = tData.isActive ? "Pasife Al" : "Aktif Et";
                    }
                    showNotice(tData.message, false);
                } else {
                    if (toggleBtn) toggleBtn.disabled = false;
                    showNotice(tData.message || "Durum güncellenemedi.", true);
                }
            } catch (err) {
                if (toggleBtn) toggleBtn.disabled = false;
                form.submit();
            }
            return;
        }

        // Admin: Yemek Sil -> DELETE /api/foods/{id}
        if (form.dataset.apiDeleteFood) {
            event.preventDefault();
            if (!window.confirm("Bu yemek kaydını silmek istediğinize emin misiniz?")) {
                return;
            }
            var deleteFoodId = parseInt(form.dataset.apiDeleteFood, 10);

            try {
                var fRes = await fetch("/api/foods/" + deleteFoodId, {
                    method: "DELETE",
                    headers: { "Accept": "application/json" }
                });
                var fData = await fRes.json();
                if (fRes.ok) {
                    var foodRow = form.closest("tr");
                    if (foodRow) {
                        foodRow.remove();
                    }
                    showNotice(fData.message || "Yemek kaydı silindi.", false);
                } else {
                    showNotice(fData.message || "Kayıt silinemedi.", true);
                }
            } catch (err) {
                form.submit();
            }
        }
    });
});
