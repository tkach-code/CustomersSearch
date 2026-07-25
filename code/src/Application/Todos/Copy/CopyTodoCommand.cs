using Application.Abstractions.Messaging;

namespace Application.Todos.Copy;

public sealed class CopyTodoCommand : ICommand<CopyTodoResponse>
{
    public Guid UserId { get; set; }
    public Guid TodoId { get; set; }
}
