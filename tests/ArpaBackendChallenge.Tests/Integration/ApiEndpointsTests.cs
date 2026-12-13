using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ArpaBackendChallenge.Application.Common.Models;
using ArpaBackendChallenge.Application.Products.DTOs;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;

namespace ArpaBackendChallenge.Tests.Integration;

public class ApiEndpointsTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    // Attaches a mock Bearer token header for protected endpoints.
    private void Authenticate() => client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test-token");
    
    [Fact]
    public async Task CreateProductType_WithoutToken_ShouldReturn401Unauthorized()
    {
        client.DefaultRequestHeaders.Authorization = null;
        
        var response = await client.PostAsJsonAsync("/api/product-types", new
        {
            displayName = "Clothes",
            codeName = "CottonClothes"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    [Fact]
    public async Task CreateProductType_WithReadOnlyOrUnknownProperty_ShouldReturn400BadRequest()
    {
        Authenticate();

        // Sending server-managed properties like 'id' must be rejected with 400 Bad Request.
        var response = await client.PostAsJsonAsync("/api/product-types", new
        {
            id = 99,
            displayName = "Clothes",
            codeName = "CottonClothes"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task FullCrudAndConflictFlow_ShouldWorkAsExpected()
    {
        Authenticate();
        //1. Criar ProductType
        var producteTypeResponse = await client.PostAsJsonAsync("/api/product-types", new
        {
            displayName = "Fish",
            codeName = "AtlanticFish"
        });
        Assert.Equal(HttpStatusCode.Created, producteTypeResponse.StatusCode);
        var createdProductType = await producteTypeResponse.Content.ReadFromJsonAsync<ProductTypeResponse>();
        Assert.NotNull(createdProductType);

        //2. Criar Product associado
        var productResponse = await client.PostAsJsonAsync("/api/products", new
        {
            displayName = "CodFish",
            codeName = "norwegian codfish",
            price = 35.50m,
            description = "traditional salted cod fish fished and frozen in high seas.",
            tags = new [] {"food", "fish", "protein"},
            productTypeId = createdProductType.Id
        });
        Assert.Equal(HttpStatusCode.Created, productResponse.StatusCode);
        var createdProduct = await productResponse.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(createdProduct);
        Assert.Equal("Fish", createdProduct.ProductTypeName);

        //3. Tentar apagar ProductType com produto associado e obter uma falha com 409 Conflict
        var deleteConflictResponse = await client.DeleteAsync($"/api/product-types/{createdProductType.Id}");
        Assert.Equal(HttpStatusCode.Conflict, deleteConflictResponse.StatusCode);

        //4. Listar Products com paginação e com filtro por nome
        var listProductsResponse = await client.GetFromJsonAsync<PaginatedList<ProductResponse>>("/api/products?name=CodFish&pageNumber=1&pageSize=10");
        Assert.NotNull(listProductsResponse);
        Assert.Single(listProductsResponse.Items);

        //5. Apagar Product e depois apagar ProductType para obter sucesso na remoção do ProductType
        var deleteProductResponse = await client.DeleteAsync($"/api/products/{createdProduct.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteProductResponse.StatusCode);

        var deleteProductTypeResponse = await client.DeleteAsync($"/api/product-types/{createdProductType.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteProductTypeResponse.StatusCode);
    }
}
