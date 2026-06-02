using GestionIncidents.Services;
using Microsoft.Bot.Builder;
using Microsoft.Bot.Builder.Dialogs;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GestionIncidents.Dialogs
{
    public class IncidentResolutionDialog : ComponentDialog
    {
        private readonly KnowledgeBaseService _knowledgeBase;

        public IncidentResolutionDialog(KnowledgeBaseService knowledgeBase) : base(nameof(IncidentResolutionDialog))
        {
            _knowledgeBase = knowledgeBase;

            var waterfallSteps = new WaterfallStep[]
            {
                FindSolutionStepAsync,
            };

            AddDialog(new WaterfallDialog(nameof(WaterfallDialog), waterfallSteps));
            InitialDialogId = nameof(WaterfallDialog);
        }

        private async Task<DialogTurnResult> FindSolutionStepAsync(WaterfallStepContext stepContext, CancellationToken cancellationToken)
        {
            var entity = (string)stepContext.Options;
            var solution = await _knowledgeBase.FindSolutionAsync(entity);

            if (solution == null)
            {
                await stepContext.Context.SendActivityAsync(MessageFactory.Text("Désolé, je n'ai pas trouvé de solution pour ce problème."), cancellationToken);
                return await stepContext.EndDialogAsync(null, cancellationToken);
            }
            
            var solutionText = new StringBuilder();
            solutionText.AppendLine(solution.Title);
            solutionText.AppendLine("--------------------"); // Separator
            foreach (var step in solution.Steps)
            {
                solutionText.AppendLine(step);
            }

            await stepContext.Context.SendActivityAsync(MessageFactory.Text(solutionText.ToString()), cancellationToken);
          
            return await stepContext.EndDialogAsync(null, cancellationToken);
        }
    }
}