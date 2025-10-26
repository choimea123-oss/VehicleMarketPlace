// ===================================
// SIGNALR CONNECTION
// ===================================
let connection = null;

function initializeSignalR() {
    connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/inventory")
        .withAutomaticReconnect()
        .build();

    // Stock update handler
    connection.on("ReceiveStockUpdate", function (data) {
        console.log("Stock update received:", data);
        showNotification("Stock Update", `${data.vehicleName} stock changed to ${data.newStock}`, "info");
        
        // Update UI if on relevant page
        updateStockDisplay(data.unitId, data.newStock, data.stockLevel);
    });

    // New unit handler
    connection.on("ReceiveNewUnit", function (data) {
        console.log("New unit added:", data);
        showNotification("New Vehicle", `${data.vehicleName} added by ${data.companyName}`, "success");
    });

    // Payment notification handler
    connection.on("ReceivePaymentNotification", function (data) {
        console.log("Payment received:", data);
        const paymentType = data.isFullPayment ? "Full Payment" : "Partial Payment";
        showNotification(paymentType, `₱${data.amount.toLocaleString()} received for ${data.vehicleName}`, "success");
    });

    // Sale notification handler
    connection.on("ReceiveSaleNotification", function (data) {
        console.log("Sale completed:", data);
        showNotification("Sale Completed", `${data.vehicleName} sold for ₱${data.totalAmount.toLocaleString()}`, "success");
    });

    // New owner notification (for admins)
    connection.on("ReceiveNewOwnerNotification", function (data) {
        console.log("New owner registration:", data);
        showNotification("New Owner Registration", `${data.ownerName} from ${data.companyName} is pending verification`, "info");
    });

    // Verification notification (for owners)
    connection.on("ReceiveVerificationNotification", function (data) {
        console.log("Verification status:", data);
        const type = data.isApproved ? "success" : "danger";
        showNotification("Account Verification", data.message, type);
    });

    // Commission notification
    connection.on("ReceiveCommissionNotification", function (data) {
        console.log("Commission paid:", data);
        showNotification("Commission Paid", `₱${data.commissionAmount.toLocaleString()} - ${data.message}`, "success");
    });

    // Connection status handlers
    connection.onreconnecting((error) => {
        console.log("SignalR reconnecting:", error);
        showNotification("Connection", "Reconnecting to server...", "warning");
    });

    connection.onreconnected((connectionId) => {
        console.log("SignalR reconnected:", connectionId);
        showNotification("Connection", "Reconnected to server", "success");
        joinUserGroup();
    });

    connection.onclose((error) => {
        console.log("SignalR connection closed:", error);
    });

    // Start connection
    connection.start()
        .then(() => {
            console.log("SignalR connected");
            joinUserGroup();
        })
        .catch(err => console.error("SignalR connection error:", err));
}

// Join user-specific group for targeted notifications
function joinUserGroup() {
    const userType = document.body.dataset.userType;
    const userId = document.body.dataset.userId;

    if (userType && userId && connection && connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("JoinUserGroup", userType, parseInt(userId))
            .catch(err => console.error("Error joining user group:", err));
    }
}

// Update stock display on page
function updateStockDisplay(unitId, newStock, stockLevel) {
    const stockElement = document.querySelector(`[data-unit-id="${unitId}"] .stock-level`);
    if (stockElement) {
        stockElement.textContent = newStock;
        
        // Update badge color
        const badge = stockElement.closest('.badge');
        if (badge) {
            badge.className = 'badge';
            if (stockLevel === 'Low') {
                badge.classList.add('badge-low');
            } else if (stockLevel === 'Moderate') {
                badge.classList.add('badge-moderate');
            } else {
                badge.classList.add('badge-high');
            }
        }
    }
}

