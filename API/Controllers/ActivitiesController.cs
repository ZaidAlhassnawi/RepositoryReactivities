using Microsoft.AspNetCore.Mvc;
using Domain;
using Application.Actitivites.Queries;
using Application.Actitivites.Commands;
namespace API.Controllers;

public class ActivitiesController : BaseApiController
{
    
    [HttpGet]
    public async Task<ActionResult<List<Activity>>> GetActivities()
    {
        return await Mediator.Send(new GetActiviteList.Query());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Activity>> GetActivity(string id)
    {
        return await Mediator.Send(new GetActiviteDetails.Query{Id = id});
    }

    [HttpPost]
    public async Task<ActionResult<string>> CreateActivity(Activity activity)
    {
        return await Mediator.Send(new CreateActivity.Command{Activity = activity});
    }

    [HttpPut]
    public async Task<ActionResult<Activity>> EditActivity(Activity activity)
    {
        await Mediator.Send(new EditActivity.Command{Activity = activity});

        return NoContent();
    }
}
