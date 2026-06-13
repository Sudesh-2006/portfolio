/* ROOT DESIGN VARIABLES DECLARATION */
:root {
    --primary-blue: #2563EB;
    --dark-bg: #050B1F;
    --secondary-dark: #0B1228;
    --purple: #7C3AED;
    --white: #FFFFFF;
    --light-bg: #F8FAFC;
    --text-gray: #64748B;
    --neon-blue-glow: rgba(37, 99, 235, 0.4);
    --neon-purple-glow: rgba(124, 58, 237, 0.3);
}

/* BASE STRUCTURAL DECORATIONS */
html {
    scroll-behavior: auto; /* Handled smoothly via JS script custom offsets */
}
body {
    font-family: 'Segoe UI', system-ui, -apple-system, sans-serif;
    color: #1E293B;
    background-color: var(--white);
    overflow-x: hidden;
}

/* SHARED COMPONENTS */
.text-blue { color: var(--primary-blue) !important; }
.text-purple { color: var(--purple) !important; }
.text-gray { color: var(--text-gray) !important; }
.bg-light-section { background-color: var(--light-bg); }
.bg-white-section { background-color: var(--white); }
.bg-light-bg { background-color: var(--light-bg); }
.text-xs { font-size: 0.8rem; }
.tracking-wider { letter-spacing: 0.15em; }
.tracking-wide { letter-spacing: 0.05em; }
.max-w-500 { max-width: 500px; }
.max-w-800 { max-width: 800px; }

.section-title {
    font-weight: 800;
    font-size: 2.25rem;
    color: var(--secondary-dark);
    position: relative;
    letter-spacing: 0.05em;
}
.section-title::after {
    content: '';
    display: block;
    width: 60px;
    height: 4px;
    background: linear-gradient(90deg, var(--primary-blue), var(--purple));
    margin: 12px auto 0;
    border-radius: 2px;
}

/* APP STYLED BUTTONS */
.btn-primary-custom {
    background-color: var(--primary-blue);
    border: 1px solid var(--primary-blue);
    color: var(--white);
    font-weight: 600;
    padding: 0.65rem 1.5rem;
    border-radius: 6px;
    transition: all 0.3s ease;
}
.btn-primary-custom:hover {
    background-color: transparent;
    color: var(--primary-blue);
    box-shadow: 0 0 15px var(--neon-blue-glow);
    border-color: var(--primary-blue);
}
.btn-outline-custom {
    background-color: transparent;
    border: 1px solid rgba(255, 255, 255, 0.4);
    color: var(--white);
    font-weight: 600;
    padding: 0.65rem 1.5rem;
    border-radius: 6px;
    transition: all 0.3s ease;
}
.btn-outline-custom:hover {
    border-color: var(--purple);
    background-color: rgba(124, 58, 237, 0.1);
    color: #E2E8F0;
    box-shadow: 0 0 15px var(--neon-purple-glow);
}
.btn-outline-custom-dark {
    background-color: transparent;
    border: 1px solid var(--text-gray);
    color: var(--text-gray);
    font-weight: 600;
    padding: 0.65rem 1.5rem;
    border-radius: 6px;
    transition: all 0.3s ease;
}
.btn-outline-custom-dark:hover {
    border-color: var(--secondary-dark);
    color: var(--secondary-dark);
    background-color: rgba(11, 18, 40, 0.02);
}

