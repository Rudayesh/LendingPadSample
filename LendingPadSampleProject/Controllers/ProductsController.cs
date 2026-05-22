using Microsoft.AspNetCore.Mvc;
using LendingPadSampleProject.Model.Models;
using LendingPadSampleProject.Data.Interface;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var product = _repo.Get(id);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create(Product product) => Ok(_repo.Create(product));

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        product.Id = id;
        _repo.Update(product);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.Delete(id);
        return NoContent();
    }
}