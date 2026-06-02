document.addEventListener('DOMContentLoaded', () => {
    lucide.createIcons();

    // --- Sample Data ---
    const sampleIncidents = [
        { id: 'INC-001', name: 'Ikram', type: 'Logiciel', desc: 'Erreur 503', tech: 'Mustapha', status: 'En cours', report: '' },
        { id: 'INC-002', name: 'Amine', type: 'Réseau', desc: 'Pas de connexion', tech: 'Reda', status: 'Fermé', report: 'Le câble réseau était débranché.' },
        { id: 'INC-003', name: 'Fati', type: 'Matériel', desc: 'Impressions impossibles', tech: 'Akram', status: 'Fermé', report: "Réinstallation du pilote d'impression." },
        { id: 'INC-004', name: 'Salma', type: 'Logiciel', desc: 'Logiciel CRM lent', tech: 'Mustapha', status: 'En cours', report: '' },
        { id: 'INC-005', name: 'Yassine', type: 'Réseau', desc: 'Serveur inaccessible', tech: 'Reda', status: 'En cours', report: '' },
        { id: 'INC-006', name: 'Nadia', type: 'Matériel', desc: 'Souris ne fonctionne plus', tech: 'Akram', status: 'En cours', report: '' },
        { id: 'INC-007', name: 'Karim', type: 'Logiciel', desc: 'Outlook ne se synchronise pas', tech: 'Mustapha', status: 'Fermé', report: 'Cache Outlook vidé et profil recréé.' },
        { id: 'INC-008', name: 'Leila', type: 'Matériel', desc: 'Écran noir', tech: 'Akram', status: 'En cours', report: '' }
    ];

    const sampleTechnicians = [
        { name: 'Mustapha', matricule: 'IT-001', resolved: 1250, ongoing: 5, hireDate: '12-août-2019' },
        { name: 'Akram', matricule: 'IT-002', resolved: 1100, ongoing: 3, hireDate: '05-sept-2020' },
        { name: 'Reda', matricule: 'IT-003', resolved: 950, ongoing: 8, hireDate: '21-janv-2021' },
        { name: 'Amine', matricule: 'IT-004', resolved: 800, ongoing: 2, hireDate: '15-juin-2021' },
        { name: 'Samira', matricule: 'IT-005', resolved: 750, ongoing: 4, hireDate: '01-févr-2022' },
        { name: 'Youssef', matricule: 'IT-006', resolved: 600, ongoing: 6, hireDate: '10-mars-2022' },
        { name: 'Fatima', matricule: 'IT-007', resolved: 500, ongoing: 1, hireDate: '30-juil-2022' }
    ];
    
    const sampleDayIncidents = [
        { id: 'DAY-001', name: 'Ikram', desc: 'Erreur 503', autoAssigned: 'Non', iaSuggestion: 'Mustapha' },
        { id: 'DAY-002', name: 'Nadia', desc: 'Souris ne fonctionne plus', autoAssigned: 'Oui', iaSuggestion: 'Akram' },
        { id: 'DAY-003', name: 'Salma', desc: 'Logiciel CRM lent', autoAssigned: 'Non', iaSuggestion: 'Mustapha' },
        { id: 'DAY-004', name: 'Yassine', desc: 'Serveur inaccessible', autoAssigned: 'Non', iaSuggestion: 'Reda' },
        { id: 'DAY-005', name: 'Leila', desc: 'Écran noir', autoAssigned: 'Oui', iaSuggestion: 'Akram' }
    ];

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

    // --- Chart Logic ---
    function createSatisfactionChart(canvasId) {
        const ctx = document.getElementById(canvasId);
        if (!ctx) return;
        new Chart(ctx, {
            type: 'line',
            data: {
                labels: ['Jan', 'Fév', 'Mar', 'Avr', 'Mai', 'Jui', 'Jul', 'Aoû', 'Sep', 'Oct'],
                datasets: [{
                    label: 'Satisfaction',
                    data: [80, 82, 85, 83, 88, 90, 92, 91, 89, 93],
                    borderColor: '#3b82f6', borderWidth: 2, pointBackgroundColor: '#3b82f6', tension: 0.4, fill: false
                }]
            },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { display: false } } }
        });
    }

    function createTargetChart(canvasId) {
         const ctx = document.getElementById(canvasId);
        if (!ctx) return;
        new Chart(ctx, {
            type: 'bar',
            data: {
                labels: ['Jan', 'Fév', 'Mar', 'Avr', 'Mai', 'Jui'],
                datasets: [
                    { label: 'Logiciel', data: [65, 59, 80, 81, 56, 55], backgroundColor: '#22c55e', borderRadius: 4 },
                    { label: 'Matériel', data: [70, 65, 85, 85, 60, 60], backgroundColor: '#facc15', borderRadius: 4 }
                ]
            },
            options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } }, scales: { x: { grid: { display: false } } } }
        });
    }

    createSatisfactionChart('satisfactionChart');
    createTargetChart('targetChart');
    createSatisfactionChart('satisfactionChart2');
    createTargetChart('targetChart2');

    // --- Incident Actions Logic ---
    const viewReportModal = document.getElementById('view-report-modal');
    const reportContent = document.getElementById('report-content');
    const viewReportCloseBtn = document.getElementById('view-report-close-btn');

    document.body.addEventListener('click', (e) => {
        const target = e.target;
        if (!target.classList.contains('incident-actions-btn')) return;
        
        const row = target.closest('tr');
        const status = row.dataset.status;
        
        if (status === 'Fermé') {
            const report = row.dataset.resolutionReport || "Aucun rapport de résolution n'a été fourni.";
            reportContent.textContent = report;
            viewReportModal.classList.remove('hidden');
        }
    });
    if(viewReportCloseBtn) viewReportCloseBtn.addEventListener('click', () => viewReportModal.classList.add('hidden'));

    // --- IA Config Logic ---
    const assignmentCards = document.querySelectorAll('.assignment-card');
    assignmentCards.forEach(card => {
        const suggestions = card.querySelectorAll('.ia-suggestion');
        const manualSelect = card.querySelector('.manual-assign-select');
        const assignBtn = card.querySelector('.assign-btn');
        const incidentId = card.dataset.incidentId;
        const timerEl = card.querySelector('.countdown-timer');
        let timeLeft = parseInt(timerEl.dataset.startTime, 10);
        
        const intervalId = setInterval(() => {
            if (card.closest('body')) {
                timeLeft--;
                const minutes = Math.floor(timeLeft / 60);
                const seconds = timeLeft % 60;
                timerEl.textContent = `${minutes.toString().padStart(2, '0')}:${seconds.toString().padStart(2, '0')}`;
                if (timeLeft <= 0) {
                    clearInterval(intervalId);
                    card.innerHTML = `<div class="text-center p-4"><p class="font-semibold">Incident ${incidentId} affecté automatiquement par l'IA.</p></div>`;
                }
            } else {
                clearInterval(intervalId);
            }
        }, 1000);

        suggestions.forEach(suggestion => {
            suggestion.addEventListener('click', () => {
                suggestions.forEach(s => s.classList.remove('selected'));
                suggestion.classList.add('selected');
                manualSelect.value = suggestion.textContent;
            });
        });

        assignBtn.addEventListener('click', () => {
            const selectedTechnician = manualSelect.value;
            if (selectedTechnician === 'Choisir un technicien...') {
                showModal("Erreur", "Veuillez sélectionner un technicien.", "error");
                return;
            }
            clearInterval(intervalId);
            card.innerHTML = `<div class="text-center p-4"><p class="font-semibold">Incident ${incidentId} affecté à ${selectedTechnician}.</p></div>`;
            showModal("Succès", `Incident ${incidentId} a été affecté à ${selectedTechnician}.`, "success");
        });
    });

    // --- General Modal Logic ---
    const modal = document.getElementById('notification-modal');
    const modalCloseBtn = document.getElementById('modal-close-btn');
    const modalTitle = document.getElementById('modal-title');
    const modalMessage = document.getElementById('modal-message');
    const modalIconContainer = document.getElementById('modal-icon-container');

    function showModal(title, message, type = 'info') {
        modalTitle.textContent = title;
        modalMessage.textContent = message;
        
        let iconHtml, iconBgClass;
        switch (type) {
            case 'success':
                iconHtml = '<i data-lucide="check-circle-2" class="h-6 w-6 text-green-600"></i>';
                iconBgClass = 'bg-green-100';
                break;
            case 'error':
                iconHtml = '<i data-lucide="x-circle" class="h-6 w-6 text-red-600"></i>';
                iconBgClass = 'bg-red-100';
                break;
            case 'info':
            default:
                 iconHtml = '<i data-lucide="alert-circle" class="h-6 w-6 text-blue-600"></i>';
                iconBgClass = 'bg-blue-100';
                break;
        }
        modalIconContainer.innerHTML = iconHtml;
        modalIconContainer.className = `mx-auto flex items-center justify-center h-12 w-12 rounded-full ${iconBgClass} mb-4`;
        
        lucide.createIcons();
        modal.classList.remove('hidden');
    }

    if(modalCloseBtn) modalCloseBtn.addEventListener('click', () => modal.classList.add('hidden'));

    // --- Pagination & Filtering Logic ---
    const rowsPerPage = 6;

    function setupPagination(tableBodyId, paginationContainerId, data) {
        const tableBody = document.getElementById(tableBodyId);
        const paginationContainer = document.getElementById(paginationContainerId);
        let currentPage = 1;
        let filteredData = [...data];

        function displayRows(page) {
            tableBody.innerHTML = '';
            page--; // adjust for 0-based index

            const start = rowsPerPage * page;
            const end = start + rowsPerPage;
            const paginatedItems = filteredData.slice(start, end);

            paginatedItems.forEach(item => {
                let rowHtml = '';
                if (tableBodyId.includes('incidents')) {
                    const statusClass = item.status === 'En cours' ? 'bg-yellow-400' : 'bg-green-500';
                    rowHtml = `
                        <tr data-status="${item.status}" data-resolution-report="${item.report}" data-type="${item.type}" class="border-b border-gray-200 hover:bg-gray-50">
                            <td class="py-3 px-4 text-sm font-semibold">${item.name}</td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.type}</td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.desc}</td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.tech}</td>
                            <td class="py-3 px-4"><span class="${statusClass} text-white text-xs font-semibold px-3 py-1 rounded-full">${item.status}</span></td>
                            <td class="py-3 px-4 text-right relative"><i data-lucide="more-vertical" class="w-5 h-5 text-gray-400 cursor-pointer incident-actions-btn"></i></td>
                        </tr>`;
                } else {
                     rowHtml = `
                        <tr class="border-b border-gray-200 hover:bg-gray-50">
                            <td class="py-3 px-4 text-sm font-semibold flex items-center space-x-3">
                                <img src="https://placehold.co/32x32/a78bfa/ffffff?text=${item.name.charAt(0)}" class="w-8 h-8 rounded-full" />
                                <span>${item.name}</span>
                            </td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.matricule}</td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.resolved}</td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.ongoing}</td>
                            <td class="py-3 px-4 text-sm text-gray-500">${item.hireDate}</td>
                            <td class="py-3 px-4 text-right relative"><i data-lucide="more-vertical" class="w-5 h-5 text-gray-400 cursor-pointer"></i></td>
                        </tr>`;
                }
                tableBody.innerHTML += rowHtml;
            });
            lucide.createIcons();
        }

        function setupPaginationButtons() {
            paginationContainer.innerHTML = '';
            const pageCount = Math.ceil(filteredData.length / rowsPerPage);
            if (pageCount <= 1) return;
            for (let i = 1; i <= pageCount; i++) {
                const btn = document.createElement('button');
                btn.innerText = i;
                btn.classList.add('pagination-link', 'px-4', 'py-2', 'rounded-md', 'hover:bg-gray-100');
                if (i === currentPage) {
                    btn.classList.add('active');
                }
                btn.addEventListener('click', () => {
                    currentPage = i;
                    displayRows(currentPage);
                    const currentActive = paginationContainer.querySelector('.active');
                    if(currentActive) currentActive.classList.remove('active');
                    btn.classList.add('active');
                });
                paginationContainer.appendChild(btn);
            }
        }

        function filterData(type) {
            if (type === 'Tous') {
                filteredData = [...data];
            } else {
                filteredData = data.filter(item => item.type === type);
            }
            currentPage = 1;
            displayRows(currentPage);
            setupPaginationButtons();
        }
        
        displayRows(currentPage);
        setupPaginationButtons();

        return { filterData };
    }

    const incidentManager = setupPagination('incidents-table-body', 'incidents-pagination', sampleIncidents);
    setupPagination('technicians-table-body', 'technicians-pagination', sampleTechnicians);
    
    // --- Day Incidents Table Logic (MODIFIED) ---
    const dayIncidentsTableBody = document.getElementById('day-incidents-table-body');
    sampleDayIncidents.forEach(incident => {
        const row = document.createElement('tr');
        row.className = "border-b border-gray-200 hover:bg-gray-50";

        let actionsCellHtml = '';

        if (incident.autoAssigned === 'Oui') {
            // If auto-assigned, show a confirmation message and no button
            actionsCellHtml = `
                <td class="py-3 px-4 text-sm">
                    <div class="flex items-center gap-2 text-green-600">
                        <i data-lucide="check-circle-2" class="w-4 h-4"></i>
                        <span class="font-semibold">Affecté automatiquement</span>
                    </div>
                </td>
            `;
        } else {
            // Otherwise, show the suggestion and the validation button
            const techSuggestion = `<span class="bg-indigo-100 text-indigo-700 px-2 py-1 rounded-full text-xs font-medium">${incident.iaSuggestion}</span>`;
            actionsCellHtml = `
                <td class="py-3 px-4 text-sm">
                    <div class="flex items-center gap-2">
                        <div class="flex flex-wrap gap-1">${techSuggestion}</div>
                        <button class="bg-green-500 text-white p-1 rounded-md hover:bg-green-600 validate-assignment-btn ml-auto flex-shrink-0"><i data-lucide="check" class="w-4 h-4"></i></button>
                    </div>
                </td>
            `;
        }

        row.innerHTML = `
            <td class="py-3 px-4 text-sm font-semibold">${incident.name}</td>
            <td class="py-3 px-4 text-sm text-gray-500">${incident.desc}</td>
            <td class="py-3 px-4 text-sm text-gray-500">${incident.autoAssigned}</td>
            ${actionsCellHtml}
        `;
        dayIncidentsTableBody.appendChild(row);
    });
    
    // Render any new icons
    lucide.createIcons(); 

    // This event listener will now only work for buttons that exist (i.e., where autoAssigned is 'Non')
    dayIncidentsTableBody.addEventListener('click', (e) => {
        if(e.target.closest('.validate-assignment-btn')) {
            const row = e.target.closest('tr');
            row.classList.add('opacity-50', 'pointer-events-none');
            showModal('Succès', 'Affectation validée.', 'success');
        }
    });


    // Filter logic
    const filterBtn = document.getElementById('filter-btn');
    const filterDropdown = document.getElementById('filter-dropdown');
    const filterOptions = document.querySelectorAll('.filter-option');
    const filterAllBtn = document.getElementById('filter-all');

    filterBtn.addEventListener('click', () => filterDropdown.classList.toggle('hidden'));
    document.addEventListener('click', (e) => {
        if (!filterBtn.contains(e.target) && !filterDropdown.contains(e.target)) {
            filterDropdown.classList.add('hidden');
        }
    });

    filterOptions.forEach(option => {
        option.addEventListener('click', (e) => {
            e.preventDefault();
            const filterType = e.target.dataset.filter;
            incidentManager.filterData(filterType);
            filterDropdown.classList.add('hidden');
        });
    });
    filterAllBtn.addEventListener('click', () => incidentManager.filterData('Tous'));

});