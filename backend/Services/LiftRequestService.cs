using LiftService.Api.Data;
using LiftService.Api.Dtos;
using LiftService.Api.Models;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LiftService.Api.Services;

public sealed class LiftRequestService(AppDbContext db)
{
    public async Task<IReadOnlyList<LiftRequestResponse>> GetAll(
        LiftRequestStatus? status, CancellationToken cancellationToken)
    {
        var query = WithDetails().AsNoTracking();
        if (status is { } filter)
        {
            query = query.Where(ticket => ticket.Status == filter);
        }

        var tickets = await query.OrderBy(ticket => ticket.Id).ToListAsync(cancellationToken);
        return tickets.Select(ToResponse).ToArray();
    }

    public async Task<LiftRequestResponse?> GetById(int id, CancellationToken cancellationToken)
    {
        var ticket = await WithDetails().AsNoTracking()
            .SingleOrDefaultAsync(row => row.Id == id, cancellationToken);
        return ticket is null ? null : ToResponse(ticket);
    }

    public async Task<LiftRequestResult> Create(
        string title, int liftId, string description, CancellationToken cancellationToken)
    {
        var lift = await db.Lifts.Include(row => row.Building)
            .SingleOrDefaultAsync(row => row.Id == liftId, cancellationToken);
        if (lift is null)
        {
            return new(null, LiftRequestError.InvalidLift, "Выберите существующий лифт.");
        }

        var ticket = new LiftRequest
        {
            Number = Guid.NewGuid().ToString("N"),
            Title = title,
            Description = description,
            Status = LiftRequestStatus.New,
            Lift = lift,
            CreatedByUserId = AppDbContext.DemoAuthorId
        };

        // PostgreSQL выдаёт ID при вставке. Обе записи номера выполняются в одной транзакции.
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            db.LiftRequests.Add(ticket);
            await db.SaveChangesAsync(cancellationToken);
            ticket.Number = $"ЛФТ-{DateTime.Today.Year}-{ticket.Id:D4}";
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: AppDbContext.RequestNumberIndex
        })
        {
            return new(null, LiftRequestError.DuplicateNumber, "Заявка с таким номером уже существует.");
        }

        return new(ToResponse(ticket));
    }

    public async Task<LiftRequestResult> Assign(int id, int assigneeUserId, CancellationToken cancellationToken)
    {
        var ticket = await WithDetails().SingleOrDefaultAsync(row => row.Id == id, cancellationToken);
        if (ticket is null)
        {
            return MissingTicket();
        }

        var assignee = await db.Users.FindAsync([assigneeUserId], cancellationToken);
        if (assignee is null)
        {
            return new(null, LiftRequestError.NotFound, "Исполнитель не найден.");
        }

        if (assignee.Role != "Mechanic")
        {
            return new(null, LiftRequestError.InvalidAssignee, "Назначить можно только лифтёра.");
        }

        if (ticket.Status != LiftRequestStatus.New)
        {
            return Conflict("Исполнителя можно назначить только для новой заявки.");
        }

        ticket.Assignee = assignee;
        return await SaveUpdate(ticket, cancellationToken);
    }

    public async Task<LiftRequestResult> ChangeStatus(
        int id, LiftRequestStatus nextStatus, int? userId, CancellationToken cancellationToken)
    {
        var ticket = await WithDetails().SingleOrDefaultAsync(row => row.Id == id, cancellationToken);
        if (ticket is null)
        {
            return MissingTicket();
        }

        var allowed = (ticket.Status, nextStatus) switch
        {
            (LiftRequestStatus.New, LiftRequestStatus.InProgress) => true,
            (LiftRequestStatus.InProgress, LiftRequestStatus.Closed) => true,
            (LiftRequestStatus.New or LiftRequestStatus.InProgress, LiftRequestStatus.Cancelled) => true,
            _ => false
        };
        if (!allowed)
        {
            return Conflict($"Переход из {ticket.Status} в {nextStatus} запрещён.");
        }

        if (nextStatus is LiftRequestStatus.InProgress or LiftRequestStatus.Closed)
        {
            if (ticket.AssigneeUserId is null)
            {
                return Conflict("Сначала назначьте исполнителя.");
            }

            if (ticket.AssigneeUserId != userId)
            {
                return Conflict("Изменить статус может только назначенный лифтёр.");
            }
        }

        ticket.Status = nextStatus;
        return await SaveUpdate(ticket, cancellationToken);
    }

    private IQueryable<LiftRequest> WithDetails() =>
        db.LiftRequests.Include(ticket => ticket.Lift).ThenInclude(lift => lift.Building)
            .Include(ticket => ticket.Assignee);

    private async Task<LiftRequestResult> SaveUpdate(LiftRequest ticket, CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new(ToResponse(ticket));
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict("Заявка уже изменилась. Обновите её и повторите действие.");
        }
    }

    private static LiftRequestResult MissingTicket() =>
        new(null, LiftRequestError.NotFound, "Заявка не найдена.");

    private static LiftRequestResult Conflict(string detail) =>
        new(null, LiftRequestError.Conflict, detail);

    private static LiftRequestResponse ToResponse(LiftRequest ticket) =>
        new(ticket.Id, ticket.Number, ticket.Title, ticket.Description, ticket.Status, ticket.LiftId,
            $"{ticket.Lift.Building.Name}, {ticket.Lift.Name}", ticket.CreatedByUserId, ticket.AssigneeUserId,
            ticket.Assignee?.FullName);
}
