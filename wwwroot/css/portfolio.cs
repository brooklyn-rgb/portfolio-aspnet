namespace portfolio.wwwroot.css
{
    public class portfolio
    {
    }
}

/* Base styles */
html {
    font-size: 14px;
position: relative;
min - height: 100 %;
scroll - behavior: smooth;
}

body {
    margin-bottom: 60px;
}

@media(min - width: 768px) {
    html {
        font - size: 16px;
    }
}

.btn: focus, .btn: active: focus, .btn - link.nav - link:focus, .form-control:focus, .form-check-input:focus {
    box-shadow: 0 0 0 0.1rem white, 0 0 0 0.25rem #258cfb;
}

.form - floating > .form - control - plaintext::placeholder, .form - floating > .form - control::placeholder {
color: var(--bs - secondary - color);
    text - align: end;
}

.form - floating > .form - control - plaintext:focus::placeholder, .form - floating > .form - control:focus::placeholder {
    text - align: start;
}

/* Portfolio specific styles */
.section - title {
position: relative;
    padding - bottom: 10px;
    margin - bottom: 30px;
color: #333;
}

.section - title:after {
    content: '';
position: absolute;
left: 0;
bottom: 0;
width: 60px;
height: 3px;
background: #007bff;
}

.bg - dark.section - title:after {
    background: #00aaff;
}

.timeline {
    position: relative;
padding - left: 30px;
}

.timeline: before {
content: '';
position: absolute;
left: 15px;
top: 0;
bottom: 0;
width: 2px;
background: #007bff;
}

.timeline - item {
position: relative;
}

.timeline - date {
position: absolute;
left: -30px;
top: 10px;
background: #007bff;
    color: white;
padding: 5px 10px;
    border - radius: 4px;
    font - size: 0.9rem;
    font - weight: bold;
}

.card {
    border: none;
transition: transform 0.3s ease;
box - shadow: 0 2px 10px rgba(0,0,0,0.1);
animation: fadeInUp 0.5s ease-out;
}

.card: hover {
transform: translateY(-5px);
    box - shadow: 0 5px 20px rgba(0,0,0,0.15);
}

.skill - tags.badge {
    font - size: 0.9rem;
padding: 8px 12px;
margin: 2px;
}

.hero - section {
background: linear - gradient(135deg, #1a2980 0%, #26d0ce 100%);
}

.profile - avatar {
border: 4px solid white;
    box - shadow: 0 5px 15px rgba(0,0,0,0.3);
}

.contact - info a: hover {
    text - decoration: underline!important;
opacity: 0.9;
}

/* Animations */
@keyframes fadeInUp
{
    from
    {
    opacity: 0;
    transform: translateY(20px);
    }
    to
    {
    opacity: 1;
    transform: translateY(0);
    }
}

/* Responsive design */
@media(max - width: 768px) {
    .timeline {
        padding - left: 0;
    }
    
    .timeline: before {
    display: none;
    }
    
    .timeline - date {
    position: static;
        margin - bottom: 10px;
    display: inline - block;
    }
    
    .contact - links.btn {
    display: block;
    width: 100 %;
    margin: 10px 0;
    }
    
    .display - 4 {
        font - size: 2.5rem;
    }
    
    .hero - section {
        text - align: center;
    }
    
    .profile - avatar {
        margin - bottom: 20px;
    }
}

/* Enhanced styles */
.bg - light {
    background - color: #f8f9fa !important;
}

.text - primary {
color: #007bff !important;
}

.btn - primary {
    background - color: #007bff;
    border - color: #007bff;
}

.btn - primary:hover {
    background-color: #0056b3;
    border - color: #0056b3;
}

.btn - outline - light:hover {
    color: #007bff;
}

.list - group - item {
    border - left: none;
    border - right: none;
padding: 15px 0;
}

.list - group - item:first - child {
    border - top: none;
}

.list - group - item:last - child {
    border - bottom: none;
}

/* Print styles */
@media print
{
    .btn, .contact-links
    {
    display: none!important;
    }
    
    .card
    {
    border: 1px solid #ddd !important;
        box - shadow: none!important;
    }
    
    .hero-section
    {
    background: #fff !important;
        color: #000 !important;
        padding: 20px 0!important;
    }

    a
    {
    color: #000 !important;
        text - decoration: none!important;
    }
    
    .badge
    {
    border: 1px solid #000;
        color: #000 !important;
        background: #fff !important;
    }
}