using Chronic.Application.DTOs.Account;
using Chronic.Application.Interfaces.Account;
using Chronic.Persistence.Contexts;
using Chronic.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Services;

public class AccountService : IAccountService
{
    private const string SessionExpiredMessage = "Oturum süresi doldu. Lütfen tekrar giriş yapın.";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _db;

    public AccountService(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    {
        _userManager = userManager;
        _db = db;
    }

    public async Task<AccountProfileDto> GetProfileAsync(string userId, CancellationToken ct = default)
        => ToProfile(await FindUserAsync(userId));

    public async Task<AccountProfileDto> UpdateProfileAsync(string userId, string firstName, string lastName, CancellationToken ct = default)
    {
        var user = await FindUserAsync(userId);
        user.FirstName = firstName;
        user.LastName = lastName;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));

        return ToProfile(user);
    }

    public async Task<AccountExportDto> ExportAsync(string userId, CancellationToken ct = default)
    {
        var user = await FindUserAsync(userId);

        var notes = await _db.Notes.AsNoTracking()
            .Where(n => n.UserId == userId && !n.IsDeleted)
            .OrderBy(n => n.CreatedAt)
            .Select(n => new ExportNoteDto(n.Id, n.Title, n.Content, n.ParentId, n.IsPinned, n.Tags, n.Category, n.CreatedAt, n.UpdatedAt))
            .ToListAsync(ct);

        var projects = await _db.Projects.AsNoTracking()
            .Where(p => p.UserId == userId && !p.IsDeleted)
            .OrderBy(p => p.CreatedAt)
            .Select(p => new ExportProjectDto(p.Id, p.Name, p.Description, p.CreatedAt, p.UpdatedAt))
            .ToListAsync(ct);

        // Silinmiş bir projenin görevleri uygulamada görünmez; dışa aktarımda da yer almaz.
        var tasks = await _db.Tasks.AsNoTracking()
            .Where(t => t.UserId == userId && !t.IsDeleted && (t.ProjectId == null || !t.Project!.IsDeleted))
            .OrderBy(t => t.CreatedAt)
            .Select(t => new ExportTaskDto(t.Id, t.Title, t.Description, t.ProjectId, t.Status, t.Priority, t.DueDate, t.CreatedAt, t.UpdatedAt))
            .ToListAsync(ct);

        var journals = await _db.Journals.AsNoTracking()
            .Where(j => j.UserId == userId && !j.IsDeleted)
            .OrderBy(j => j.CreatedAt)
            .Select(j => new ExportJournalDto(j.Id, j.Title, j.Content, j.Mood, j.Tags, j.CreatedAt, j.UpdatedAt))
            .ToListAsync(ct);

        var terms = await _db.DictionaryTerms.AsNoTracking()
            .Where(t => t.UserId == userId && !t.IsDeleted)
            .OrderBy(t => t.Term)
            .Select(t => new ExportDictionaryTermDto(t.Id, t.Term, t.Definition, t.Category, t.CreatedAt, t.UpdatedAt))
            .ToListAsync(ct);

        return new AccountExportDto(DateTime.UtcNow, ToProfile(user), notes, projects, tasks, journals, terms);
    }

    public async Task DeleteAsync(string userId, string password, CancellationToken ct = default)
    {
        var user = await FindUserAsync(userId);
        if (!await _userManager.CheckPasswordAsync(user, password))
            throw new InvalidOperationException("Şifre hatalı.");

        // Soft-delete edilmiş satırlar dahil her şey kalıcı olarak silinir. Silmeler takip edilir ve
        // UserManager.DeleteAsync'in tek SaveChanges çağrısıyla birlikte (tek transaction) yazılır.
        _db.Tasks.RemoveRange(await _db.Tasks.Where(t => t.UserId == userId).ToListAsync(ct));
        _db.Projects.RemoveRange(await _db.Projects.Where(p => p.UserId == userId).ToListAsync(ct));
        _db.Notes.RemoveRange(await _db.Notes.Where(n => n.UserId == userId).ToListAsync(ct));
        _db.Journals.RemoveRange(await _db.Journals.Where(j => j.UserId == userId).ToListAsync(ct));
        _db.DictionaryTerms.RemoveRange(await _db.DictionaryTerms.Where(t => t.UserId == userId).ToListAsync(ct));
        _db.RefreshTokens.RemoveRange(await _db.RefreshTokens.Where(t => t.UserId == userId).ToListAsync(ct));

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }

    private async Task<ApplicationUser> FindUserAsync(string userId)
        => await _userManager.FindByIdAsync(userId)
            ?? throw new UnauthorizedAccessException(SessionExpiredMessage);

    private static AccountProfileDto ToProfile(ApplicationUser user)
        => new(user.FirstName, user.LastName, user.Email!);
}
