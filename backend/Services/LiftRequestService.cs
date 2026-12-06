using LiftService.Api.Dtos;
using LiftService.Api.Models;

namespace LiftService.Api.Services;

public sealed class LiftRequestService
{
    private const int DemoAuthorId = 3;
    private const int DemoMasterId = 5;
    private static readonly IReadOnlyDictionary<int, string> Lifts = new Dictionary<int, string>
    {
        [1] = "Корпус А, Лифт №1",
        [2] = "Корпус Д, Лифт №2"
    };
    private static readonly IReadOnlyDictionary<int, string> Mechanics = new Dictionary<int, string>
    {
        [7] = "Алексей Иванов",
        [8] = "Дмитрий Смирнов"
    };
    private readonly object _gate = new();
    private readonly Dictionary<int, LiftRequest> _tickets = new();
    private int _lastId;

    public IReadOnlyList<LiftRequestResponse> GetAll(LiftRequestStatus? status)
    {
        lock (_gate)
        {
            return _tickets.Values
                .Where(ticket => status is null || ticket.Status == status)
                .OrderBy(ticket => ticket.Id)
                .Select(ToResponse)
                .ToArray();
        }
    }

    public LiftRequestResponse? GetById(int id)
    {
        lock (_gate)
        {
            return _tickets.TryGetValue(id, out var ticket) ? ToResponse(ticket) : null;
        }
    }

    public LiftRequestResult Create(string title, int liftId, string description)
    {
        if (!Lifts.ContainsKey(liftId))
        {
            return new(null, LiftRequestError.InvalidLift, "Выберите существующий лифт.");
        }

        lock (_gate)
        {
            var id = checked(++_lastId);
            var ticket = new LiftRequest(id, $"ЛФТ-{DateTime.Today.Year}-{id:D4}", title, description,
                LiftRequestStatus.New, liftId, DemoAuthorId, null);
            _tickets.Add(id, ticket);
            return new(ToResponse(ticket));
        }
    }

    public LiftRequestResult Assign(int id, int assigneeUserId)
    {
        lock (_gate)
        {
            if (!_tickets.TryGetValue(id, out var ticket))
            {
                return MissingTicket();
            }

            if (assigneeUserId is DemoAuthorId or DemoMasterId)
            {
                return new(null, LiftRequestError.InvalidAssignee, "Назначить можно только лифтёра.");
            }

            if (!Mechanics.ContainsKey(assigneeUserId))
            {
                return new(null, LiftRequestError.NotFound, "Исполнитель не найден.");
            }

            if (ticket.Status != LiftRequestStatus.New)
            {
                return Conflict("Исполнителя можно назначить только для новой заявки.");
            }

            var updated = ticket with { AssigneeUserId = assigneeUserId };
            _tickets[id] = updated;
            return new(ToResponse(updated));
        }
    }

    public LiftRequestResult ChangeStatus(int id, LiftRequestStatus nextStatus, int? userId)
    {
        lock (_gate)
        {
            if (!_tickets.TryGetValue(id, out var ticket))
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

            var updated = ticket with { Status = nextStatus };
            _tickets[id] = updated;
            return new(ToResponse(updated));
        }
    }

    private static LiftRequestResult MissingTicket() =>
        new(null, LiftRequestError.NotFound, "Заявка не найдена.");

    private static LiftRequestResult Conflict(string detail) =>
        new(null, LiftRequestError.Conflict, detail);

    private static LiftRequestResponse ToResponse(LiftRequest ticket) =>
        new(ticket.Id, ticket.Number, ticket.Title, ticket.Description, ticket.Status, ticket.LiftId,
            Lifts[ticket.LiftId], ticket.CreatedByUserId, ticket.AssigneeUserId,
            ticket.AssigneeUserId is int assigneeId ? Mechanics[assigneeId] : null);
}
