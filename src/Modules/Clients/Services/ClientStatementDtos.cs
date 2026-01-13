namespace AgencyCardPro.Modules.Clients.Services;

public class ClientStatementRowDto
{
    public DateTime Date { get; set; }
    public string Reference { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public decimal Balance { get; set; }
}

public class ClientAgingDto
{
    public decimal Current { get; set; }           // 0-30 days
    public decimal Days31To60 { get; set; }
    public decimal Days61To90 { get; set; }
    public decimal Over90 { get; set; }
    public decimal Total { get; set; }
    public string CurrencyCode { get; set; } = "";
}

public class ClientStatementDto
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public DateTime AsOfDate { get; set; }
    public List<ClientStatementRowDto> Rows { get; set; } = new();
    public ClientAgingDto Aging { get; set; } = new();
    public string CurrencyCode { get; set; } = "";
}
