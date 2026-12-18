using Exam.App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Exam.App.Controllers;

[Route ("api/skills")]
[ApiController]
[Authorize(Roles ="User")]

public class SkillController : ControllerBase
{
    private readonly ISkillService _skillService;

    public SkillController (ISkillService skillService)
    {
        _skillService = skillService;
    }

    [HttpGet]
    public async Task <IActionResult> GetAll ()
    {
        var result = await _skillService.GetAllAsync ();
        return Ok (result);
    }
}
