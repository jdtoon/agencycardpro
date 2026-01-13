using AgencyCardPro.Data;
using AgencyCardPro.Modules.Clients.Entities;
using AgencyCardPro.Modules.Clients.Services;
using Microsoft.EntityFrameworkCore;

namespace AgencyCardPro.Tests;

public class ClientServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly ClientService _sut;

    public ClientServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _sut = new ClientService(_db);
    }

    public void Dispose()
    {
        _db.Database.EnsureDeleted();
        _db.Dispose();
    }

    [Fact]
    public async Task CreateAsync_CreatesIndividualClient_ByDefault()
    {
        var dto = new ClientFormDto
        {
            Name = "John Doe",
            Email = "john@example.com"
        };

        var client = await _sut.CreateAsync(dto);

        Assert.NotNull(client);
        Assert.Equal("John Doe", client.Name);
        Assert.Equal(ClientType.Individual, client.ClientType);
        Assert.Equal(ClientStatus.Active, client.Status);
        Assert.Null(client.CreditTermDays);
    }

    [Fact]
    public async Task CreateAsync_CreatesCompanyClient_WithCreditTerms()
    {
        var dto = new ClientFormDto
        {
            Name = "Travel Agency Inc",
            Company = "Travel Agency Inc",
            Email = "info@travelagency.com",
            ClientType = ClientType.Company,
            Status = ClientStatus.Active,
            CreditTermDays = 30,
            CreditLimit = 50000m,
            PreferredCurrencyCode = "USD"
        };

        var client = await _sut.CreateAsync(dto);

        Assert.NotNull(client);
        Assert.Equal("Travel Agency Inc", client.Name);
        Assert.Equal(ClientType.Company, client.ClientType);
        Assert.Equal(ClientStatus.Active, client.Status);
        Assert.Equal(30, client.CreditTermDays);
        Assert.Equal(50000m, client.CreditLimit);
        Assert.Equal("USD", client.PreferredCurrencyCode);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesB2BFields()
    {
        var client = new Client
        {
            Id = 1,
            Name = "Test Client",
            ClientType = ClientType.Individual,
            Status = ClientStatus.Active
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var dto = new ClientFormDto
        {
            Name = "Test Client",
            ClientType = ClientType.Company,
            Status = ClientStatus.OnHold,
            CreditTermDays = 60,
            CreditLimit = 100000m,
            PreferredCurrencyCode = "EUR"
        };

        await _sut.UpdateAsync(1, dto);

        var updated = await _db.Clients.FindAsync(1);
        Assert.NotNull(updated);
        Assert.Equal(ClientType.Company, updated.ClientType);
        Assert.Equal(ClientStatus.OnHold, updated.Status);
        Assert.Equal(60, updated.CreditTermDays);
        Assert.Equal(100000m, updated.CreditLimit);
        Assert.Equal("EUR", updated.PreferredCurrencyCode);
    }

    [Fact]
    public async Task GetDetailsAsync_IncludesB2BFields()
    {
        var client = new Client
        {
            Id = 1,
            Name = "Company Client",
            Company = "Test Corp",
            ClientType = ClientType.Company,
            Status = ClientStatus.Active,
            CreditTermDays = 45,
            CreditLimit = 75000m,
            PreferredCurrencyCode = "GBP"
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var details = await _sut.GetDetailsAsync(1);

        Assert.NotNull(details);
        Assert.Equal(ClientType.Company, details.ClientType);
        Assert.Equal(ClientStatus.Active, details.Status);
        Assert.Equal(45, details.CreditTermDays);
        Assert.Equal(75000m, details.CreditLimit);
        Assert.Equal("GBP", details.PreferredCurrencyCode);
    }

    [Fact]
    public async Task GetPaginatedAsync_IncludesB2BFields()
    {
        _db.Clients.AddRange(
            new Client
            {
                Name = "Individual Client",
                ClientType = ClientType.Individual,
                Status = ClientStatus.Active
            },
            new Client
            {
                Name = "Company Client",
                ClientType = ClientType.Company,
                Status = ClientStatus.Active,
                CreditTermDays = 30
            }
        );
        await _db.SaveChangesAsync();

        var result = await _sut.GetPaginatedAsync(new ClientFilterDto { PageSize = 10 });

        Assert.Equal(2, result.TotalCount);
        Assert.Contains(result.Items, c => c.ClientType == ClientType.Individual);
        Assert.Contains(result.Items, c => c.ClientType == ClientType.Company && c.CreditTermDays == 30);
    }

    [Fact]
    public async Task GetDetailsAsync_IncludesContactsList()
    {
        var client = new Client
        {
            Id = 1,
            Name = "Test Client",
            ClientType = ClientType.Company,
            Contacts = new List<ClientContact>
            {
                new ClientContact
                {
                    Name = "Primary Contact",
                    Email = "primary@example.com",
                    IsPrimary = true,
                    ReceivesQuotes = true
                },
                new ClientContact
                {
                    Name = "Secondary Contact",
                    Email = "secondary@example.com",
                    IsPrimary = false,
                    ReceivesInvoices = true
                }
            }
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        var details = await _sut.GetDetailsAsync(1);

        Assert.NotNull(details);
        Assert.Equal(2, details.Contacts.Count);
        Assert.Contains(details.Contacts, c => c.IsPrimary && c.Name == "Primary Contact");
        Assert.Contains(details.Contacts, c => !c.IsPrimary && c.Name == "Secondary Contact");
        
        // Primary contact should be first due to OrderByDescending(IsPrimary)
        Assert.True(details.Contacts[0].IsPrimary);
    }
}
