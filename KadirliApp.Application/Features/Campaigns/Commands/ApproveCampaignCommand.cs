using System;
using System.Threading;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Auditing;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Domain.Entities;
using MediatR;

namespace KadirliApp.Application.Features.Campaigns.Commands;

public record ApproveCampaignCommand(Guid Id, Guid AdminId) : IRequest<bool>, IAuditableCommand
{
    public string AuditModule => "campaigns";
    public string AuditAction => "approve";
    public Guid? AuditAffectedId => Id;
    public string? AuditAffectedType => "Campaign";
}

public class ApproveCampaignCommandHandler : IRequestHandler<ApproveCampaignCommand, bool>
{
    private readonly IUnitOfWork _uow;
    private readonly IPublicationNotifier _notifier;

    public ApproveCampaignCommandHandler(IUnitOfWork uow, IPublicationNotifier notifier)
    {
        _uow = uow;
        _notifier = notifier;
    }

    public async Task<bool> Handle(ApproveCampaignCommand request, CancellationToken cancellationToken)
    {
        var repo = _uow.Repository<Campaign>();
        var campaign = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (campaign == null) return false;

        // Faz 12.10: kuralın tek sahibi varlığın kendisi (Faz 12.11).
        campaign.Approve(request.AdminId, DateTime.UtcNow);

        repo.Update(campaign);
        await _uow.SaveChangesAsync(cancellationToken);

        // Bildirim tercihleri turu (3 Ara 2026): yayına çıkış KAYDEDİLDİKTEN sonra — tek sahip
        // `PublicationNotifier` (görünürlük + "bir kez" kuralı orada).
        await _notifier.NotifyCampaignAsync(campaign.Id, cancellationToken);

        return true;
    }
}
