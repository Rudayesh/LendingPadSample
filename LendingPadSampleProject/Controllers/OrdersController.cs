using Microsoft.AspNetCore.Mvc;
//using LendingPadSampleProject.Models;
using LendingPadSampleProject.Model.Models;
using LendingPadSampleProject.Data.Interface;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _repo;

    public OrdersController(IOrderRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var order = _repo.Get(id);
        if (order == null) return NotFound();
        return Ok(order);
    }

    [HttpPost]
    public IActionResult Create(Order order) => Ok(_repo.Create(order));

    [HttpPut("{id}")]
    public IActionResult Update(int id, Order order)
    {
        order.Id = id;
        _repo.Update(order);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.Delete(id);
        return NoContent();
    }
}