// ===================================
// NOTIFICATION SYSTEM
// ===================================
function showNotification(title, message, type = "info") {
    const notificationContainer = document.getElementById('notificationContainer') || createNotificationContainer();
    
    const notification = document.createElement('div');
    notification.className = `alert alert-${type} alert-dismissible fade show notification-toast`;
    notification.innerHTML = `
        <strong>${title}:</strong> ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    
    notificationContainer.appendChild(notification);
    
    // Auto-dismiss after 5 seconds
    setTimeout(() => {
        notification.classList.remove('show');
        setTimeout(() => notification.remove(), 300);
    }, 5000);
}

function createNotificationContainer() {
    const container = document.createElement('div');
    container.id = 'notificationContainer';
    container.style.cssText = `
        position: fixed;
        top: 80px;
        right: 20px;
        z-index: 9999;
        max-width: 400px;
    `;
    document.body.appendChild(container);
    return container;
}

// ===================================
// CONFIRMATION MODALS
// ===================================
function confirmAction(title, message, confirmCallback) {
    const modalHtml = `
        <div class="modal fade" id="confirmModal" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">${title}</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        ${message}
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancel</button>
                        <button type="button" class="btn btn-danger" id="confirmBtn">Confirm</button>
                    </div>
                </div>
            </div>
        </div>
    `;
    
    // Remove existing modal if any
    const existingModal = document.getElementById('confirmModal');
    if (existingModal) {
        existingModal.remove();
    }
    
    // Add new modal
    document.body.insertAdjacentHTML('beforeend', modalHtml);
    
    const modal = new bootstrap.Modal(document.getElementById('confirmModal'));
    const confirmBtn = document.getElementById('confirmBtn');
    
    confirmBtn.addEventListener('click', () => {
        modal.hide();
        confirmCallback();
    });
    
    modal.show();
    
    // Clean up after modal is hidden
    document.getElementById('confirmModal').addEventListener('hidden.bs.modal', function () {
        this.remove();
    });
}

// ===================================
// IMAGE GALLERY & ZOOM
// ===================================
function initializeImageGallery() {
    const galleryImages = document.querySelectorAll('.image-gallery img');
    
    galleryImages.forEach(img => {
        img.addEventListener('click', function() {
            showImageModal(this.src, this.alt);
        });
    });
}

function showImageModal(src, alt) {
    const modalHtml = `
        <div class="modal fade" id="imageModal" tabindex="-1">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">${alt}</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body text-center">
                        <img src="${src}" alt="${alt}" class="img-fluid" style="max-height: 70vh;">
                    </div>
                </div>
            </div>
        </div>
    `;
    
    const existingModal = document.getElementById('imageModal');
    if (existingModal) {
        existingModal.remove();
    }
    
    document.body.insertAdjacentHTML('beforeend', modalHtml);
    const modal = new bootstrap.Modal(document.getElementById('imageModal'));
    modal.show();
    
    document.getElementById('imageModal').addEventListener('hidden.bs.modal', function () {
        this.remove();
    });
}

// ===================================
// FORM VALIDATION
// ===================================
function validateForm(formId) {
    const form = document.getElementById(formId);
    if (!form) return false;
    
    let isValid = true;
    const inputs = form.querySelectorAll('input[required], select[required], textarea[required]');
    
    inputs.forEach(input => {
        if (!input.value.trim()) {
            input.classList.add('is-invalid');
            isValid = false;
        } else {
            input.classList.remove('is-invalid');
            input.classList.add('is-valid');
        }
    });
    
    return isValid;
}

// ===================================
// FILE UPLOAD PREVIEW
// ===================================
function setupFileUploadPreview(inputId, previewContainerId) {
    const input = document.getElementById(inputId);
    const previewContainer = document.getElementById(previewContainerId);
    
    if (!input || !previewContainer) return;
    
    input.addEventListener('change', function(e) {
        previewContainer.innerHTML = '';
        const files = Array.from(e.target.files);
        
        files.forEach((file, index) => {
            if (file.type.startsWith('image/')) {
                const reader = new FileReader();
                reader.onload = function(e) {
                    const img = document.createElement('img');
                    img.src = e.target.result;
                    img.className = 'img-thumbnail m-2';
                    img.style.width = '150px';
                    img.style.height = '150px';
                    img.style.objectFit = 'cover';
                    previewContainer.appendChild(img);
                };
                reader.readAsDataURL(file);
            }
        });
    });
}

// ===================================
// SEARCH FUNCTIONALITY
// ===================================
function setupSearch(inputId, resultsContainerId) {
    const input = document.getElementById(inputId);
    const resultsContainer = document.getElementById(resultsContainerId);
    
    if (!input) return;
    
    let debounceTimer;
    input.addEventListener('input', function() {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            const query = this.value.trim();
            if (query.length >= 3) {
                performSearch(query, resultsContainer);
            } else if (resultsContainer) {
                resultsContainer.innerHTML = '';
            }
        }, 300);
    });
}

function performSearch(query, resultsContainer) {
    // This would typically make an AJAX call to the server
    console.log('Searching for:', query);
    // Implement actual search logic here
}

// ===================================
// CURRENCY FORMATTING
// ===================================
function formatCurrency(amount) {
    return '₱' + parseFloat(amount).toLocaleString('en-PH', {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

function setupCurrencyInputs() {
    const currencyInputs = document.querySelectorAll('input[data-currency]');
    
    currencyInputs.forEach(input => {
        input.addEventListener('blur', function() {
            const value = parseFloat(this.value.replace(/[^0-9.]/g, ''));
            if (!isNaN(value)) {
                this.value = value.toFixed(2);
            }
        });
    });
}

// ===================================
// INITIALIZATION
// ===================================
document.addEventListener('DOMContentLoaded', function() {
    // Initialize SignalR
    initializeSignalR();
    
    // Initialize image gallery
    initializeImageGallery();
    
    // Setup currency inputs
    setupCurrencyInputs();
    
    // Add smooth scrolling
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const target = document.querySelector(this.getAttribute('href'));
            if (target) {
                target.scrollIntoView({ behavior: 'smooth' });
            }
        });
    });
    
    // Form validation on submit
    document.querySelectorAll('form').forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!this.checkValidity()) {
                e.preventDefault();
                e.stopPropagation();
            }
            this.classList.add('was-validated');
        });
    });
});

// ===================================
// UTILITY FUNCTIONS
// ===================================
function copyToClipboard(text) {
    navigator.clipboard.writeText(text).then(() => {
        showNotification('Copied', 'Text copied to clipboard', 'success');
    }).catch(err => {
        console.error('Failed to copy:', err);
    });
}

function printElement(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        const printWindow = window.open('', '', 'height=600,width=800');
        printWindow.document.write('<html><head><title>Print</title>');
        printWindow.document.write('<link rel="stylesheet" href="/css/site.css">');
        printWindow.document.write('</head><body>');
        printWindow.document.write(element.innerHTML);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        printWindow.print();
    }
}

function exportToCSV(tableId, filename) {
    const table = document.getElementById(tableId);
    if (!table) return;
    
    let csv = [];
    const rows = table.querySelectorAll('tr');
    
    rows.forEach(row => {
        const cols = row.querySelectorAll('td, th');
        const csvRow = Array.from(cols).map(col => `"${col.textContent.trim()}"`).join(',');
        csv.push(csvRow);
    });
    
    const csvContent = csv.join('\n');
    const blob = new Blob([csvContent], { type: 'text/csv' });
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename || 'export.csv';
    a.click();
    window.URL.revokeObjectURL(url);
}
