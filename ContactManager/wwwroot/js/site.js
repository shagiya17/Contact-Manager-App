document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll(".alert-success").forEach((alertElement) => {
        window.setTimeout(() => {
            if (window.bootstrap) {
                bootstrap.Alert.getOrCreateInstance(alertElement).close();
            }
        }, 5000);
    });

    const form = document.querySelector("form[data-unsaved-changes]");
    const modalElement = document.getElementById("unsavedChangesModal");

    if (!form || !modalElement || !window.bootstrap) {
        return;
    }

    const confirmationModal = new bootstrap.Modal(modalElement);
    let hasUnsavedChanges = false;
    let isSaving = false;
    let pendingUrl = null;

    form.addEventListener("input", () => {
        hasUnsavedChanges = true;
    });
    form.addEventListener("change", () => {
        hasUnsavedChanges = true;
    });

    form.addEventListener("submit", () => {
        const jqueryValidation = window.jQuery && window.jQuery(form).data("validator");
        if (form.checkValidity() && (!jqueryValidation || window.jQuery(form).valid())) {
            isSaving = true;
        }
    });

    document.addEventListener("click", (event) => {
        const link = event.target instanceof Element ? event.target.closest("a[href]") : null;
        if (!link || !hasUnsavedChanges || isSaving || link.target === "_blank" || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) {
            return;
        }

        const destination = new URL(link.href, window.location.href);
        if (destination.href === window.location.href) {
            return;
        }

        event.preventDefault();
        pendingUrl = destination.href;
        confirmationModal.show();
    });

    document.getElementById("leaveWithoutSaving").addEventListener("click", () => {
        if (pendingUrl) {
            const destination = pendingUrl;
            hasUnsavedChanges = false;
            isSaving = true;
            window.location.assign(destination);
        }
    });

    modalElement.addEventListener("hidden.bs.modal", () => {
        pendingUrl = null;
    });

    window.addEventListener("beforeunload", (event) => {
        if (hasUnsavedChanges && !isSaving) {
            event.preventDefault();
            event.returnValue = "";
        }
    });
});
