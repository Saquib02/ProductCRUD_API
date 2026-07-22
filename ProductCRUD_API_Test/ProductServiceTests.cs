using Xunit;
using Microsoft.EntityFrameworkCore;
using ProductCRUD_API.Data;
using ProductCRUD_API.Services;
using ProductCRUD_API.DTOs;
using ProductCRUD_API.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

public class ProductServiceTests
{
    private ApplicationDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private ProductService GetService(ApplicationDbContext context)
    {
        return new ProductService(context);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddProduct()
    {
        var context = GetDbContext();
        var service = GetService(context);

        var dto = new ProductDto { ProductName = "Test Product" };

        var result = await service.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("Test Product", result.ProductName);
        Assert.Equal(1, context.Products.Count());
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnProducts()
    {
        var context = GetDbContext();

        context.Products.Add(new Product { ProductName = "P1" });
        context.Products.Add(new Product { ProductName = "P2" });
        await context.SaveChangesAsync();

        var service = GetService(context);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnProduct()
    {
        var context = GetDbContext();

        var product = new Product { ProductName = "P1" };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var service = GetService(context);

        var result = await service.GetByIdAsync(product.Id);

        Assert.NotNull(result);
        Assert.Equal("P1", result.ProductName);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrow_WhenNotFound()
    {
        var context = GetDbContext();
        var service = GetService(context);

        await Assert.ThrowsAsync<Exception>(() => service.GetByIdAsync(999));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProduct()
    {
        var context = GetDbContext();

        var product = new Product { ProductName = "Old" };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var service = GetService(context);

        var dto = new ProductDto { ProductName = "Updated" };

        await service.UpdateAsync(product.Id, dto);

        var updated = await context.Products.FindAsync(product.Id);

        Assert.Equal("Updated", updated.ProductName);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrow_WhenNotFound()
    {
        var context = GetDbContext();
        var service = GetService(context);

        var dto = new ProductDto { ProductName = "Updated" };

        await Assert.ThrowsAsync<Exception>(() => service.UpdateAsync(999, dto));
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveProduct()
    {
        var context = GetDbContext();

        var product = new Product { ProductName = "P1" };
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var service = GetService(context);

        await service.DeleteAsync(product.Id);

        Assert.Equal(0, context.Products.Count());
    }

    [Fact]
    public async Task DeleteAsync_ShouldThrow_WhenNotFound()
    {
        var context = GetDbContext();
        var service = GetService(context);

        await Assert.ThrowsAsync<Exception>(() => service.DeleteAsync(999));
    }
}