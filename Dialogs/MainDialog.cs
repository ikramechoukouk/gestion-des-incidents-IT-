using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Dialogs;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace GestionIncidents.Dialogs
{
    public class MainDialog : ComponentDialog
    {
        private readonly IncidentResolutionDialog _incidentResolutionDialog;

        public MainDialog(IncidentResolutionDialog incidentResolutionDialog) 
            : base(nameof(MainDialog))
        {
            _incidentResolutionDialog = incidentResolutionDialog;

            AddDialog(_incidentResolutionDialog);
            AddDialog(new WaterfallDialog(nameof(WaterfallDialog), new WaterfallStep[]
            {
                RouteMessageStepAsync,
            }));

            InitialDialogId = nameof(WaterfallDialog);
        }

        private async Task<DialogTurnResult> RouteMessageStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            var userInput = stepContext.Context.Activity.Text.ToLower().Trim();
            
      
            var greetingKeywords = new List<string> { "bonjour", "salut", "hey", "hello", "salam" };
            
        
            var wordKeywords = new List<string> { "word", "document" };
            var excelKeywords = new List<string> { "excel", "classeur", "feuille de calcul", "bug excel" };
            
       
            var paperJamKeywords = new List<string> { "bourrage", "papier coincé" };
            var printerOfflineKeywords = new List<string> { "imprimante", "impriment", "impression", "hors ligne" };
            var slowComputerKeywords = new List<string> { "lent", "ralenti", "pc rame" };

        
            var vpnKeywords = new List<string> { "vpn", "connexion distante" };
            var wifiKeywords = new List<string> { "wifi", "wi-fi", "internet", "réseau" };
            
          
            var passwordKeywords = new List<string> { "mot de passe", "password", "mdp", "réinitialiser" };

           
            if (greetingKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                await stepContext.Context.SendActivityAsync(MessageFactory.Text("Bonjour ! Comment puis-je vous aider ?"), cancellationToken);
            }
            // Software
            else if (wordKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "word_ne_fonctionne_pas", cancellationToken);
            }
            else if (excelKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "excel_bug", cancellationToken);
            }
          
            else if (paperJamKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "bourrage_papier", cancellationToken);
            }
            else if (printerOfflineKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "imprimante_hors_ligne", cancellationToken);
            }
            else if (slowComputerKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "ordinateur_lent", cancellationToken);
            }
           
            else if (vpnKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "vpn_non_connecte", cancellationToken);
            }
            else if (wifiKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "wifi_non_fonctionnel", cancellationToken);
            }
           
            else if (passwordKeywords.Any(keyword => userInput.Contains(keyword)))
            {
                return await stepContext.BeginDialogAsync(nameof(IncidentResolutionDialog), "mot_de_passe", cancellationToken);
            }
            else
            {
                await stepContext.Context.SendActivityAsync(MessageFactory.Text("Désolé, je ne suis pas sûr de comprendre. Pouvez-vous reformuler en utilisant des mots-clés comme 'Word', 'Excel', 'imprimante', 'wifi', 'mot de passe' ?"), cancellationToken);
            }

            return await stepContext.EndDialogAsync(null, cancellationToken);
        }
    }
}