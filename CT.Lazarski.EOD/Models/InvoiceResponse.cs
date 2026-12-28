using System;
using System.Text.Json.Serialization;

namespace CT.Lazarski.EOD.Models
{

    public class CorrectionResponse
    {
        [JsonPropertyName("corrections")]
        public Correction[] Corrections { get; set; }
    }

    public class Correction
    {
        [JsonPropertyName("mainInvoiceId")] public string mainInvoiceId { get; set; }

        [JsonPropertyName("correctionInvoice")] public CorrectionInvoice correctionInvoice { get; set; }
    }

    public class CorrectionInvoice {
        [JsonPropertyName("id")] public string Id { get; set; }
      

        
        [JsonPropertyName("external")] public object External { get; set; }
        [JsonPropertyName("barcode")] public string Barcode { get; set; }
        [JsonPropertyName("contractor")] public Contractor Contractor { get; set; }
        [JsonPropertyName("correction")] public bool Correction { get; set; }
        [JsonPropertyName("correctedInvoiceId")] public string CorrectedInvoiceId { get; set; }
        [JsonPropertyName("foreign")] public bool Foreign { get; set; }
        [JsonPropertyName("invoiceNumber")] public string InvoiceNumber { get; set; }
        [JsonPropertyName("bankAccountNumber")] public string BankAccountNumber { get; set; }
        [JsonPropertyName("paymentType")] public string PaymentType { get; set; }
        [JsonPropertyName("invoiceDate")] public string InvoiceDate { get; set; }
        [JsonPropertyName("saleDate")] public string SaleDate { get; set; }
        [JsonPropertyName("receiptDate")] public string ReceiptDate { get; set; }
        [JsonPropertyName("daysToPay")] public int DaysToPay { get; set; }
        [JsonPropertyName("paymentDate")] public string PaymentDate { get; set; }
        [JsonPropertyName("currency")] public string Currency { get; set; }
        [JsonPropertyName("exchangeRate")] public double ExchangeRate { get; set; }
        [JsonPropertyName("exchangeRateDate")] public object ExchangeRateDate { get; set; }
        [JsonPropertyName("creationTime")] public DateTime CreationTime { get; set; }
        [JsonPropertyName("modificationTime")] public DateTime ModificationTime { get; set; }
        [JsonPropertyName("netValue")] public decimal NetValue { get; set; }
        [JsonPropertyName("grossValue")] public decimal GrossValue { get; set; }
        [JsonPropertyName("taxValue")] public decimal TaxValue { get; set; }
        [JsonPropertyName("agreementId")] public object AgreementId { get; set; }
        [JsonPropertyName("file")] public File File { get; set; }
        [JsonPropertyName("taxRates")] public Taxrate[] TaxRates { get; set; }
        [JsonPropertyName("costs")] public Cost[] Costs { get; set; }
        [JsonPropertyName("files")] public object[] Files { get; set; }
        [JsonPropertyName("additionalReferences")] public object AdditionalReferences { get; set; }
    }
}
