document.addEventListener('DOMContentLoaded', () => {
    // Initialize Lucide icons
    lucide.createIcons();

    // --- Navigation Logic ---
    const sidebarLinks = document.querySelectorAll('.sidebar-link');
    const pageViews = document.querySelectorAll('.page-view');

    sidebarLinks.forEach(link => {
        link.addEventListener('click', (e) => {
            e.preventDefault();
            if(link.id === 'logout-btn') return;
            const targetId = link.dataset.target;
            if (!targetId) return;
            sidebarLinks.forEach(l => l.classList.remove('active'));
            link.classList.add('active');
            pageViews.forEach(view => {
                view.id === `${targetId}-view` ? view.classList.remove('hidden') : view.classList.add('hidden');
            });
        });
    });

    // --- General Modal Logic ---
    const modal = document.getElementById('notification-modal');
    const modalCloseBtn = document.getElementById('modal-close-btn');
    const modalTitle = document.getElementById('modal-title');
    const modalMessage = document.getElementById('modal-message');
    const modalIconContainer = document.getElementById('modal-icon-container');

    function showModal(title, message, type = 'success') {
        modalTitle.textContent = title;
        modalMessage.textContent = message;
        
        let iconHtml, iconBgClass;
        switch (type) {
            case 'error':
                iconHtml = '<i data-lucide="x-circle" class="h-6 w-6 text-red-600"></i>';
                iconBgClass = 'bg-red-100';
                break;
            case 'info':
                iconHtml = '<i data-lucide="alert-circle" class="h-6 w-6 text-blue-600"></i>';
                iconBgClass = 'bg-blue-100';
                break;
            case 'success':
            default:
                iconHtml = '<i data-lucide="check-circle-2" class="h-6 w-6 text-green-600"></i>';
                iconBgClass = 'bg-green-100';
                break;
        }
        modalIconContainer.innerHTML = iconHtml;
        modalIconContainer.className = `mx-auto flex items-center justify-center h-12 w-12 rounded-full ${iconBgClass} mb-4`;
        
        lucide.createIcons();
        modal.classList.remove('hidden');
    }

    modalCloseBtn.addEventListener('click', () => modal.classList.add('hidden'));
    
    // --- Incident Actions Logic ---
    const actionsMenu = document.getElementById('incident-actions-menu');
    const editBtn = document.getElementById('edit-incident-btn');
    const cancelBtn = document.getElementById('cancel-incident-btn');

    function handleIncidentActions(e) {
        const target = e.target;
        if (!target.classList.contains('incident-actions-btn')) return;

        // Close any open menu first
        actionsMenu.classList.add('hidden');

        const row = target.closest('tr');
        const status = row.dataset.status;
        const ticketId = row.dataset.ticketId;

        if (status === 'Fermé') {
            showModal('Action impossible', 'Cet incident est déjà résolu. Aucune action ne peut être effectuée.', 'info');
        } else {
            // Position and show the menu
            const rect = target.getBoundingClientRect();
            actionsMenu.style.top = `${rect.bottom + window.scrollY}px`;
            actionsMenu.style.left = `${rect.left + window.scrollX - actionsMenu.offsetWidth}px`;
            actionsMenu.dataset.ticketId = ticketId;
            actionsMenu.classList.remove('hidden');
        }
    }
    
    // Close menu when clicking outside
    document.addEventListener('click', (e) => {
        if (!actionsMenu.contains(e.target) && !e.target.classList.contains('incident-actions-btn')) {
            actionsMenu.classList.add('hidden');
        }
    });

    document.getElementById('dashboard-incidents-tbody').addEventListener('click', handleIncidentActions);
    document.getElementById('my-incidents-tbody').addEventListener('click', handleIncidentActions);
    
    editBtn.addEventListener('click', (e) => {
        e.preventDefault();
        const ticketId = actionsMenu.dataset.ticketId;
        actionsMenu.classList.add('hidden');
        showModal('Action "Modifier"', `L'action de modification pour le ticket #${ticketId} serait déclenchée ici.`, 'info');
    });

    cancelBtn.addEventListener('click', (e) => {
        e.preventDefault();
        const ticketId = actionsMenu.dataset.ticketId;
        actionsMenu.classList.add('hidden');
        // Ici tu pourrais afficher une confirmation avant suppression
        showModal('Action "Annuler"', `L'action d'annulation pour le ticket #${ticketId} serait déclenchée ici après confirmation.`, 'error');
    });


    // --- Form Submission Mocks ---
    // --- Logique de Création d'Incident (Connectée au Back-End) ---
    document.getElementById('create-ticket-form').addEventListener('submit', async (e) => {
        e.preventDefault(); // Empêche la page de se recharger

        // 1. Récupérer les données du formulaire
        let typeRaw = document.getElementById('incident-type').value.trim().toLowerCase();
        let typeFormatted = null;
        if (typeRaw === 'logiciel') typeFormatted = 'Logiciel';
        else if (typeRaw === 'matériel' || typeRaw === 'materiel') typeFormatted = 'Matériel';
        else {
            showModal('Erreur', 'Type d\'incident invalide.', 'error');
            return;
        }

        const incidentData = {
            sujet: document.getElementById('subject').value.trim(),
            type: typeFormatted,
            description: document.getElementById('description').value.trim(),
            utilisateur_id: 1 // IMPORTANT : Cet ID doit venir de l'utilisateur connecté. On met 1 en exemple.
        };

        // Validation simple des champs
        if (!incidentData.sujet || !incidentData.description) {
            showModal('Erreur', 'Veuillez remplir tous les champs obligatoires.', 'error');
            return;
        }

        // 2. Envoyer les données au serveur avec fetch
        try {
            const response = await fetch('http://localhost:3000/api/incidents', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(incidentData),
            });

            const result = await response.json();

            // 3. Gérer la réponse du serveur
            if (response.ok) {
                showModal('Appel créé !', `Votre ticket a été soumis avec succès. ID: #${result.incident.id_incident}`);
                e.target.reset(); // Vider le formulaire
            } else {
                showModal('Erreur', result.error || 'Une erreur est survenue.', 'error');
            }

        } catch (error) {
            showModal('Erreur Réseau', 'Impossible de contacter le serveur.', 'error');
        }
    });

    document.getElementById('profile-form').addEventListener('submit', (e) => {
        e.preventDefault();
        showModal('Profil mis à jour !', 'Vos informations ont été enregistrées.');
    });

    document.getElementById('logout-btn').addEventListener('click', (e) => {
        e.preventDefault();
        showModal('Déconnexion', 'Vous avez été déconnecté.', 'info');
    });

});
