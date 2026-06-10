using AdventureGraphQL.Api.Data;
using AdventureGraphQL.Api.Data.Entities;
using HotChocolate;
using HotChocolate.Subscriptions;

public class Mutation
{
    public async Task<AddProductPayload> AddProductAsync(
        AddProductInput input,
        AdventureWorksContext context,
        [Service] ITopicEventSender sender,
        CancellationToken ct)
    {
        // Validación de reglas de negocio
        if (input.ListPrice < 0)
        {
            throw new GraphQLException("El precio no puede ser negativo.");
        }

        var product = new Product
        {
            Name = input.Name,
            ProductNumber = input.ProductNumber,
            ListPrice = input.ListPrice,
            ProductSubcategoryID = input.ProductSubcategoryId,
            SellStartDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            rowguid = Guid.NewGuid()
        };

        context.Products.Add(product);

        await context.SaveChangesAsync(ct);

        var payload = new AddProductPayload(
            product.ProductID,
            product.Name,
            product.ListPrice);

        await sender.SendAsync(
            nameof(Subscription.OnProductAdded),
            payload,
            ct);

        return payload;
    }


    public async Task<Product> UpdatePriceAsync(
        int id,
        decimal newPrice,
        AdventureWorksContext context,
        CancellationToken ct)
    {
        var product = await context.Products.FindAsync(
            new object[] { id },
            ct);

        if (product is null)
        {
            throw new ProductNotFoundException(id);
        }

        product.ListPrice = newPrice;

        await context.SaveChangesAsync(ct);

        return product;
    }

    public class ProductNotFoundException : Exception
{
    public ProductNotFoundException(int id)
        : base($"No existe el producto con id {id}.")
    {
    }
}
}