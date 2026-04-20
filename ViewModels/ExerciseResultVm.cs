namespace NorthwindLinqDemo.ViewModels;

/// <summary>
/// Shared ViewModel for the Exercise solution pages. Each action assembles
/// a question, the LINQ code that was executed, and a string-projected grid
/// of results, and hands it to a single reusable view.
/// </summary>
public class ExerciseResultVm
{
    public string        QuestionNumber { get; set; } = default!;
    public string        Question       { get; set; } = default!;
    public string        Code           { get; set; } = default!;
    public List<string>  Columns        { get; set; } = new();
    public List<string[]> Rows          { get; set; } = new();

    /// <summary>Optional headline figure for scalar results (Q8, StockCheck, etc.).</summary>
    public string?       Summary        { get; set; }
}
