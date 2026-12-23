/* ═══════════════════════════════════════════════
   SWARUPANAND BAJBALKAR — portfolio.js
   Clean, purposeful interactions. No gimmicks.
═══════════════════════════════════════════════ */

// ── NAV: pin on scroll + active link ─────────────────
(function () {
    const nav = document.getElementById('site-nav');
    const navLinks = document.querySelectorAll('.nav-link');
    const sections = document.querySelectorAll('section[id]');

    function onScroll() {
        nav.classList.toggle('pinned', window.scrollY > 20);

        let active = '';
        sections.forEach(s => {
            if (window.scrollY >= s.offsetTop - 90) active = s.id;
        });
        navLinks.forEach(a => {
            a.classList.toggle('active', a.getAttribute('href') === '#' + active);
        });
    }
    window.addEventListener('scroll', onScroll, { passive: true });
    onScroll();

    // Mobile toggle
    const toggle = document.getElementById('nav-toggle');
    const links = document.getElementById('nav-links');
    toggle?.addEventListener('click', () => links.classList.toggle('open'));
    links?.querySelectorAll('a').forEach(a =>
        a.addEventListener('click', () => links.classList.remove('open'))
    );
})();

// ── TYPING: shows what he's actually learning ─────────
(function () {
    const el = document.getElementById('typing-word');
    if (!el) return;

    const words = [
        'Generative AI',
        'System Design',
        'Deep Learning',
        'ASP.NET Core',
        'React.js',
        'Data Structures',
        'Machine Learning',
        'Placement Prep',
    ];

    let wi = 0, ci = 0, deleting = false;

    function tick() {
        const word = words[wi];
        if (!deleting) {
            el.textContent = word.slice(0, ++ci);
            if (ci === word.length) {
                deleting = true;
                setTimeout(tick, 1800);
                return;
            }
        } else {
            el.textContent = word.slice(0, --ci);
            if (ci === 0) {
                deleting = false;
                wi = (wi + 1) % words.length;
            }
        }
        setTimeout(tick, deleting ? 40 : 75);
    }
    setTimeout(tick, 600);
})();

// ── SCROLL FADE-IN ────────────────────────────────────
(function () {
    const io = new IntersectionObserver(
        (entries) => entries.forEach(e => {
            if (e.isIntersecting) {
                e.target.classList.add('show');
                io.unobserve(e.target);
            }
        }),
        { threshold: 0.08, rootMargin: '0px 0px -40px 0px' }
    );
    document.querySelectorAll('.fade-in').forEach(el => io.observe(el));
})();

// ── CERTIFICATE FILTER ────────────────────────────────
(function () {
    const pills = document.querySelectorAll('.cert-filter-pill');
    const cards = document.querySelectorAll('.cert-card');
    const countEl = document.getElementById('cert-visible-count');

    function updateCount() {
        const visible = document.querySelectorAll('.cert-card:not(.hidden)').length;
        if (countEl) countEl.textContent = visible + ' certificate' + (visible !== 1 ? 's' : '');
    }

    pills.forEach(pill => {
        pill.addEventListener('click', () => {
            pills.forEach(p => p.classList.remove('active'));
            pill.classList.add('active');
            const filter = pill.dataset.filter;
            cards.forEach(card => {
                const match = filter === 'all' || card.dataset.category === filter;
                card.classList.toggle('hidden', !match);
            });
            updateCount();
        });
    });
})();

// ── LIGHTBOX ──────────────────────────────────────────
function openLightbox(src, title) {
    const lb = document.getElementById('lightbox');
    document.getElementById('lb-img').src = src;
    document.getElementById('lb-img').alt = title;
    document.getElementById('lb-title').textContent = title;
    lb.classList.add('open');
    document.body.style.overflow = 'hidden';
}

function closeLightbox() {
    document.getElementById('lightbox').classList.remove('open');
    document.body.style.overflow = '';
}

function openPdfPreview(src, title) {
    const modal = document.getElementById('pdf-modal');
    if (!modal) return;
    document.getElementById('pdf-modal-title').textContent = title;
    document.getElementById('pdf-modal-open').href = src;
    document.getElementById('pdf-modal-frame').src = src;
    modal.classList.add('open');
    document.body.style.overflow = 'hidden';
}

