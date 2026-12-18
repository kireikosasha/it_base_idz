using Idz.Core.Files;

namespace Idz.App.Views;

internal interface IDocumentView : ITaskView
{
    IReadOnlyList<string> Lines { get; set; }

    TextDocument Document { get; }
}
