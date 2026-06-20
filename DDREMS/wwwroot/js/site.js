// Initialize tooltips
$(function () {
    $('[data-toggle="tooltip"]').tooltip();
});

// Initialize popovers
$(function () {
    $('[data-toggle="popover"]').popover();
});

// Property map functionality
function initPropertyMap(properties) {
    if (typeof google === 'undefined') {
        console.error('Google Maps API not loaded');
        return;
    }

    const mapCenter = { lat: 9.5937, lng: 41.8661 };
    const map = new google.maps.Map(document.getElementById('propertyMap'), {
        zoom: 12,
        center: mapCenter,
        mapTypeId: 'roadmap'
    });

    properties.forEach(property => {
        const marker = new google.maps.Marker({
            position: { lat: property.latitude, lng: property.longitude },
            map: map,
            title: property.title
        });

        const infoWindow = new google.maps.InfoWindow({
            content: `
                <div class="property-info-window">
                    <h5>${property.title}</h5>
                    <p>${property.address}</p>
                    <p>Price: ${property.price ? 'Birr ' + property.price.toLocaleString() : ''}</p>
                    <p>Rent: ${property.rentPerMonth ? 'Birr ' + property.rentPerMonth.toLocaleString() + '/month' : ''}</p>
                    <a href="/Home/PropertyDetails/${property.id}" class="btn btn-sm btn-primary">View Details</a>
                </div>
            `
        });

        marker.addListener('click', () => {
            infoWindow.open(map, marker);
        });
    });
}

// Form validation
function validateForm(formId) {
    const form = document.getElementById(formId);
    if (!form) return true;

    const inputs = form.querySelectorAll('input[required], select[required], textarea[required]');
    let isValid = true;

    inputs.forEach(input => {
        if (!input.value.trim()) {
            isValid = false;
            input.classList.add('is-invalid');
        } else {
            input.classList.remove('is-invalid');
        }
    });

    return isValid;
}

// Image preview for file uploads
function previewImage(input, previewId) {
    const preview = document.getElementById(previewId);
    const file = input.files[0];
    const reader = new FileReader();

    reader.onloadend = function () {
        preview.src = reader.result;
        preview.style.display = 'block';
    }

    if (file) {
        reader.readAsDataURL(file);
    } else {
        preview.src = '';
        preview.style.display = 'none';
    }
}

// Payment calculation
function calculatePayment(totalAmount, months) {
    if (months <= 0) return totalAmount;
    return (totalAmount / months).toFixed(2);
}

// Search functionality
function searchProperties() {
    const searchTerm = document.getElementById('searchInput').value.toLowerCase();
    const propertyCards = document.querySelectorAll('.property-card');

    propertyCards.forEach(card => {
        const title = card.querySelector('.card-title').textContent.toLowerCase();
        const address = card.querySelector('.card-text').textContent.toLowerCase();
        const description = card.querySelector('.card-text').textContent.toLowerCase();

        if (title.includes(searchTerm) || address.includes(searchTerm) || description.includes(searchTerm)) {
            card.style.display = 'block';
        } else {
            card.style.display = 'none';
        }
    });
}

// Filter properties
function filterProperties() {
    const propertyType = document.getElementById('propertyTypeFilter').value;
    const minPrice = document.getElementById('minPriceFilter').value;
    const maxPrice = document.getElementById('maxPriceFilter').value;
    const bedrooms = document.getElementById('bedroomsFilter').value;

    // Implement filtering logic here
    // You would typically make an AJAX call to the server
    console.log('Filtering properties:', { propertyType, minPrice, maxPrice, bedrooms });
}

// Initialize datepickers
$(function () {
    $('.datepicker').datepicker({
        format: 'yyyy-mm-dd',
        autoclose: true,
        todayHighlight: true
    });
});

// Load Google Maps API
function loadGoogleMaps() {
    const script = document.createElement('script');
    script.src = `https://maps.googleapis.com/maps/api/js?key=YOUR_GOOGLE_MAPS_API_KEY&callback=initMap`;
    script.async = true;
    script.defer = true;
    document.head.appendChild(script);
}

// Initialize when document is ready
$(document).ready(function () {
    // Load Google Maps if needed
    if (document.getElementById('propertyMap')) {
        loadGoogleMaps();
    }

    // Handle form submissions
    $('form').submit(function () {
        const formId = $(this).attr('id');
        return validateForm(formId);
    });

    // Handle image preview
    $('.image-upload').change(function () {
        const previewId = $(this).data('preview');
        previewImage(this, previewId);
    });

    // Handle payment calculation
    $('#installmentMonths').change(function () {
        const totalAmount = parseFloat($('#totalAmount').val()) || 0;
        const months = parseInt($(this).val()) || 1;
        const monthlyPayment = calculatePayment(totalAmount, months);
        $('#monthlyPayment').text(monthlyPayment.toLocaleString());
    });
});