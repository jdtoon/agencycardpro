namespace AgencyCardPro.Modules.Quotes.Views;

public record QuoteAutoSaveFieldsModel(int? QuoteId, string ReferenceNumber);

public record QuoteAutoSaveIndicatorModel(string State);

public record QuoteAutoSaveOobModel(int? QuoteId, string ReferenceNumber, string IndicatorState);
