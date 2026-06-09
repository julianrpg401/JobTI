(() => {
	const prefersReducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

	document.addEventListener("DOMContentLoaded", () => {
		initMobileNav();
		initScrollProgress();
		initRevealOnScroll(prefersReducedMotion);
		initOfferPanel();
		initNotifDropdown();
		initProfileDropdown();
		initRecruiterPanels();
		initBadgePulse();
		initCounters();
		initPasswordToggles();

		if (!prefersReducedMotion) {
			document.body.classList.add("motion-ready");
			initParallaxFloat();
			initTiltCards();
			initAnimatedBackground();
			initRipple();
			initStaggerReveal();
			initPageFade();
		}

		initInteractiveTransitions(prefersReducedMotion);
	});

	function initMobileNav() {
		const toggle = document.querySelector("[data-nav-toggle]");
		const panel = document.querySelector("[data-mobile-nav]");
		if (!toggle || !panel) {
			return;
		}

		let isOpen = false;

		const setOpen = (openState) => {
			isOpen = openState;
			toggle.setAttribute("aria-expanded", String(isOpen));

			panel.classList.toggle("invisible", !isOpen);
			panel.classList.toggle("opacity-0", !isOpen);

			if (isOpen) {
				panel.style.maxHeight = "75vh";
				panel.style.opacity = "1";
				document.body.classList.add("overflow-hidden");
			} else {
				panel.style.maxHeight = "0px";
				panel.style.opacity = "0";
				document.body.classList.remove("overflow-hidden");
			}
		};

		toggle.addEventListener("click", () => {
			setOpen(!isOpen);
		});

		panel.addEventListener("click", (event) => {
			if (event.target.closest("[data-nav-close]")) {
				setOpen(false);
			}
		});

		document.addEventListener("keydown", (event) => {
			if (event.key === "Escape" && isOpen) {
				setOpen(false);
			}
		});

		window.addEventListener("resize", () => {
			if (window.innerWidth >= 768 && isOpen) {
				setOpen(false);
			}
		});
	}

	function initScrollProgress() {
		const progressBar = document.querySelector("[data-scroll-progress]");
		if (!progressBar) {
			return;
		}

		const update = () => {
			const maxScroll = document.documentElement.scrollHeight - window.innerHeight;
			const ratio = maxScroll > 0 ? Math.min(window.scrollY / maxScroll, 1) : 0;
			progressBar.style.width = `${(ratio * 100).toFixed(2)}%`;
		};

		update();
		window.addEventListener("scroll", update, { passive: true });
		window.addEventListener("resize", update);
	}

	function initRevealOnScroll(disableMotion) {
		const revealItems = Array.from(document.querySelectorAll("[data-reveal]"));
		if (revealItems.length === 0) {
			return;
		}

		if (disableMotion || !("IntersectionObserver" in window)) {
			revealItems.forEach((item) => {
				item.classList.remove("opacity-0", "translate-y-4");
				item.classList.add("is-visible");
			});
			return;
		}

		const observer = new IntersectionObserver(
			(entries) => {
				entries.forEach((entry) => {
					if (!entry.isIntersecting) {
						return;
					}

					const delay = Number(entry.target.getAttribute("data-reveal-delay") || 0);
					if (!Number.isNaN(delay) && delay > 0) {
						entry.target.style.transitionDelay = `${delay}ms`;
					}

					entry.target.classList.remove("opacity-0", "translate-y-4");
					entry.target.classList.add("is-visible");
					observer.unobserve(entry.target);
				});
			},
			{
				threshold: 0.15,
				rootMargin: "0px 0px -10% 0px"
			}
		);

		revealItems.forEach((item) => observer.observe(item));
	}

	function initParallaxFloat() {
		const floatNodes = Array.from(document.querySelectorAll("[data-float]"));
		const finePointer = window.matchMedia("(pointer: fine)").matches;
		if (floatNodes.length === 0 || !finePointer) {
			return;
		}

		let rafId = 0;
		let xRatio = 0.5;
		let yRatio = 0.5;

		const render = () => {
			floatNodes.forEach((node, index) => {
				const intensity = (index + 1) * 8;
				const x = (xRatio - 0.5) * intensity;
				const y = (yRatio - 0.5) * intensity;
				node.style.transform = `translate(${x.toFixed(1)}px, ${y.toFixed(1)}px)`;
			});
			rafId = 0;
		};

		document.addEventListener("mousemove", (event) => {
			xRatio = event.clientX / window.innerWidth;
			yRatio = event.clientY / window.innerHeight;
			if (rafId === 0) {
				rafId = requestAnimationFrame(render);
			}
		});

		document.addEventListener("mouseleave", () => {
			xRatio = 0.5;
			yRatio = 0.5;
			if (rafId === 0) {
				rafId = requestAnimationFrame(render);
			}
		});
	}

	function initTiltCards() {
		const cards = Array.from(document.querySelectorAll("[data-tilt], [data-interactive-card]"));
		const finePointer = window.matchMedia("(pointer: fine)").matches;
		if (cards.length === 0 || !finePointer) {
			return;
		}

		cards.forEach((card) => {
			card.addEventListener("mousemove", (event) => {
				const rect = card.getBoundingClientRect();
				const x = ((event.clientX - rect.left) / rect.width - 0.5) * 8;
				const y = ((event.clientY - rect.top) / rect.height - 0.5) * -8;
				card.style.transform = `rotateX(${y.toFixed(2)}deg) rotateY(${x.toFixed(2)}deg) translateY(-2px)`;
			});

			card.addEventListener("mouseleave", () => {
				card.style.transform = "rotateX(0deg) rotateY(0deg) translateY(0px)";
			});
		});
	}

	function initOfferPanel() {
		const panel = document.getElementById("offer-panel");
		const backdrop = document.getElementById("offer-backdrop");
		if (!panel || !backdrop) return;

		const header = document.querySelector("header");
		let openerBtn = null;

		const syncOffset = () => {
			const h = header ? header.offsetHeight : 56;
			panel.style.top = `${h}px`;
			panel.style.bottom = "0px";
			panel.style.height = "";
		};
		syncOffset();
		window.addEventListener("resize", syncOffset);
		window.addEventListener("orientationchange", syncOffset);

		const open = (data, trigger) => {
			openerBtn = trigger ?? null;
			syncOffset();
			populate(data);
			backdrop.classList.remove("opacity-0", "pointer-events-none");
			panel.classList.remove("translate-x-full");
			if (window.innerWidth < 768) {
				document.body.style.overflow = "hidden";
			}
			setTimeout(() => document.getElementById("offer-panel-close")?.focus(), 320);
		};

		const close = () => {
			panel.classList.add("translate-x-full");
			backdrop.classList.add("opacity-0", "pointer-events-none");
			document.body.style.overflow = "";
			setTimeout(() => openerBtn?.focus(), 320);
		};

		function escapeText(str) {
			const el = document.createElement("span");
			el.textContent = str;
			return el.innerHTML;
		}

		const populate = (data) => {
			document.getElementById("panel-title").textContent = data.title ?? "";
			document.getElementById("panel-recruiter").textContent = data.recruiter ?? "";
			document.getElementById("panel-mode").textContent = data.workMode ?? "";
			document.getElementById("panel-salary").textContent = data.salary ?? "";
			document.getElementById("panel-date").textContent = data.endDate ? `Cierra: ${data.endDate}` : "";
			document.getElementById("panel-description").textContent = data.description ?? "";

			const skillsEl = document.getElementById("panel-skills");
			const skills = Array.isArray(data.skills) ? data.skills : [];
			skillsEl.innerHTML = skills
				.map((s) => `<span class="rounded-md bg-stonegray-100 px-2.5 py-1 text-xs font-bold text-stonegray-700">${escapeText(s)}</span>`)
				.join("");

			const applyLink = document.getElementById("panel-apply-link");
			const appliedBadge = document.getElementById("panel-applied-badge");
			if (data.hasApplied) {
				applyLink.classList.add("hidden");
				appliedBadge.classList.remove("hidden");
			} else {
				applyLink.href = `/offers/details/${data.publicId}`;
				applyLink.classList.remove("hidden");
				appliedBadge.classList.add("hidden");
			}
		};

		// Bind "Ver más" buttons — using event delegation for efficiency
		document.addEventListener("click", (e) => {
			const viewBtn = e.target.closest("[data-offer-view]");
			if (viewBtn) {
				const card = viewBtn.closest("[data-offer]");
				if (!card) return;
				try {
					const data = JSON.parse(card.dataset.offer);
					open(data, viewBtn);
				} catch {
					// malformed JSON — do nothing
				}
				return;
			}

			const closeBtn = e.target.closest("#offer-panel-close, #offer-panel-close-footer");
			if (closeBtn) {
				close();
				return;
			}

			if (e.target === backdrop) {
				close();
			}
		});

		document.addEventListener("keydown", (e) => {
			if (e.key === "Escape" && !panel.classList.contains("translate-x-full")) {
				close();
			}
		});
	}

	function initNotifDropdown() {
		const btn = document.getElementById("notif-bell-btn");
		const panel = document.getElementById("notif-panel");
		if (!btn || !panel) return;

		const show = () => {
			// Close profile panel if open
			document.getElementById("profile-panel")?.classList.add("invisible", "opacity-0");
			document.getElementById("profile-btn")?.setAttribute("aria-expanded", "false");
			panel.classList.remove("invisible", "opacity-0");
			btn.setAttribute("aria-expanded", "true");
		};

		const hide = () => {
			panel.classList.add("invisible", "opacity-0");
			btn.setAttribute("aria-expanded", "false");
		};

		btn.addEventListener("click", (e) => {
			e.stopPropagation();
			panel.classList.contains("invisible") ? show() : hide();
		});

		document.addEventListener("click", (e) => {
			if (!btn.contains(e.target) && !panel.contains(e.target)) {
				hide();
			}
		});

		document.addEventListener("keydown", (e) => {
			if (e.key === "Escape") hide();
		});
	}

	function initProfileDropdown() {
		const btn = document.getElementById("profile-btn");
		const panel = document.getElementById("profile-panel");
		if (!btn || !panel) return;

		const show = () => {
			// Close notif panel if open
			document.getElementById("notif-panel")?.classList.add("invisible", "opacity-0");
			document.getElementById("notif-bell-btn")?.setAttribute("aria-expanded", "false");
			panel.classList.remove("invisible", "opacity-0");
			btn.setAttribute("aria-expanded", "true");
		};

		const hide = () => {
			panel.classList.add("invisible", "opacity-0");
			btn.setAttribute("aria-expanded", "false");
		};

		btn.addEventListener("click", (e) => {
			e.stopPropagation();
			panel.classList.contains("invisible") ? show() : hide();
		});

		document.addEventListener("click", (e) => {
			if (!btn.contains(e.target) && !panel.contains(e.target)) {
				hide();
			}
		});

		document.addEventListener("keydown", (e) => {
			if (e.key === "Escape") hide();
		});
	}

	function initRecruiterPanels() {
		const rofPanel     = document.getElementById("rof-panel");
		const rofBackdrop  = document.getElementById("rof-backdrop");
		const rapsPanel    = document.getElementById("raps-panel");
		const rapsBackdrop = document.getElementById("raps-backdrop");

		if (!rofPanel || !rapsPanel) return;

		const header = document.querySelector("header");
		const syncTop = () => {
			const h = header ? header.offsetHeight : 56;
			rofPanel.style.top  = `${h}px`;
			rapsPanel.style.top = `${h}px`;
			rofPanel.style.bottom = "0px";
			rapsPanel.style.bottom = "0px";
			rofPanel.style.height = "";
			rapsPanel.style.height = "";
		};
		syncTop();
		window.addEventListener("resize", syncTop);
		window.addEventListener("orientationchange", syncTop);

		const esc     = (str) => { const d = document.createElement("div"); d.textContent = String(str ?? ""); return d.innerHTML; };
		const escAttr = (str) => String(str ?? "").replace(/"/g, "&quot;");

		let rofOpener  = null;
		let rapsOpener = null;

		// ── close helpers ────────────────────────────────────────────────────────
		const closeOffer = (restoreFocus = true) => {
			rofPanel.classList.add("translate-x-full");
			rofBackdrop.classList.add("opacity-0", "pointer-events-none");
			document.body.style.overflow = "";
			if (restoreFocus) {
				const target = rofOpener;
				setTimeout(() => target?.focus(), 320);
			}
			rofOpener = null;
		};

		const closeApps = (restoreFocus = true) => {
			rapsPanel.classList.add("translate-x-full");
			rapsBackdrop.classList.add("opacity-0", "pointer-events-none");
			document.body.style.overflow = "";
			if (restoreFocus) {
				const target = rapsOpener;
				setTimeout(() => target?.focus(), 320);
			}
			rapsOpener = null;
		};

		// ── open offer panel ─────────────────────────────────────────────────────
		const openOffer = (data, trigger) => {
			closeApps(false);
			rofOpener = trigger ?? null;

			document.getElementById("rof-title").textContent       = data.title    ?? "";
			document.getElementById("rof-mode").textContent        = data.workMode ?? "";
			document.getElementById("rof-salary").textContent      = data.salary   ?? "";
			const start = data.startDate ?? "", end = data.endDate ?? "";
			document.getElementById("rof-dates").textContent   = start && end ? `${start} → ${end}` : end ? `Cierra: ${end}` : "";
			document.getElementById("rof-country").textContent = data.country ? `Ubicación: ${data.country}` : "";
			document.getElementById("rof-description").textContent = data.description ?? "";

			const skillsEl = document.getElementById("rof-skills");
			skillsEl.innerHTML = (Array.isArray(data.skills) ? data.skills : [])
				.map((s) => `<span class="rounded-md bg-stonegray-100 px-2.5 py-1 text-xs font-bold text-stonegray-700">${esc(s)}</span>`)
				.join("");

			rofBackdrop.classList.remove("opacity-0", "pointer-events-none");
			rofPanel.classList.remove("translate-x-full");
			if (window.innerWidth < 768) document.body.style.overflow = "hidden";
			setTimeout(() => document.getElementById("rof-panel-close")?.focus(), 320);
		};

		// ── open applications panel ──────────────────────────────────────────────
		const openApps = async (url, offerTitle, trigger) => {
			closeOffer(false);
			rapsOpener = trigger ?? null;

			const headerTitle = document.getElementById("raps-header-title");
			if (headerTitle) headerTitle.textContent = offerTitle ? `Postulaciones — ${offerTitle}` : "Postulaciones";

			const body = document.getElementById("raps-body");
			body.innerHTML = `
				<div class="flex items-center justify-center gap-2 py-10 text-sm font-semibold text-stonegray-500">
					<svg width="16" height="16" class="h-4 w-4 animate-spin" fill="none" viewBox="0 0 24 24">
						<circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"/>
						<path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"/>
					</svg>
					Cargando postulaciones…
				</div>`;

			rapsBackdrop.classList.remove("opacity-0", "pointer-events-none");
			rapsPanel.classList.remove("translate-x-full");
			if (window.innerWidth < 768) document.body.style.overflow = "hidden";
			setTimeout(() => document.getElementById("raps-panel-close")?.focus(), 320);

			try {
				const resp = await fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } });
				if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
				renderApps(await resp.json(), body);
			} catch {
				body.innerHTML = `<p class="py-8 text-center text-sm font-semibold text-red-500">Error al cargar postulaciones. Intenta de nuevo.</p>`;
			}
		};

		// ── render application cards ─────────────────────────────────────────────
		const renderApps = (apps, body) => {
			if (!Array.isArray(apps) || apps.length === 0) {
				body.innerHTML = `
					<div class="flex flex-col items-center gap-3 py-10 text-center">
						<svg width="40" height="40" class="h-10 w-10 text-stonegray-300" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="1.5">
							<path stroke-linecap="round" stroke-linejoin="round" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z"/>
						</svg>
						<p class="text-sm font-semibold text-stonegray-500">No hay postulaciones para esta oferta.</p>
					</div>`;
				return;
			}

			const emailSvg    = `<svg width="14" height="14" class="h-3.5 w-3.5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"/></svg>`;
			const phoneSvg    = `<svg width="14" height="14" class="h-3.5 w-3.5 shrink-0" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M3 5a2 2 0 012-2h3.28a1 1 0 01.948.684l1.498 4.493a1 1 0 01-.502 1.21l-2.257 1.13a11.042 11.042 0 005.516 5.516l1.13-2.257a1 1 0 011.21-.502l4.493 1.498a1 1 0 01.684.949V19a2 2 0 01-2 2h-1C9.716 21 3 14.284 3 6V5z"/></svg>`;
			const downloadSvg = `<svg width="14" height="14" class="h-3.5 w-3.5" fill="none" viewBox="0 0 24 24" stroke="currentColor" stroke-width="2"><path stroke-linecap="round" stroke-linejoin="round" d="M4 16v1a3 3 0 003 3h10a3 3 0 003-3v-1m-4-4l-4 4m0 0l-4-4m4 4V4"/></svg>`;

			const cards = apps.map((a) => {
				const contactColor = a.canViewContact ? "text-stonegray-700" : "text-stonegray-400";
				const lockNote     = !a.canViewContact
					? `<p class="mt-1 pl-5 text-[10px] font-semibold text-stonegray-400">Descarga el CV y actualiza el estado para desbloquear</p>`
					: "";

				return `
					<article class="rounded-xl border border-stonegray-200 bg-white p-3 shadow-sm shadow-stonegray-300/10">
						<div class="flex flex-wrap items-start justify-between gap-1.5">
							<div class="min-w-0 flex-1">
								<h3 class="font-heading text-sm font-bold leading-snug text-stonegray-900">${esc(a.candidateName)}</h3>
								<p class="text-xs font-semibold text-stonegray-400">${esc(a.appliedAt)}</p>
							</div>
							<span class="shrink-0 rounded-md bg-salmon-100 px-2 py-0.5 text-[10px] font-bold text-salmon-800">${esc(a.statusLabel)}</span>
						</div>

						<div class="mt-2 space-y-1 rounded-lg border border-stonegray-100 bg-stonegray-50 px-2.5 py-2">
							<p class="flex items-center gap-1.5 text-xs font-semibold ${contactColor}">${emailSvg} <span class="truncate">${esc(a.email)}</span></p>
							<p class="flex items-center gap-1.5 text-xs font-semibold ${contactColor}">${phoneSvg} ${esc(a.phone)}</p>
							${lockNote}
						</div>

						<div class="mt-2">
							<a href="/files/resume/${escAttr(String(a.resumeId))}" target="_blank"
							   class="inline-flex items-center gap-1.5 rounded-lg border border-stonegray-300 px-2.5 py-1.5 text-xs font-extrabold text-stonegray-700 transition hover:border-salmon-300 hover:text-salmon-700">
								${downloadSvg} Descargar CV
							</a>
						</div>
					</article>`;
			});

			body.innerHTML = `<div class="grid gap-3 grid-cols-2">${cards.join("")}</div>`;
		};

		// ── event delegation ─────────────────────────────────────────────────────
		document.addEventListener("click", (e) => {
			// open offer panel
			const rofBtn = e.target.closest("[data-recruiter-offer-view]");
			if (rofBtn) {
				const card = rofBtn.closest("[data-recruiter-offer]");
				if (!card) return;
				try { openOffer(JSON.parse(card.dataset.recruiterOffer), rofBtn); } catch { /* invalid JSON */ }
				return;
			}

			// close offer panel
			if (e.target.closest("#rof-panel-close, #rof-close-footer")) { closeOffer(); return; }
			if (e.target === rofBackdrop) { closeOffer(); return; }

			// open apps panel
			const rapsBtn = e.target.closest("[data-recruiter-apps-view]");
			if (rapsBtn) {
				openApps(rapsBtn.dataset.appsUrl, rapsBtn.dataset.offerTitle, rapsBtn);
				return;
			}

			// close apps panel
			if (e.target.closest("#raps-panel-close, #raps-close-footer")) { closeApps(); return; }
			if (e.target === rapsBackdrop) { closeApps(); return; }
		});

		document.addEventListener("keydown", (e) => {
			if (e.key !== "Escape") return;
			if (!rofPanel.classList.contains("translate-x-full"))  { closeOffer(); return; }
			if (!rapsPanel.classList.contains("translate-x-full")) { closeApps(); }
		});
	}

	function initInteractiveTransitions(disableMotion) {
		if (disableMotion) {
			return;
		}

		const interactiveNodes = Array.from(
			document.querySelectorAll(
				"[data-ui-interactive], button, a.rounded-lg, input, select, textarea"
			)
		);

		if (interactiveNodes.length === 0) {
			return;
		}

		interactiveNodes.forEach((node) => {
			const element = /** @type {HTMLElement} */ (node);
			if (!element.style.transition) {
				element.style.transition = "transform 160ms ease, box-shadow 180ms ease, border-color 160ms ease";
			}

			element.addEventListener("mouseenter", () => {
				element.style.transform = "translateY(-1px)";
			});

			element.addEventListener("mouseleave", () => {
				element.style.transform = "translateY(0px)";
			});

			element.addEventListener("focus", () => {
				element.style.boxShadow = "0 0 0 3px rgba(251, 146, 60, 0.18)";
			});

			element.addEventListener("blur", () => {
				element.style.boxShadow = "";
				element.style.transform = "translateY(0px)";
			});

			element.addEventListener("mousedown", () => {
				element.style.transform = "translateY(0px)";
			});
		});
	}

	// ── Background animated orbs ────────────────────────────────────────────
	function initAnimatedBackground() {
		if (document.querySelector(".bg-orb")) {
			return;
		}

		["bg-orb-1", "bg-orb-2", "bg-orb-3"].forEach((cls) => {
			const orb = document.createElement("div");
			orb.className = `bg-orb ${cls}`;
			document.body.insertBefore(orb, document.body.firstChild);
		});
	}

	// ── Ripple on click for buttons and nav links ───────────────────────────
	function initRipple() {
		document.addEventListener("click", (e) => {
			const target = e.target.closest(
				"button:not([disabled]), a.rounded-lg, a.rounded-xl, [data-ripple]"
			);
			if (!target) {
				return;
			}

			// Skip elements that clip children (e.g. tilt cards handled separately)
			if (target.hasAttribute("data-interactive-card")) {
				return;
			}

			target.classList.add("ripple-container");

			const rect = target.getBoundingClientRect();
			const wave = document.createElement("span");
			wave.className = "ripple-wave";
			wave.style.left = `${e.clientX - rect.left}px`;
			wave.style.top = `${e.clientY - rect.top}px`;

			target.appendChild(wave);
			wave.addEventListener("animationend", () => wave.remove(), { once: true });
		});
	}

	// ── Staggered reveal: add incremental delays to [data-reveal] children ──
	function initStaggerReveal() {
		const grids = Array.from(document.querySelectorAll("[data-stagger-grid]"));
		grids.forEach((grid) => {
			const children = Array.from(grid.children);
			children.forEach((child, i) => {
				if (child.hasAttribute("data-reveal")) {
					const existing = Number(child.getAttribute("data-reveal-delay") || 0);
					if (existing === 0) {
						child.setAttribute("data-reveal-delay", String(i * 75));
					}
				}
			});
		});
	}

	// ── Notification badge pulse ─────────────────────────────────────────────
	function initBadgePulse() {
		document.querySelectorAll("[data-notif-badge]").forEach((badge) => {
			badge.classList.add("badge-pulse");
		});
	}

	// ── Smooth page fade-in ──────────────────────────────────────────────────
	function initPageFade() {
		const main = document.querySelector("main");
		if (main) {
			main.classList.add("page-fade-in");
		}
	}

	// ── Counter animation for [data-counter="N"] elements ───────────────────
	function initCounters() {
		const counterEls = Array.from(document.querySelectorAll("[data-counter]"));
		if (counterEls.length === 0 || !("IntersectionObserver" in window)) {
			return;
		}

		const observer = new IntersectionObserver(
			(entries) => {
				entries.forEach((entry) => {
					if (!entry.isIntersecting) {
						return;
					}

					const el = entry.target;
					const target = parseInt(el.getAttribute("data-counter") || "0", 10);
					if (Number.isNaN(target)) {
						return;
					}

					const duration = 1100;
					const startTime = performance.now();

					const tick = (now) => {
						const progress = Math.min((now - startTime) / duration, 1);
						const eased = 1 - Math.pow(1 - progress, 3);
						el.textContent = Math.round(eased * target).toLocaleString("es");
						if (progress < 1) {
							requestAnimationFrame(tick);
						}
					};

					requestAnimationFrame(tick);
					observer.unobserve(el);
				});
			},
			{ threshold: 0.6 }
		);

		counterEls.forEach((el) => observer.observe(el));
	}

	function initPasswordToggles() {
		document.querySelectorAll("[data-pw-toggle]").forEach((btn) => {
			btn.addEventListener("click", () => {
				const wrapper = btn.closest(".pw-wrapper");
				if (!wrapper) return;
				const input = wrapper.querySelector("input");
				if (!input) return;
				const show = input.type === "password";
				input.type = show ? "text" : "password";
				const icon = btn.querySelector("[data-lucide]");
				if (icon) {
					icon.setAttribute("data-lucide", show ? "eye-off" : "eye");
					if (typeof lucide !== "undefined") lucide.createIcons({ nodes: [icon] });
				}
				btn.setAttribute("aria-label", show ? "Ocultar contraseña" : "Mostrar contraseña");
			});
		});
	}
})();