/* SECTION 1 — NAVBAR DISPLAY STRUCTURE */
#mainNavbar {
    background-color: rgba(5, 11, 31, 0.9);
    backdrop-filter: blur(12px);
    -webkit-backdrop-filter: blur(12px);
    border-bottom: 1px solid rgba(255, 255, 255, 0.08);
    transition: padding 0.3s ease, background-color 0.3s ease;
    padding: 1rem 0;
}
#mainNavbar.scrolled {
    padding: 0.6rem 0;
    background-color: #050B1F;
}
.logo-box {
    width: 40px;
    height: 40px;
    border: 2px solid var(--primary-blue);
    color: var(--primary-blue);
    font-weight: 800;
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 1.1rem;
    border-radius: 4px;
}
.brand-text .name {
    font-size: 1.05rem;
    color: var(--white);
    line-height: 1.1;
}
.brand-text .subtitle {
    font-size: 0.72rem;
    color: var(--text-gray);
}
#mainNavbar .nav-link {
    color: rgba(255, 255, 255, 0.8);
    font-weight: 500;
    font-size: 0.95rem;
    padding: 0.5rem 1rem !important;
    position: relative;
    transition: color 0.25s ease;
}
#mainNavbar .nav-link:hover,
#mainNavbar .nav-link.active {
    color: var(--primary-blue) !important;
}
#mainNavbar .nav-link::after {
    content: '';
    position: absolute;
    bottom: 0;
    left: 1rem;
    right: 1rem;
    height: 2px;
    background-color: var(--primary-blue);
    transform: scaleX(0);
    transition: transform 0.25s ease;
}
#mainNavbar .nav-link.active::after,
#mainNavbar .nav-link:hover::after {
    transform: scaleX(1);
}

