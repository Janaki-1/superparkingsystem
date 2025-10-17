/* ---------------- Base ---------------- */
body {
    font-family: 'Roboto', sans-serif;
    margin: 0;
    padding: 0;
    line-height: 1.6;
    scroll-behavior: smooth;
}

h1, h2, h3, h4, h5, h6 {
    font-weight: 700;
}

p {
    font-weight: 400;
}

/* ---------------- Navbar ---------------- */
nav.navbar {
    background: rgba(0,0,0,0.5);
    backdrop-filter: blur(10px);
    padding: 15px 0;
}

nav .navbar-brand {
    font-size: 1.8rem;
    font-weight: 700;
    color: #fff !important;
}

nav .nav-link {
    color: #fff !important;
    font-weight: 500;
    margin-left: 15px;
    transition: 0.3s;
}

nav .nav-link:hover {
    color: #ff8c00 !important;
}

/* ---------------- Hero Section ---------------- */
.hero {
    height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    text-align: center;
    flex-direction: column;
    background: linear-gradient(120deg, #1f3c88, #39a0ed);
    color: #fff;
}

.hero h1 {
    font-size: 4rem;
    margin-bottom: 20px;
    text-shadow: 2px 2px 8px rgba(0,0,0,0.5);
}

.hero p {
    font-size: 1.3rem;
    margin-bottom: 40px;
    text-shadow: 1px 1px 5px rgba(0,0,0,0.3);
}

.btn-custom {
    background: #ff8c00;
    color: #fff;
    font-weight: 600;
    padding: 12px 30px;
    border-radius: 50px;
    transition: 0.3s;
    text-transform: uppercase;
}

.btn-custom:hover {
    background: #ffa733;
    color: #fff;
    transform: translateY(-2px);
}

/* ---------------- Features Section ---------------- */
#features {
    padding: 80px 20px;
    background: #f9f9f9;
    color: #333;
    text-align: center;
}

#features h2 {
    margin-bottom: 50px;
    font-size: 2.8rem;
}

#features .p-4 {
    transition: 0.3s;
    cursor: pointer;
}

#features .p-4:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 25px rgba(0,0,0,0.2);
}

/* ---------------- Payment Section ---------------- */
.payment-section {
    background: #fff;
    color: #000;
    padding: 60px 30px;
    border-radius: 15px;
    margin: 60px auto;
    max-width: 500px;
    box-shadow: 0 8px 25px rgba(0,0,0,0.3);
    text-align: center;
}

.payment-section h3 {
    margin-bottom: 30px;
    font-weight: 700;
    color: #1f3c88;
}

.payment-section .form-control {
    border-radius: 10px;
    padding: 12px;
}

.payment-section button {
    margin-top: 15px;
    border-radius: 50px;
    padding: 12px;
}

/* ---------------- Contact Section ---------------- */
#contact {
    padding: 60px 20px;
    text-align: center;
    color: #fff;
    background: linear-gradient(120deg, #1f3c88, #39a0ed);
}

#contact h2 {
    margin-bottom: 20px;
}

/* ---------------- Responsive ---------------- */
@media (max-width: 768px) {
    .hero h1 {
        font-size: 3rem;
    }

    #features h2 {
        font-size: 2rem;
    }

    .btn-custom {
        padding: 10px 25px;
        font-size: 0.9rem;
    }
}