function closePdfPreview() {
    const modal = document.getElementById('pdf-modal');
    if (!modal) return;
    modal.classList.remove('open');
    document.getElementById('pdf-modal-frame').src = '';
    document.body.style.overflow = '';
}

document.addEventListener('keydown', e => {
    if (e.key === 'Escape') {
        closeLightbox();
        closePdfPreview();
    }
});

// ── CONTACT FORM ──────────────────────────────────────
(function () {
    const form = document.getElementById('contact-form');
    const feedback = document.getElementById('form-feedback');
    const btn = document.getElementById('submit-btn');

    form?.addEventListener('submit', async (e) => {
        e.preventDefault();
        btn.textContent = 'Sending…';
        btn.disabled = true;
        feedback.className = 'form-feedback';

        const payload = {
            Name:    document.getElementById('f-name').value,
            Email:   document.getElementById('f-email').value,
            Subject: document.getElementById('f-subject').value,
            Message: document.getElementById('f-msg').value,
        };

        try {
            const res = await fetch('/api/contact', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload),
            });
            const data = await res.json();
            if (data.success) {
                feedback.textContent = '✓ Got it! I\'ll be in touch soon.';
                feedback.className = 'form-feedback ok';
                form.reset();
            } else {
                throw new Error(data.message);
            }
        } catch {
            feedback.textContent = '✗ Something went wrong. Email me directly: spb05092004@gmail.com';
            feedback.className = 'form-feedback fail';
        } finally {
            btn.innerHTML = '<i class="fas fa-paper-plane"></i> Send Message';
            btn.disabled = false;
        }
    });
})();

// ── SMOOTH SCROLL for anchor links ────────────────────
document.querySelectorAll('a[href^="#"]').forEach(a => {
    a.addEventListener('click', function (e) {
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            e.preventDefault();
            target.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    });
});

// ── COUNTER ANIMATION (hero stats) ────────────────────
(function () {
    const counters = document.querySelectorAll('[data-counter]');
    if (!counters.length) return;

    const animateCounter = (el) => {
        const target = parseInt(el.dataset.counter, 10);
        const duration = 1600;
        const startTime = performance.now();

        const tick = (now) => {
            const elapsed = now - startTime;
            const progress = Math.min(elapsed / duration, 1);
            // Ease-out cubic
            const eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = Math.floor(eased * target);
            if (progress < 1) requestAnimationFrame(tick);
            else el.textContent = target;
        };
        requestAnimationFrame(tick);
    };

    const io = new IntersectionObserver((entries) => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                animateCounter(e.target);
                io.unobserve(e.target);
            }
        });
    }, { threshold: 0.6 });

    counters.forEach(c => io.observe(c));
})();

// ── SKILL BAR ANIMATION ───────────────────────────────
(function () {
    const fills = document.querySelectorAll('.skill-bar-fill');
    if (!fills.length) return;

    const io = new IntersectionObserver((entries) => {
        entries.forEach(e => {
            if (e.isIntersecting) {
                e.target.style.width = e.target.dataset.pct + '%';
                io.unobserve(e.target);
            }
        });
    }, { threshold: 0.1, rootMargin: '0px 0px -30px 0px' });

    fills.forEach(f => io.observe(f));
})();

// ── SCROLL TO TOP BUTTON ──────────────────────────────
(function () {
    const btn = document.getElementById('scroll-top-btn');
    if (!btn) return;

    window.addEventListener('scroll', () => {
        btn.classList.toggle('visible', window.scrollY > 400);
    }, { passive: true });

    btn.addEventListener('click', () => {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
})();

// ── DYNAMIC FOOTER YEAR ───────────────────────────────
(function () {
    const copy = document.querySelector('.footer-copy');
    if (copy) {
        copy.textContent = copy.textContent.replace(
            /B\.Tech CSE-AIML/,
            `B.Tech CSE-AIML · © ${new Date().getFullYear()}`
        );
    }
})();

