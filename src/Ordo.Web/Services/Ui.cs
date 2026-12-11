using MudBlazor;
using Ordo.Domain.Common;
using Ordo.Domain.Tasks;

namespace Ordo.Web.Services;

/// <summary>Portuguese texts and error feedback shared by the components.</summary>
public static class Ui
{
    public static string Label(TaskItemStatus status) => status switch
    {
        TaskItemStatus.ToDo => "A fazer",
        TaskItemStatus.InProgress => "Fazendo",
        _ => "Feito",
    };

    public static string Label(TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "Baixa",
        TaskPriority.Medium => "Média",
        TaskPriority.High => "Alta",
        _ => "Urgente",
    };

    public static string Css(TaskPriority priority) => $"priority-{priority.ToString().ToLowerInvariant()}";

    private static string Message(string code) => code switch
    {
        "project_name_required" => "Informe o nome do projeto.",
        "project_name_too_long" => "O nome do projeto passa de 100 caracteres.",
        "project_description_too_long" => "A descrição do projeto passa de 2000 caracteres.",
        "project_archived" => "O projeto está arquivado e é somente leitura.",
        "task_title_required" => "Informe o título da tarefa.",
        "task_title_too_long" => "O título passa de 200 caracteres.",
        "task_description_too_long" => "A descrição passa de 10000 caracteres.",
        "not_found" => "O item não existe mais.",
        _ => "Não foi possível concluir a operação.",
    };

    /// <summary>Runs a use case and shows the broken rule, if any. Returns whether it succeeded.</summary>
    public static async Task<bool> TryAsync(this ISnackbar snackbar, Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (DomainException error)
        {
            snackbar.Add(Message(error.Code), Severity.Error, options => options.RequireInteraction = true);
            return false;
        }
    }
}