/* SECTION 2 — HERO DISPLAY SPACE */
.hero-section {
    background-color: var(--dark-bg);
    min-vh: 100vh;
}
.text-light-gray { color: #CBD5E1; }
.text-gray-translucent { color: rgba(255, 255, 255, 0.5); }

/* Decorative circuit background rules simulating graphic layout overlay */
.circuit-bg {
    position: absolute;
    top: 0;
    right: 0;
    width: 60%;
    height: 100%;
    opacity: 0.15;
    background-image: 
        radial-gradient(circle at 80% 50%, transparent 280px, var(--primary-blue) 281px, transparent 283px),
        linear-gradient(90deg, transparent 95%, var(--purple) 95.5%, transparent 96%),
        linear-gradient(0deg, transparent 40%, var(--primary-blue) 40.5%, transparent 41%);
    background-size: 100% 100%, 80px 80px, 80px 80px;
    pointer-events: none;
}
.profile-image-wrapper {
    width: 340px;
    height: 340px;
    display: flex;
    align-items: center;
    justify-content: center;
}
.profile-circle {
    width: 300px;
    height: 300px;
    border-radius: 50%;
    overflow: hidden;
    border: 4px solid rgba(255, 255, 255, 0.9);
    box-shadow: 0 10px 30px rgba(0,0,0,0.5);
    z-index: 3;
    position: relative;
    background-color: var(--secondary-dark);
}
.profile-img {
    width: 100%;
    height: 100%;
    object-fit: cover;
}
.glow-ring {
    position: absolute;
    border-radius: 50%;
    border: 2px dashed;
    pointer-events: none;
}
.glow-blue {
    width: 330px;
    height: 330px;
    border-color: var(--primary-blue);
    box-shadow: 0 0 25px var(--neon-blue-glow);
    animation: rotateRing 25s linear infinite;
    z-index: 1;
}
.glow-purple {
    width: 345px;
    height: 345px;
    border-color: var(--purple);
    box-shadow: 0 0 25px var(--neon-purple-glow);
    animation: rotateRingBackward 35s linear infinite;
    z-index: 2;
}

@keyframes rotateRing {
    0% { transform: rotate(0deg); }
    100% { transform: rotate(360deg); }
}
@keyframes rotateRingBackward {
    0% { transform: rotate(360deg); }
    100% { transform: rotate(0deg); }
}

/* SECTION 3 — ABOUT DETAIL LAYOUT */
.about-info-card {
    background: var(--white);
    border: 1px solid #E2E8F0;
}
.info-list li strong {
    color: var(--secondary-dark);
    width: 110px;
    display: inline-block;
}

/* SECTION 4 — EDUCATION CARD DECORATIONS */
.bg-soft-blue { background-color: rgba(37, 99, 235, 0.08); }
.bg-soft-purple { background-color: rgba(124, 58, 237, 0.08); }
.education-card {
    border-left: 5px solid var(--primary-blue) !important;
}
.cgpa-badge {
    background: var(--light-bg);
    border: 1px solid #E2E8F0;
    padding: 0.75rem 1.5rem;
    border-radius: 8px;
    display: inline-block;
}

/* SECTION 5 — EXPERIENCE VERTICAL TIMELINE MODULES */
.timeline {
    padding: 1rem 0;
}
.timeline-line {
    position: absolute;
    left: 15px;
    top: 0;
    bottom: 0;
    width: 3px;
    background-color: #E2E8F0;
}
.timeline-item {
    position: relative;
}
.timeline-dot-wrapper {
    position: absolute;
    left: 0;
    width: 32px;
    display: flex;
    justify-content: center;
    z-index: 2;
}
.timeline-dot {
    width: 16px;
    height: 16px;
    border-radius: 50%;
    background-color: var(--white);
    border: 4px solid var(--primary-blue);
    margin-top: 20px;
    box-shadow: 0 0 0 4px rgba(37, 99, 235, 0.15);
}
.timeline-content {
    transition: transform 0.25s ease;
}
.timeline-content:hover {
    transform: translateX(4px);
}

/* SECTION 6 — SKILLS METER GRAPHICS */
.skills-card {
    transition: transform 0.3s ease, box-shadow 0.3s ease;
}
.skills-card:hover {
    transform: translateY(-5px);
    box-shadow: 0 12px 24px rgba(0,0,0,0.06) !important;
}
.progress {
    height: 8px;
    background-color: #E2E8F0;
    border-radius: 4px;
    overflow: visible;
}
.progress-bar {
    height: 100%;
    background: linear-gradient(90deg, var(--primary-blue), var(--purple));
    border-radius: 4px;
    width: 0%; /* Driven sequentially via JS scroll listener interaction code */
    transition: width 1.2s cubic-bezier(0.1, 0.8, 0.3, 1);
}

/* SECTION 7 — PROJECTS PREVIEWS SYSTEM */
.project-card {
    transition: transform 0.3s ease, box-shadow 0.3s ease;
}
.project-card:hover {
    transform: translateY(-6px);
    box-shadow: 0 15px 30px rgba(0,0,0,0.08) !important;
}
.thumb-wrapper {
    background-color: #EDF2F7;
    height: 200px;
    width: 100%;
    display: flex;
    align-items: center;
    justify-content: center;
    border-bottom: 1px solid #E2E8F0;
}
.placeholder-thumb {
    text-align: center;
    opacity: 0.6;
}
.card-body-custom {
    display: flex;
    flex-direction: column;
}
.card-text {
    font-size: 0.925rem;
    line-height: 1.5;
}

/* SECTION 8 — CERTIFICATIONS BOX LABELS */
.cert-card {
    transition: all 0.3s ease;
}
.cert-card:hover {
    border-color: var(--primary-blue) !important;
    transform: scale(1.03);
}
.cert-icon-wrapper {
    width: 60px;
    height: 60px;
    background-color: var(--light-bg);
    border-radius: 12px;
    display: flex;
    align-items: center;
    justify-content: center;
}

/* SECTION 9 — ACHIEVEMENTS PRESENTATION INTERFACES */
.ach-icon {
    width: 64px;
    height: 64px;
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
}

/* SECTION 10 — TESTIMONIALS SLIDER CONFIGURATIONS */
.testimonials-slider .swiper-slide {
    opacity: 0.4;
    transition: opacity 0.3s ease;
}
.testimonials-slider .swiper-slide-active {
    opacity: 1;
}
.testimonial-avatar {
    width: 80px;
    height: 80px;
}
.italic { font-style: italic; }
.swiper-pagination-bullet-active {
    background-color: var(--primary-blue) !important;
    width: 24px !important;
    border-radius: 4px !important;
}

/* SECTION 11 — RESUME CTA GRADIENT ELEMENT BANNER */
.resume-cta-section {
    background: linear-gradient(135deg, var(--secondary-dark) 0%, var(--primary-blue) 50%, var(--purple) 100%);
}
.cta-icon-box {
    width: 70px;
    height: 70px;
    display: flex;
    align-items: center;
    justify-content: center;
}
.text-light-translucent { color: rgba(255, 255, 255, 0.85); }
.btn-white-custom {
    background-color: var(--white);
    color: var(--primary-blue);
    border: 1px solid var(--white);
    padding: 0.65rem 1.5rem;
    border-radius: 6px;
    transition: all 0.3s ease;
}
.btn-white-custom:hover {
    background-color: transparent;
    color: var(--white);
}

/* SECTION 12 — CONTACT INPUT SYSTEMS */
.contact-icon {
    display: inline-flex;
}
#contactForm .form-control {
    border: 1px solid #E2E8F0;
    border-radius: 6px;
    background-color: var(--white);
    color: #1E293B;
}
#contactForm .form-control:focus {
    border-color: var(--primary-blue);
    box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.1);
    outline: none;
}

