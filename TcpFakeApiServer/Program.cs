using Azure.Core.GeoJson;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using TcpFakeApiServer.DataAcsess;
using TcpFakeApiServer.Dtos;
using TcpFakeApiServer.Entities;
using TcpFakeApiServer.Repository;

StepDBContext context = new StepDBContext();
ProductRepository repo = new ProductRepository(context);

var listener = new TcpListener(IPAddress.Parse("192.168.1.11"), 5000);
listener.Start();

Console.WriteLine("Fake TCP Rest API Server started");
Console.WriteLine("192.168.1.11:5000/products");
Console.WriteLine("192.168.1.11:5000/products/2");


while (true)
{
    var client = await listener.AcceptTcpClientAsync();

    _ = Task.Run(async () =>
    {
        await HandleClientAsync(client);
    });
}

static async Task HandleClientAsync(TcpClient client)
{
    using (client)
    {
        await using (var stream = client.GetStream())
        {
            var buffer = new byte[8192];
            var count = await stream.ReadAsync(buffer);
            var rawRequest = Encoding.UTF8.GetString(buffer, 0, count);

            Console.WriteLine("------------ REQUEST --------------");
            Console.WriteLine(rawRequest);

            var request = HttpRequest.Parse(rawRequest);
            var response = await Router.HandleAsync(request);
            var bytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(bytes);
        }
    }
}

public class HttpRequest
{
    public string Method { get; set; }
    public string Path { get; set; }
    public string Body { get; set; }

    public static HttpRequest Parse(string raw)
    {
        var lines = raw.Split("\n", StringSplitOptions.RemoveEmptyEntries);

        var firstLine = lines[0].Trim();
        var parts = firstLine.Split(' ');

        var body = lines.Length > 1
            ? string.Join('\n', lines.Skip(1))
            : "";

        return new HttpRequest
        {
            Method = parts[0].Trim().ToUpper(),
            Path = parts[1].Trim(),
            Body = body.Trim(),
        };

    }
}

public static class HttpResponse
{
    public static string Json(object data)
    {
        return JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}



public static class Router
{
    public static async Task<string> HandleAsync(HttpRequest request)
    {
        var context = new StepDBContext();
        var repo = new ProductRepository(context);
        if (request.Method == "GET" && request.Path == "/products")
        {
            var products = await repo.GetAllAsync();
            return HttpResponse.Json(products);
        }

        if (request.Method == "GET" && request.Path.StartsWith("/products/"))
        {
            var idText = request.Path.Replace("/products/", "");

            if (!int.TryParse(idText, out var id))
            {
                return HttpResponse.Json(new { message = "Invalid product id" });
            }

            var product = await repo.GetAsync(int.Parse(idText));

            if (product is null)
            {
                return HttpResponse.Json(new { message = "Product not found" });
            }

            return HttpResponse.Json(product);
        }

        if (request.Method == "POST" && request.Path == "/products")
        {
            var dto = JsonSerializer.Deserialize<ProductCreateDto>(request.Body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto is null || string.IsNullOrWhiteSpace(dto.Name))
            {
                return HttpResponse.Json(new { message = "Invalid product data" });
            }

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price
            };

            repo.Add(product);
            return HttpResponse.Json(product);
        }

        if (request.Method == "DELETE" && request.Path.StartsWith("/products/"))
        {
            var idText = request.Path.Replace("/products/", "");

            if (!int.TryParse(idText, out var id))
            {
                return HttpResponse.Json(new { message = "Invalid product id" });
            }

            var product = await repo.GetAsync(id);

            if (product is null)
            {
                return HttpResponse.Json(new { message = "Product not found" });
            }

            repo.Delete(id);

            return HttpResponse.Json(product);
        }

        if (request.Method == "PUT" && request.Path.StartsWith("/products/"))
        {
            var idText = request.Path.Replace("/products/", "");

            if (!int.TryParse(idText, out var id))
            {
                return HttpResponse.Json(new { message = "Invalid product id" });
            }

            var existingProduct = await repo.GetAsync(id);

            if (existingProduct is null)
            {
                return HttpResponse.Json(new { message = "Product not found" });
            }

            var dto = JsonSerializer.Deserialize<ProductCreateDto>(request.Body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto is null || string.IsNullOrWhiteSpace(dto.Name))
            {
                return HttpResponse.Json(new { message = "Invalid product data" });
            }

            existingProduct.Name = dto.Name;
            existingProduct.Price = dto.Price;

            repo.Update(existingProduct);

            return HttpResponse.Json(existingProduct);
        }

        return HttpResponse.Json(null);
    }
}