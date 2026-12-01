using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KadirliApp.Application.Common.Interfaces;
using KadirliApp.Application.Features.Files.Dtos;
using MediatR;
using File = KadirliApp.Domain.Entities.File;

namespace KadirliApp.Application.Features.Files.Commands.UploadFile;

public class UploadFileCommandHandler : IRequestHandler<UploadFileCommand, FileResponseDto>
{
    private readonly IFileStorageService _fileStorageService;
    private readonly IUnitOfWork _unitOfWork;

    public UploadFileCommandHandler(IFileStorageService fileStorageService, IUnitOfWork unitOfWork)
    {
        _fileStorageService = fileStorageService;
        _unitOfWork = unitOfWork;
    }

    public async Task<FileResponseDto> Handle(UploadFileCommand request, CancellationToken cancellationToken)
    {
        // 1. Save physical file
        // 🔴 Faz 12.24a: tür, boyut ve ad kapısı depolamanın kendisinde (tek sahip). Kaydedilen
        // tür ve boyut istemcinin BEYANI değil, depolamanın TESPİT ettiğidir.
        var stored = await _fileStorageService.UploadFileAsync(request.FileStream, request.FileName, request.ContentType, cancellationToken);
        var fileUrl = stored.Url;
        
        // 2. Create DB record
        var fileEntity = new File
        {
            // Yalnız görüntülenen bir etiket (diskteki adı belirlemez); yol bileşeni atılır.
            OriginalName = OriginalNameOf(request.FileName),
            // fileUrl göreli ("/uploads/x.png") ya da mutlak olabilir; Uri.LocalPath göreli URI'de fırlatır
            FileName = Path.GetFileName(fileUrl),
            MimeType = stored.ContentType,
            SizeBytes = stored.SizeBytes,
            StoragePath = fileUrl,
            CdnUrl = fileUrl,
            ModuleType = request.ModuleType,
            ModuleId = request.ModuleId,
            UploadedBy = request.UploadedBy
        };

        var repo = _unitOfWork.Repository<File>();
        await repo.AddAsync(fileEntity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 3. Return response
        return new FileResponseDto(fileEntity.Id, fileEntity.CdnUrl, fileEntity.OriginalName);
    }

    private static string OriginalNameOf(string? clientName)
    {
        var name = clientName ?? string.Empty;
        var cut = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
        if (cut >= 0) name = name[(cut + 1)..];
        if (name.Length > 200) name = name[..200];
        return string.IsNullOrWhiteSpace(name) ? "dosya" : name;
    }
}