/* SECTION 13 — FOOTER LAYOUT ARCHITECTURE */
footer {
    background-color: #030712;
    border-top: 1px solid rgba(255, 255, 255, 0.05);
}
.footer-links a {
    color: rgba(255, 255, 255, 0.6);
    text-decoration: none;
    font-weight: 600;
    transition: color 0.2s ease;
}
.footer-links a:hover {
    color: var(--primary-blue);
}
.social-icons a {
    width: 38px;
    height: 38px;
    background-color: rgba(255, 255, 255, 0.05);
    color: rgba(255, 255, 255, 0.7);
    transition: all 0.25s ease;
    text-decoration: none;
}
.social-icons a:hover {
    background-color: var(--primary-blue);
    color: var(--white);
    transform: translateY(-3px);
}

/* SCROLL TO TOP FLOATING BUTTON CONTROLLER ELEMENT */
#scrollTopBtn {
    position: fixed;
    bottom: 30px;
    right: 30px;
    z-index: 99;
    width: 46px;
    height: 46px;
    background-color: var(--primary-blue);
    border: none;
    color: var(--white);
    transition: all 0.3s ease;
}
#scrollTopBtn:hover {
    background-color: var(--purple);
    transform: translateY(-4px);
    box-shadow: 0 6px 16px rgba(124, 58, 237, 0.3);
}

/* MEDIA RESPONSIVENESS MATRICES REPLICATING DEVICE OVERRIDES */
@media (max-w: 991.98px) {
    #mainNavbar {
        background-color: #050B1F !important;
    }
    #mainNavbar .navbar-collapse {
        background-color: #050B1F;
        padding: 1rem;
        margin-top: 0.5rem;
        border-radius: 8px;
        border: 1px solid rgba(255, 255, 255, 0.08);
    }
    #mainNavbar .nav-link::after {
        display: none;
    }
    .hero-section {
        text-align: center;
        padding-top: 100px;
    }
    .max-w-500 {
        max-width: 100%;
    }
    .btn-wrapper {
        justify-content: center;
    }
    .hero-right {
        margin-top: 4rem;
        margin-bottom: 4rem;
    }
    .circuit-bg {
        width: 100%;
        opacity: 0.08;
    }
}

@media (max-w: 575.98px) {
    .profile-image-wrapper {
        width: 260px;
        height: 260px;
    }
    .profile-circle {
        width: 220px;
        height: 220px;
    }
    .glow-blue {
        width: 245px;
        height: 245px;
    }
    .glow-purple {
        width: 258px;
        height: 258px;
    }
    .section-title {
        font-size: 1.85rem;
    }
}