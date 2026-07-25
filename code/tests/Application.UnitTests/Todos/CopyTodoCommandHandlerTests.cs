using Application.Abstractions.Authentication;
using Application.Todos.Copy;
using Application.UnitTests.Abstractions;
using Domain.Todos;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Todos;

public sealed class CopyTodoCommandHandlerTests : BaseHandlerTest
{
    private static readonly Guid UserId = Guid.NewGuid();

    [Fact]
    public async Task Handle_Should_ReturnUnauthorized_WhenUserIdDoesNotMatchContext()
    {
        await using TestDbContext context = CreateDbContext();
        IUserContext userContext = Substitute.For<IUserContext>();
        userContext.UserId.Returns(Guid.NewGuid());
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new CopyTodoCommandHandler(context, dateTimeProvider, userContext);
        var command = new CopyTodoCommand { UserId = UserId, TodoId = Guid.NewGuid() };

        Result<CopyTodoResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(UserErrors.Unauthorized());
    }

    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenUserDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        IUserContext userContext = Substitute.For<IUserContext>();
        userContext.UserId.Returns(UserId);
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new CopyTodoCommandHandler(context, dateTimeProvider, userContext);
        var command = new CopyTodoCommand { UserId = UserId, TodoId = Guid.NewGuid() };

        Result<CopyTodoResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(UserErrors.NotFound(UserId));
    }

    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenTodoDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        context.Users.Add(new User
        {
            Id = UserId,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            PasswordHash = "hash"
        });
        await context.SaveChangesAsync();

        IUserContext userContext = Substitute.For<IUserContext>();
        userContext.UserId.Returns(UserId);
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();

        var handler = new CopyTodoCommandHandler(context, dateTimeProvider, userContext);
        var command = new CopyTodoCommand { UserId = UserId, TodoId = Guid.NewGuid() };

        Result<CopyTodoResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(TodoItemErrors.NotFound(command.TodoId));
    }

    [Fact]
    public async Task Handle_Should_PersistCopiedTodoAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        context.Users.Add(new User
        {
            Id = UserId,
            Email = "test@example.com",
            FirstName = "Test",
            LastName = "User",
            PasswordHash = "hash"
        });

        var originalTodo = new TodoItem
        {
            Id = Guid.NewGuid(),
            UserId = UserId,
            Description = "Original todo",
            Priority = Priority.High,
            Labels = ["work"],
            IsCompleted = true,
            CreatedAt = DateTime.UtcNow
        };
        context.TodoItems.Add(originalTodo);
        await context.SaveChangesAsync();

        IUserContext userContext = Substitute.For<IUserContext>();
        userContext.UserId.Returns(UserId);
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new CopyTodoCommandHandler(context, dateTimeProvider, userContext);
        var command = new CopyTodoCommand { UserId = UserId, TodoId = originalTodo.Id };

        Result<CopyTodoResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Id.ShouldNotBe(Guid.Empty);
        result.Value.Id.ShouldNotBe(originalTodo.Id);

        TodoItem copiedTodo = await context.TodoItems.SingleAsync(t => t.Id == result.Value.Id);
        copiedTodo.Description.ShouldBe("Original todo");
        copiedTodo.Priority.ShouldBe(Priority.High);
        copiedTodo.IsCompleted.ShouldBeFalse();
        copiedTodo.DomainEvents.ShouldContain(domainEvent => domainEvent is TodoItemCreatedDomainEvent);
    }
}
