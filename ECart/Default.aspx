 
<%@ Page Title="E-Cart Dashboard" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs"
    Inherits="ECart._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .ec-toast {
            position: fixed;
            top: 22px;
            right: 22px;
            z-index: 999999;
            display: flex;
            align-items: center;
            gap: 13px;
            width: min(380px, calc(100% - 32px));
            padding: 16px 19px;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 13px;
            box-shadow: 0 12px 35px rgba(15, 23, 42, 0.18);
            opacity: 0;
            visibility: hidden;
            transform: translateY(-12px);
            transition: opacity .25s ease, transform .25s ease,
                        visibility .25s ease;
            pointer-events: none;
        }

        .ec-toast.ec-toast-show {
            opacity: 1;
            visibility: visible;
            transform: translateY(0);
        }

        .ec-toast-icon {
            flex-shrink: 0;
            width: 39px;
            height: 39px;
            border-radius: 50%;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
            font-weight: 700;
            background: #dcfce7;
            color: #16a34a;
        }

        .ec-toast-content {
            min-width: 0;
        }

        .ec-toast-content strong {
            display: block;
            color: #172554;
            font-size: 15px;
            font-weight: 700;
            margin-bottom: 3px;
        }

        .ec-toast-message {
            display: block;
            color: #64748b;
            font-size: 13px;
            line-height: 1.45;
        }

        @media (max-width: 480px) {
            .ec-toast {
                top: 12px;
                right: 12px;
                width: calc(100% - 24px);
            }
        }
    </style>

    <!-- Dark Navy Hero Banner -->
    <section class="ec-hero ec-hero-navy">
        <div class="ec-hero-grid">
            <div>
                <div class="ec-hero-eyebrow ec-hero-eyebrow-dark">
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.4" aria-hidden="true">
                        <polygon points="12 2 15.09 8.26 22 9.27 17 14.14 18.18 21.02 12 17.77 5.82 21.02 7 14.14 2 9.27 8.91 8.26 12 2"></polygon>
                    </svg>
                    Curated Storefront &bull; Fast Delivery
                </div>

                <h1 class="ec-hero-title ec-hero-title-light">
                    Everything You Need, <span>Just a Click Away</span>
                </h1>

                <p class="ec-hero-subtitle ec-hero-subtitle-light">
                    Discover top-rated electronics, fashion, home &amp; kitchen essentials, and books at everyday value with instant stock visibility and secure checkout.
                </p>

                <div class="ec-hero-actions">
                    <a href="#featured-products" class="ec-btn ec-btn-accent ec-btn-pill">
                        <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" aria-hidden="true">
                            <path d="M6 2L3 6v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6l-3-4z"></path>
                            <line x1="3" y1="6" x2="21" y2="6"></line>
                            <path d="M16 10a4 4 0 0 1-8 0"></path>
                        </svg>
                        Shop Now
                    </a>

                    <a href="Cart.aspx" class="ec-btn ec-btn-white-outline ec-btn-pill">
                        <svg width="17" height="17" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" aria-hidden="true">
                            <circle cx="9" cy="21" r="1"></circle>
                            <circle cx="20" cy="21" r="1"></circle>
                            <path d="M1 1h4l2.68 13.39a2 2 0 0 0 2 1.61h9.72a2 2 0 0 0 2-1.61L23 6H6"></path>
                        </svg>
                        View Shopping Cart
                    </a>
                </div>

                <div class="ec-hero-trust ec-hero-trust-light">
                    <span class="ec-hero-trust-item">
                        <span class="ec-hero-trust-check" aria-hidden="true">&#10003;</span>
                        Secure Payment
                    </span>
                    <span class="ec-hero-trust-item">
                        <span class="ec-hero-trust-check" aria-hidden="true">&#10003;</span>
                        Fast Delivery
                    </span>
                    <span class="ec-hero-trust-item">
                        <span class="ec-hero-trust-check" aria-hidden="true">&#10003;</span>
                        Easy Returns
                    </span>
                </div>
            </div>

            <div class="ec-hero-visual">
                <div class="ec-showcase-card ec-showcase-glass">
                    <div class="ec-showcase-topbar">
                        <div class="ec-showcase-dots">
                            <span></span><span></span><span></span>
                        </div>
                        <span class="ec-showcase-pill">E-Cart Verified</span>
                    </div>

                    <h3 style="color:#FFFFFF; font-size:1.25rem; margin-bottom:6px;">Smart Shopping Hub</h3>
                    <p style="color:rgba(255,255,255,0.78); font-size:0.86rem; margin-bottom:18px;">
                        Live inventory, saved delivery addresses, and seamless one-click cart management.
                    </p>

                    <div class="ec-showcase-mini-grid">
                        <div class="ec-showcase-tile">
                            <div class="ec-showcase-tile-label">Categories</div>
                            <div class="ec-showcase-tile-value">4 Curated</div>
                        </div>
                        <div class="ec-showcase-tile">
                            <div class="ec-showcase-tile-label">Shipping</div>
                            <div class="ec-showcase-tile-value">Free &#8377;499+</div>
                        </div>
                        <div class="ec-showcase-tile">
                            <div class="ec-showcase-tile-label">Pricing</div>
                            <div class="ec-showcase-tile-value">Transparent</div>
                        </div>
                        <div class="ec-showcase-tile">
                            <div class="ec-showcase-tile-label">Checkout</div>
                            <div class="ec-showcase-tile-value">100% Safe</div>
                        </div>
                    </div>

                    <div class="ec-showcase-float">
                        <span class="ec-showcase-float-dot" aria-hidden="true"></span>
                        100% Genuine Products
                    </div>
                </div>
            </div>
        </div>
    </section>

    <!-- Category Strip -->
    <div class="ec-category-strip-wrap">
        <div class="ec-category-strip" role="region" aria-label="Shop by Category">

            <asp:Repeater ID="rptCategories" runat="server">
                <ItemTemplate>
                    <button type="button"
                        class="ec-category-card"
                        data-category='<%# GetCategoryKey(Eval("CATEGORY_NAME")) %>'
                        onclick="ecToggleCategory('<%# GetCategoryKey(Eval("CATEGORY_NAME")) %>')">

                        <span class="ec-category-icon" aria-hidden="true">
                            <%# GetCategoryIcon(Eval("CATEGORY_NAME")) %>
                        </span>

                        <span>
                            <span class="ec-category-name d-block">
                                <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("CATEGORY_NAME"))) %>
                            </span>

                            <span class="ec-category-sub">
                                <%# GetCategorySubtitle(Eval("CATEGORY_NAME")) %>
                            </span>
                        </span>
                    </button>
                </ItemTemplate>
            </asp:Repeater>

        </div>
    </div>

    <!-- Value Highlights Bar -->
    <div class="ec-value-bar">
        <div class="ec-value-item">
            <span class="ec-value-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                    <rect x="1" y="3" width="15" height="13" rx="2"></rect>
                    <polygon points="16 8 20 8 23 11 23 16 16 16 16 8"></polygon>
                    <circle cx="5.5" cy="18.5" r="2.5"></circle>
                    <circle cx="18.5" cy="18.5" r="2.5"></circle>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">Free Shipping</p>
                <p class="ec-value-desc">On orders above &#8377;499</p>
            </div>
        </div>

        <div class="ec-value-item">
            <span class="ec-value-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                    <path d="M22 16.92v3a2 2 0 0 1-2.18 2 19.79 19.79 0 0 1-8.63-3.07 19.5 19.5 0 0 1-6-6 19.79 19.79 0 0 1-3.07-8.67A2 2 0 0 1 4.11 2h3a2 2 0 0 1 2 1.72"></path>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">24/7 Support</p>
                <p class="ec-value-desc">Friendly customer care</p>
            </div>
        </div>

        <div class="ec-value-item">
            <span class="ec-value-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                    <path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"></path>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">Secure Payments</p>
                <p class="ec-value-desc">Protected order flow</p>
            </div>
        </div>

        <div class="ec-value-item">
            <span class="ec-value-icon" aria-hidden="true">
                <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
                    <polyline points="20 6 9 17 4 12"></polyline>
                </svg>
            </span>
            <div>
                <p class="ec-value-title">Best Prices</p>
                <p class="ec-value-desc">Everyday value deals</p>
            </div>
        </div>
    </div>

    <!-- Featured Products Section -->
    <section id="featured-products">
        <div class="ec-section-header">
            <div>
                <h2 class="ec-section-title">Featured Products</h2>
                <p class="ec-section-subtitle">
                    Handpicked items ready for instant delivery &bull;
                    <span id="ecVisibleCount" class="fw-semibold" style="color:var(--ec-primary);"></span>
                </p>
            </div>

            <div class="d-flex align-items-center gap-2 flex-wrap">
                <button type="button" id="ecResetFilterBtn"
                    class="ec-btn ec-btn-outline ec-btn-pill"
                    style="display:none; padding:7px 16px; font-size:0.85rem;"
                    onclick="ecResetFilters()">
                    Show All Products
                </button>
            </div>
        </div>

        <asp:UpdatePanel ID="upProducts"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <!-- Toast Notification -->
                <div id="ecToast" class="ec-toast"
                    role="status" aria-live="polite">

                    <div id="ecToastIcon" class="ec-toast-icon">
                        &#10003;
                    </div>

                    <div class="ec-toast-content">
                        <strong id="ecToastTitle">Success!</strong>

                        <asp:Label ID="lblProductMessage" runat="server"
                            CssClass="ec-toast-message" />
                    </div>
                </div>

                <asp:Repeater ID="rptProducts" runat="server"
                    OnItemCommand="rptProducts_ItemCommand">

                    <HeaderTemplate>
                        <div class="ec-products-grid" id="ecProductsGrid">
                    </HeaderTemplate>

                    <ItemTemplate>
                        <article class="ec-product-card"
                            data-product-text='<%# (Convert.ToString(Eval("PRODUCT_NAME")) + " " + Convert.ToString(Eval("DESCRIPTION")) + " " + Convert.ToString(Eval("CATEGORY_NAME"))).ToLowerInvariant() %>'
                            data-category='<%# GetCategoryKey(Eval("CATEGORY_NAME")) %>'>

                            <a href='<%# "ProductDetails.aspx?id=" + Eval("PRODUCT_ID") %>'
                                class="ec-product-img-box"
                                aria-label='<%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>'>

                                <asp:Image ID="imgProduct" runat="server"
                                    ImageUrl='<%# Eval("IMAGE_URL") %>'
                                    AlternateText='<%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>'
                                    Visible='<%# !string.IsNullOrEmpty(Convert.ToString(Eval("IMAGE_URL"))) %>'
                                    onerror="this.style.display='none'; var ph = this.parentNode.querySelector('.ec-img-placeholder'); if(ph) ph.style.display='inline-flex';" />

                                <span class="ec-img-placeholder" aria-hidden="true"
                                    style="display:none; color:#94A3B8;">
                                    <svg width="44" height="44" viewBox="0 0 24 24"
                                        fill="none" stroke="currentColor" stroke-width="1.5">
                                        <rect x="3" y="3" width="18" height="18" rx="2"></rect>
                                        <circle cx="8.5" cy="8.5" r="1.5"></circle>
                                        <polyline points="21 15 16 10 5 21"></polyline>
                                    </svg>
                                </span>
                            </a>

                            <div class="ec-product-meta-row">
                                <span class="ec-cat-chip">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("CATEGORY_NAME"))) %>
                                </span>

                                <span class='<%# GetStockBadgeCss(Eval("STOCK_QUANTITY")) %>'>
                                    <%# GetStockBadgeText(Eval("STOCK_QUANTITY")) %>
                                </span>
                            </div>

                            <h3 class="ec-product-title">
                                <a href='<%# "ProductDetails.aspx?id=" + Eval("PRODUCT_ID") %>'
                                    class="ec-product-title-link">
                                    <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("PRODUCT_NAME"))) %>
                                </a>
                            </h3>

                            <p class="ec-product-desc">
                                <%# HttpUtility.HtmlEncode(Convert.ToString(Eval("DESCRIPTION"))) %>
                            </p>

                            <div class="ec-product-footer">
                                <div class="ec-product-price-row">
                                    <p class="ec-price">&#8377;<%# Eval("PRICE", "{0:N2}") %></p>
                                    <span class="ec-product-free-ship">Free Delivery &#8377;499+</span>
                                </div>

                                <asp:Button ID="btnAddToCart" runat="server"
                                    Text="Add to Cart"
                                    CssClass="ec-cart-btn"
                                    CommandName="AddToCart"
                                    CommandArgument='<%# Eval("PRODUCT_ID") %>' />

                                <asp:LinkButton ID="btnAddToWishlist" runat="server"
                                    Text="&#9825; Add to Wishlist"
                                    CssClass="ec-btn ec-btn-outline ec-btn-pill mt-2"
                                    CommandName="AddToWishlist"
                                    CommandArgument='<%# Eval("PRODUCT_ID") %>'
                                    CausesValidation="false" />
                            </div>

                        </article>
                    </ItemTemplate>

                    <FooterTemplate>
                        </div>
                    </FooterTemplate>

                </asp:Repeater>

            </ContentTemplate>
        </asp:UpdatePanel>

        <div id="ecNoFilterMatch" class="ec-card text-center mt-4"
            style="display:none;">
            <p class="mb-2 fw-bold" style="color:var(--ec-primary-dark);">
                No matching products found.
            </p>
            <p class="text-muted mb-3" style="font-size:0.9rem;">
                Try clearing your search or selecting a different category.
            </p>
            <button type="button" class="ec-btn ec-btn-primary ec-btn-pill"
                onclick="ecResetFilters()">
                Reset Filter
            </button>
        </div>
    </section>

    <script>
        (function () {
            document.querySelectorAll('.ec-product-img-box').forEach(function (box) {
                var img = box.querySelector('img');
                if (!img || !img.getAttribute('src')) {
                    var ph = box.querySelector('.ec-img-placeholder');
                    if (ph) ph.style.display = 'inline-flex';
                }
            });

            var activeCategory = '';
            var globalSearch = document.getElementById('ecGlobalSearch');

            function syncCategoryButtons() {
                document.querySelectorAll('.ec-category-card').forEach(function (btn) {
                    var cat = btn.getAttribute('data-category') || '';
                    btn.classList.toggle('active', cat === activeCategory && activeCategory !== '');
                });
            }

            window.ecFilterProducts = function (query) {
                var term = (query || '').toLowerCase();
                var cards = document.querySelectorAll('#ecProductsGrid .ec-product-card');
                var visibleCount = 0;

                cards.forEach(function (card) {
                    var text = (card.getAttribute('data-product-text') || '').toLowerCase();
                    var category = (card.getAttribute('data-category') || '').toLowerCase();

                    var matchesSearch = !term || text.indexOf(term) !== -1;
                    var matchesCat = !activeCategory || category === activeCategory;

                    var show = matchesSearch && matchesCat;
                    card.style.display = show ? 'flex' : 'none';
                    if (show) visibleCount++;
                });

                var countEl = document.getElementById('ecVisibleCount');
                if (countEl) {
                    countEl.textContent = visibleCount + ' product' + (visibleCount === 1 ? '' : 's') + ' shown';
                }

                var emptyBox = document.getElementById('ecNoFilterMatch');
                if (emptyBox) {
                    emptyBox.style.display = (cards.length > 0 && visibleCount === 0) ? 'block' : 'none';
                }

                var resetBtn = document.getElementById('ecResetFilterBtn');
                if (resetBtn) {
                    resetBtn.style.display = (term || activeCategory) ? 'inline-flex' : 'none';
                }
            };

            window.ecToggleCategory = function (cat) {
                activeCategory = (activeCategory === cat) ? '' : cat;
                syncCategoryButtons();

                var currentSearch = globalSearch ? globalSearch.value.trim() : '';
                window.ecFilterProducts(currentSearch);

                var prodEl = document.getElementById('featured-products');
                if (prodEl) {
                    prodEl.scrollIntoView({ behavior: 'smooth' });
                }
            };

            window.ecResetFilters = function () {
                activeCategory = '';
                syncCategoryButtons();

                if (globalSearch) {
                    globalSearch.value = '';
                }

                window.ecFilterProducts('');
            };

            var params = new URLSearchParams(window.location.search);
            var q = params.get('q');

            if (q) {
                if (globalSearch) {
                    globalSearch.value = q;
                }
                window.ecFilterProducts(q.trim());
            } else {
                window.ecFilterProducts('');
            }
        })();

        var ecToastTimer = null;

        function showEcToast() {
            var toast = document.getElementById('ecToast');

            if (!toast) return;

            if (ecToastTimer) {
                clearTimeout(ecToastTimer);
            }

            toast.classList.add('ec-toast-show');

            ecToastTimer = setTimeout(function () {
                toast.classList.remove('ec-toast-show');
                ecToastTimer = null;
            }, 2000);
        }

        if (typeof Sys !== 'undefined' &&
            Sys.WebForms &&
            Sys.WebForms.PageRequestManager) {

            Sys.WebForms.PageRequestManager.getInstance()
                .add_endRequest(function () {

                    var currentSearch =
                        document.getElementById('ecGlobalSearch');

                    var searchValue = currentSearch
                        ? currentSearch.value.trim()
                        : '';

                    if (window.ecFilterProducts) {
                        window.ecFilterProducts(searchValue);
                    }

                    document.querySelectorAll('.ec-product-img-box')
                        .forEach(function (box) {
                            var img = box.querySelector('img');

                            if (!img || !img.getAttribute('src')) {
                                var ph = box.querySelector('.ec-img-placeholder');
                                if (ph) ph.style.display = 'inline-flex';
                            }
                        });
                });
        }
    </script>

</asp:Content>
