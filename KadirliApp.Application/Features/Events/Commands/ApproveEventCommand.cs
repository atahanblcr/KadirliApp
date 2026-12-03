using System;
using System.Threading;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Auditing;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Domain.Entities;
using MediatR;

namespace KadirliApp.Application.Features.Events.Commands;

public record ApproveEventCommand(Guid Id, Guid AdminId) : IRequest<bool>, IAuditableCommand
{
    public string AuditModule => "events";
    public string AuditAction => "approve";
    public Guid? AuditAffectedId => Id;
    public string? AuditAffectedType => "Event";
}

public class ApproveEventCommandHandler : IRequestHandler<ApproveEventCommand, bool>
{
    private readonly IUnitOfWork _uow;
    private readonly IPublicationNotifier _notifier;

    public ApproveEventCommandHandler(IUnitOfWork uow, IPublicationNotifier notifier)
    {
        _uow = uow;
        _notifier = notifier;
    }

    public async Task<bool> Handle(ApproveEventCommand request, CancellationToken cancellationToken)
    {
        var repo = _uow.Repository<Event>();
        var ev = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (ev == null) return false;

        // Faz 12.10: kuralın tek sahibi varlığın kendisi (Faz 12.11).
        ev.Approve();

        repo.Update(ev);
        await _uow.SaveChangesAsync(cancellationToken);

        // Bildirim tercihleri turu (3 Ara 2026): yayına çıkış KAYDEDİLDİKTEN sonra — tek sahip
        // `PublicationNotifier` (görünürlük + "bir kez" kuralı orada).
        await _notifier.NotifyEventAsync(ev.Id, cancellationToken);

        return true;
    }
}
