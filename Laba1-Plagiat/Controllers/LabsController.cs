using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlagiarismChecker.Application;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LabsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IPlagiarismService _plagiarismService;

    public LabsController(ApplicationDbContext context, IPlagiarismService plagiarismService)
    {
        _context = context;
        _plagiarismService = plagiarismService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadLab(string title, string code)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst("sub")?.Value
                 ?? User.FindFirst("unique_name")?.Value;

        if (userId == null) return Unauthorized();

        var newLab = new LabWork
        {
            Id = Guid.NewGuid(),
            StudentId = userId,
            Title = title,
            CodeContent = code,
            UploadDate = DateTime.UtcNow
        };

        double maxSimilarity = 0;
        string matchedWith = "Совпадений нет";

        var existingLabs = await _context.LabWorks.ToListAsync();

        foreach (var existingLab in existingLabs)
        {

            var result = _plagiarismService.CalculateSimilarity(newLab.CodeContent, existingLab.CodeContent);
            if (result > maxSimilarity)
            {
                maxSimilarity = result;
                matchedWith = existingLab.Title;
            }
        }

        _context.LabWorks.Add(newLab);

        var report = new PlagiarismReport
        {
            Id = Guid.NewGuid(),
            TargetLabId = newLab.Id,
            SimilarityPercentage = maxSimilarity,
            AnalysisDetails = $"Наибольшее совпадение с работой: {matchedWith}"
        };
        _context.PlagiarismReports.Add(report);

        await _context.SaveChangesAsync();

        return Ok(new { Percentage = maxSimilarity, Details = report.AnalysisDetails });
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetLabs()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        bool isAdmin = User.IsInRole("Admin");

        var query = _context.LabWorks
        .Include(l => l.PlagiarismReports)
        .AsQueryable();

        if (isAdmin)
        {
            var allLabs = await query.ToListAsync();
            return Ok(allLabs);
        }
        else
        {
            var myLabs = await _context.LabWorks
                .Where(x => x.StudentId == userId)
                .ToListAsync();
            return Ok(myLabs);
        }
    }

    [HttpPost("check")]
    public async Task<IActionResult> Check([FromBody] string code)
    {
        var result = await _plagiarismService.CheckPlagiarismAsync(code);

        return Ok(new { similarity = result });
    }
}