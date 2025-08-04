using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly Container _container;

    public AuthController(IConfiguration config)
    {
        var cosmosClient = new CosmosClient(config["COSMOS_CONN_STRING"]);
        var database = cosmosClient.GetDatabase("nexho-dev");
        _container = database.GetContainer("auth-container");
    }

    [HttpGet("health")]
    public IActionResult Health() => Ok("OK");

    [HttpGet("items")]
    public async Task<IActionResult> GetItems()
    {
        var query = _container.GetItemQueryIterator<TestItem>("SELECT * FROM c");
    var results = new List<TestItem>();
        while (query.HasMoreResults)
        {
            var response = await query.ReadNextAsync();
            results.AddRange(response);
        }
        return Ok(results);
    }

    [HttpPost("items")]
    public async Task<IActionResult> CreateItem([FromBody] TestItem item)
    {
        try
        {
            var response = await _container.CreateItemAsync(item, new PartitionKey(item.id));
            return Ok(response.Resource);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("items/{id}")]
    public async Task<IActionResult> GetItemById(string id)
    {
        try
        {
            var response = await _container.ReadItemAsync<TestItem>(id, new PartitionKey(id));
            return Ok(response.Resource);
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    
}

public class TestItem
{
    public string id { get; set; }
    public string name { get; set; }
}