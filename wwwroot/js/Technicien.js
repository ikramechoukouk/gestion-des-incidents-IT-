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

            function showModal(title, message, type = 'info') {
                modalTitle.textContent = title;
                modalMessage.textContent = message;
                
                let iconHtml, iconBgClass;
                switch (type) {
                    case 'success':
                        iconHtml = '<i data-lucide="check-circle-2" class="h-6 w-6 text-green-600"></i>';
                        iconBgClass = 'bg-green-100';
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

            modalCloseBtn.addEventListener('click', () => modal.classList.add('hidden'));
            
            // --- Incident Actions Logic ---
            const actionsMenu = document.getElementById('incident-actions-menu');
            const resolveModal = document.getElementById('resolve-incident-modal');
            const resolveForm = document.getElementById('resolve-incident-form');
            const resolveTicketIdInput = document.getElementById('resolve-ticket-id');
            const resolveCancelBtn = document.getElementById('resolve-modal-cancel-btn');
            const viewReportModal = document.getElementById('view-report-modal');
            const reportContent = document.getElementById('report-content');
            const viewReportCloseBtn = document.getElementById('view-report-close-btn');

            function handleIncidentActions(e) {
                const target = e.target;
                if (!target.classList.contains('incident-actions-btn')) return;

                actionsMenu.classList.add('hidden');

                const row = target.closest('tr');
                const status = row.dataset.status;
                const ticketId = row.dataset.ticketId;

                if (status === 'Fermé') {
                    const report = row.dataset.resolutionReport || "Aucun rapport de résolution n'a été fourni pour cet incident.";
                    reportContent.textContent = report;
                    viewReportModal.classList.remove('hidden');
                } else {
                    const rect = target.getBoundingClientRect();
                    actionsMenu.style.top = `${rect.bottom + window.scrollY}px`;
                    actionsMenu.style.left = `${rect.left + window.scrollX - actionsMenu.offsetWidth}px`;
                    actionsMenu.dataset.ticketId = ticketId;
                    actionsMenu.classList.remove('hidden');
                }
            }
            
            document.body.addEventListener('click', (e) => {
                if (!actionsMenu.contains(e.target) && !e.target.classList.contains('incident-actions-btn')) {
                    actionsMenu.classList.add('hidden');
                }
                 handleIncidentActions(e);
            });
            
            viewReportCloseBtn.addEventListener('click', () => viewReportModal.classList.add('hidden'));

            document.getElementById('resolve-incident-btn').addEventListener('click', (e) => {
                e.preventDefault();
                const ticketId = actionsMenu.dataset.ticketId;
                actionsMenu.classList.add('hidden');
                resolveTicketIdInput.value = ticketId;
                resolveModal.classList.remove('hidden');
            });

            resolveCancelBtn.addEventListener('click', () => {
                resolveForm.reset();
                resolveModal.classList.add('hidden');
            });

            resolveForm.addEventListener('submit', (e) => {
                e.preventDefault();
                const ticketId = resolveTicketIdInput.value;
                const resolutionText = document.getElementById('resolution-description').value;

                const allTicketRows = document.querySelectorAll(`tr[data-ticket-id="${ticketId}"]`);
                allTicketRows.forEach(row => {
                    row.dataset.status = 'Fermé';
                    row.dataset.resolutionReport = resolutionText; // Save the report
                    const statusCell = row.querySelector('.status-cell');
                    if(statusCell) statusCell.innerHTML = `<span class="bg-green-500 text-white text-xs font-semibold px-3 py-1 rounded-full">Fermé</span>`;
                });

                resolveForm.reset();
                resolveModal.classList.add('hidden');
                showModal('Incident résolu', `Le ticket ${ticketId} a été marqué comme résolu.`, 'success');
            });

            // --- Statistics Chart Logic ---
            const statsCtx = document.getElementById('statsChart');
            if (statsCtx) {
                const gradient = statsCtx.getContext('2d').createLinearGradient(0, 0, 0, 300);
                gradient.addColorStop(0, 'rgba(79, 70, 229, 0.5)');
                gradient.addColorStop(1, 'rgba(79, 70, 229, 0)');

                new Chart(statsCtx, {
                    type: 'line',
                    data: {
                        labels: ['Jan', 'Fév', 'Mar', 'Avr', 'Mai', 'Jui', 'Jul', 'Aoû', 'Sep', 'Oct', 'Nov', 'Déc'],
                        datasets: [{
                            label: 'Incidents résolus',
                            data: [12, 19, 15, 21, 18, 22, 19, 25, 23, 28, 26, 30],
                            borderColor: '#4f46e5',
                            backgroundColor: gradient,
                            borderWidth: 2,
                            pointBackgroundColor: '#4f46e5',
                            pointRadius: 4,
                            tension: 0.4,
                            fill: true
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: { legend: { display: false } },
                        scales: {
                            y: { beginAtZero: true, grid: { color: '#e5e7eb' } },
                            x: { grid: { display: false } }
                        }
                    }
                });
            }
        });