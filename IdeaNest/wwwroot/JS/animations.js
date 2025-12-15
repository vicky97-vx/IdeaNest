// /wwwroot/js/animations.js
(function () {
    // guard
    if (!window.gsap || !window.ScrollTrigger) {
        console.warn("GSAP or ScrollTrigger not loaded.");
        return;
    }

    gsap.registerPlugin(ScrollTrigger);

    // global defaults for ScrollTrigger
    ScrollTrigger.defaults({ toggleActions: "play none none reverse" });

    // init function (call once on load)
    window.initAnimations = function () {
        // Smooth native scroll behavior
        try {
            document.documentElement.style.scrollBehavior = 'smooth';
        } catch (e) { }

        // 1) Staggered reveal (use .stagger-section with children .stagger-item)
        gsap.utils.toArray('.stagger-section').forEach(section => {
            gsap.from(section.querySelectorAll('.stagger-item'), {
                y: 30,
                opacity: 0,
                stagger: 0.12,
                duration: 0.7,
                ease: 'power2.out',
                scrollTrigger: {
                    trigger: section,
                    start: 'top 85%',
                }
            });
        });

        // 2) Fade + slide combos (.fade-slide)
        gsap.utils.toArray('.fade-slide').forEach(el => {
            gsap.from(el, {
                y: 30,
                opacity: 0,
                duration: 0.8,
                ease: 'power2.out',
                scrollTrigger: {
                    trigger: el,
                    start: 'top 90%'
                }
            });
        });

        // 3) Parallax images (.parallax-img) — subtle vertical parallax
        gsap.utils.toArray('.parallax-img').forEach(img => {
            gsap.to(img, {
                yPercent: -12,
                ease: 'none',
                scrollTrigger: {
                    trigger: img,
                    scrub: 0.8,
                    start: 'top bottom',
                    end: 'bottom top'
                }
            });
        });

        // 4) Scroll-based image zoom (.zoom-on-scroll)
        gsap.utils.toArray('.zoom-on-scroll').forEach(img => {
            gsap.to(img, {
                scale: 1.12,
                ease: 'none',
                scrollTrigger: {
                    trigger: img,
                    scrub: 0.8,
                    start: 'top bottom',
                    end: 'bottom top'
                }
            });
        });

        // 5) Staggered reveal for list-like grids (e.g., editors items)
        gsap.utils.toArray('.stagger-grid').forEach(grid => {
            gsap.from(grid.querySelectorAll('.stagger-grid-item'), {
                y: 24,
                opacity: 0,
                duration: 0.8,
                stagger: 0.10,
                ease: 'power2.out',
                scrollTrigger: {
                    trigger: grid,
                    start: 'top 85%'
                }
            });
        });

        // 6) small hover microanimation on cards (pure GSAP can be used but CSS hover is fine)
        // no-op here; keep simple.

        // Refresh ScrollTrigger after setting up
        ScrollTrigger.refresh();
    };

    // call this when content updates (Blazor partial renders)
    window.refreshAnimations = function () {
        // re-run AOS refresh
        if (window.refreshAOS) window.refreshAOS();

        // kill old triggers then re-init targets
        ScrollTrigger.getAll().forEach(t => t.kill());
        // small timeout to ensure DOM updated
        setTimeout(() => {
            window.initAnimations();
            ScrollTrigger.refresh();
        }, 80);
    };
})();
