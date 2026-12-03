using System;
using System.Threading;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Domain.Entities;
using MediatR;

namespace KadirliApp.Application.Features.Deaths.Commands;

public class ApproveDeathNoticeCommandHandler : IRequestHandler<ApproveDeathNoticeCommand, bool>
{
    private readonly IUnitOfWork _uow;
    private readonly IPublicationNotifier _notifier;

    public ApproveDeathNoticeCommandHandler(IUnitOfWork uow, IPublicationNotifier notifier)
    {
        _uow = uow;
        _notifier = notifier;
    }

    public async Task<bool> Handle(ApproveDeathNoticeCommand request, CancellationToken cancellationToken)
    {
        var repo = _uow.Repository<DeathNotice>();
        var notice = await repo.GetByIdAsync(request.Id, cancellationToken);

        if (notice == null) return false;

        // Faz 12.10: kuralın tek sahibi varlığın kendisi (Faz 12.11).
        notice.Approve(request.AdminId, DateTime.UtcNow);

        repo.Update(notice);
        await _uow.SaveChangesAsync(cancellationToken);

        // Bildirim tercihleri turu (3 Ara 2026): yayına çıkış KAYDEDİLDİKTEN sonra — tek sahip
        // `PublicationNotifier` (görünürlük + "bir kez" kuralı orada).
        await _notifier.NotifyDeathAsync(notice.Id, cancellationToken);

        return true;
    }
}
