namespace GestionIncidents.Services
{
    public class KnowledgeBaseService
    {
        private readonly Dictionary<string, IncidentSolution> _solutions;

        public KnowledgeBaseService()
        {
            _solutions = new Dictionary<string, IncidentSolution>
            {
                // --- HARDWARE SOLUTIONS ---
                {
                    "imprimante_hors_ligne", new IncidentSolution
                    {
                        Title = "Solution pour une imprimante hors ligne",
                        Steps = new List<string>
                        {
                            "1. Vérifiez que l'imprimante est allumée et connectée au même réseau Wi-Fi que votre ordinateur.",
                            "2. Redémarrez l'imprimante, attendez 30 secondes, puis redémarrez votre ordinateur.",
                            "3. Assurez-vous que l'imprimante est bien définie comme imprimante par défaut dans les paramètres.",
                            "4. Exécutez l'utilitaire de résolution des problèmes d'impression de votre système d'exploitation."
                        }
                    }
                },
                {
                    "bourrage_papier", new IncidentSolution
                    {
                        Title = "Solution pour un bourrage papier",
                        Steps = new List<string>
                        {
                           "1. Éteignez l'imprimante et débranchez-la.",
                           "2. Ouvrez tous les capots d'accès.",
                           "3. Tirez doucement le papier coincé dans le sens de la sortie.",
                           "4. Assurez-vous qu'il ne reste aucun petit morceau de papier.",
                           "5. Refermez, rebranchez et allumez."
                        }
                    }
                },
                
                // --- SOFTWARE SOLUTIONS ---
                {
                    "word_ne_fonctionne_pas", new IncidentSolution
                    {
                        Title = "Microsoft Word ne répond pas ou ne démarre pas",
                        Steps = new List<string>
                        {
                            "1. Fermez Word via le Gestionnaire des tâches (Ctrl+Shift+Echap).",
                            "2. Redémarrez votre ordinateur. Cela résout souvent les problèmes temporaires.",
                            "3. Essayez de réparer Office : allez dans 'Panneau de configuration' > 'Programmes', trouvez Microsoft Office, cliquez sur 'Modifier' puis 'Réparer'.",
                            "4. Vérifiez les mises à jour en ouvrant une autre application Office (comme Excel) et en allant dans 'Fichier' > 'Compte' > 'Options de mise à jour'."
                        }
                    }
                },
                {
                    "excel_bug", new IncidentSolution
                    {
                        Title = "Microsoft Excel plante ou est très lent",
                        Steps = new List<string>
                        {
                            "1. Fermez Excel via le Gestionnaire des tâches.",
                            "2. Essayez d'ouvrir Excel en mode sans échec : maintenez la touche 'Ctrl' enfoncée en cliquant sur l'icône Excel.",
                            "3. Si le mode sans échec fonctionne, le problème vient probablement d'un complément. Allez dans 'Fichier' > 'Options' > 'Compléments' pour les désactiver.",
                            "4. Assurez-vous que vos fichiers ne sont pas excessivement volumineux ou complexes."
                        }
                    }
                },

                // --- NETWORK SOLUTIONS ---
                {
                    "wifi_non_fonctionnel", new IncidentSolution
                    {
                        Title = "Solution pour une connexion Wi-Fi impossible",
                        Steps = new List<string>
                        {
                            "1. Vérifiez que le mode Avion n'est pas activé.",
                            "2. Sur votre ordinateur, désactivez le Wi-Fi, attendez 10 secondes, puis réactivez-le.",
                            "3. Redémarrez votre ordinateur et votre routeur/box internet.",
                            "4. Vérifiez si d'autres appareils (comme votre téléphone) peuvent se connecter au même réseau Wi-Fi."
                        }
                    }
                },
                {
                    "vpn_non_connecte", new IncidentSolution
                    {
                        Title = "Solution pour un VPN qui ne se connecte pas",
                        Steps = new List<string>
                        {
                           "1. Assurez-vous que votre connexion Internet de base (Wi-Fi ou câble) fonctionne.",
                           "2. Redémarrez complètement le client VPN.",
                           "3. Vérifiez attentivement vos identifiants (nom d'utilisateur et mot de passe).",
                           "4. Mettez à jour votre client VPN si une nouvelle version est disponible."
                        }
                    }
                },

                // --- SYSTEM SOLUTIONS ---
                {
                    "ordinateur_lent", new IncidentSolution
                    {
                        Title = "Solution pour un ordinateur lent",
                        Steps = new List<string>
                        {
                            "1. Redémarrez votre ordinateur. C'est la solution la plus simple et souvent la plus efficace.",
                            "2. Fermez les applications que vous n'utilisez pas, surtout celles qui consomment beaucoup de ressources.",
                            "3. Vérifiez l'espace libre sur votre disque principal (C:).",
                            "4. Lancez une analyse antivirus pour détecter d'éventuels malwares."
                        }
                    }
                },
                {
                    "mot_de_passe", new IncidentSolution
                    {
                        Title = "Solution pour réinitialiser votre mot de passe",
                        Steps = new List<string>
                        {
                            "1. Allez sur la page de connexion de l'application.",
                            "2. Cliquez sur le lien 'Mot de passe oublié ?' ou 'Réinitialiser le mot de passe'.",
                            "3. Suivez les instructions envoyées à votre adresse e-mail de récupération.",
                            "4. Si vous n'avez pas accès à votre e-mail, veuillez contacter le support technique directement."
                        }
                    }
                }
            };
        }

        public Task<IncidentSolution?> FindSolutionAsync(string solutionKey)
        {
            if (_solutions.ContainsKey(solutionKey))
            {
                return Task.FromResult<IncidentSolution?>(_solutions[solutionKey]);
            }
            return Task.FromResult<IncidentSolution?>(null);
        }
    }
}