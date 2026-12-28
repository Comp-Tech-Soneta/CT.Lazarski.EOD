using Soneta.Types;
using Soneta.Types.JsonConverters;
using System;
using System.Text.Json.Serialization;

namespace CT.Lazarski.EOD.Models
{

    public class InvoicesResponse
    {
        [JsonPropertyName("invoices")]
        public Invoice[] Invoices { get; set; }
    }

    public class Invoice
    {
        [JsonPropertyName("id")] public string Id { get; set; }
        [JsonPropertyName("ksefId")] public string KsefId { get; set; }
        [JsonPropertyName("ksefCreationTime")] public string KsefCreationTime { get; set; }
        [JsonPropertyName("ksefXmlContent")] public string KsefXmlContent { get; set; }
        [JsonPropertyName("external")] public object External { get; set; }
        [JsonPropertyName("barcode")] public string Barcode { get; set; }
        [JsonPropertyName("contractor")] public Contractor Contractor { get; set; }
        [JsonPropertyName("correction")] public bool Correction { get; set; }
        [JsonPropertyName("correctedInvoiceId")] public string CorrectedInvoiceId { get; set; }
        [JsonPropertyName("znmpp")] public bool Znmpp { get; set; }
        [JsonPropertyName("registerType")] public string DefinicjaEwidencji { get; set; }
      //  [JsonPropertyName("netValueCurrency")] public string netValueCurrency{ get; set; } permantny null
        [JsonPropertyName("grossValueCurrency")] public decimal BruttoValueCurrency { get; set; }
        [JsonPropertyName("electronic")] public bool Electronic { get; set; }
        [JsonPropertyName("foreign")] public bool Foreign { get; set; }
        [JsonPropertyName("invoiceNumber")] public string InvoiceNumber { get; set; }
        [JsonPropertyName("invoiceType")] public object InvoiceType { get; set; }
        [JsonPropertyName("bankAccountNumber")] public string BankAccountNumber { get; set; }
        [JsonPropertyName("paymentType")] public string PaymentType { get; set; }
        [JsonPropertyName("invoiceDate")] public string InvoiceDate { get; set; }
        [JsonPropertyName("saleDate")] public string SaleDate { get; set; }
        [JsonPropertyName("receiptDate")] public string ReceiptDate { get; set; }
        [JsonPropertyName("daysToPay")] public int DaysToPay { get; set; }
        [JsonPropertyName("paymentDate")] public string PaymentDate { get; set; }
        [JsonPropertyName("paymentDescription")] public object PaymentDescription { get; set; }
        [JsonPropertyName("currency")] public string Waluta { get; set; }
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
        [JsonPropertyName("state")] public object State { get; set; }
        [JsonPropertyName("description")] public string Description { get; set; }

    }

    public class Contractor
    {
        [JsonPropertyName("id")] public string Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("nip")] public string NIP { get; set; }
        [JsonPropertyName("regon")] public string REGON { get; set; }
        [JsonPropertyName("street")] public string Street { get; set; }
        [JsonPropertyName("zipCode")] public string ZipCode { get; set; }
        [JsonPropertyName("city")] public string City { get; set; }
        [JsonPropertyName("countryCode")] public string KodKraju { get; set; }
    }

    public class File
    {
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("id")] public string Id { get; set; }
        [JsonPropertyName("url")] public string Url { get; set; }

    }

    public class Taxrate
    {
        [JsonPropertyName("taxRate")] public string TaxRate { get; set; }
        [JsonPropertyName("vatValue")] public decimal? VatValue { get; set; }
        [JsonPropertyName("netValue")] public decimal NetValue { get; set; }
        [JsonPropertyName("grossValue")] public decimal? GrossValue { get; set; }
        [JsonPropertyName("description")] public object Description { get; set; }

    }

    public class Cost
    {
        [JsonPropertyName("invoice")] public Invoice1 Invoice { get; set; }
        [JsonPropertyName("agreement")] public Agreement Agreement { get; set; }
        [JsonPropertyName("costType")] public string CostType { get; set; }
        [JsonPropertyName("warehouse")] public object Warehouse { get; set; }
        [JsonPropertyName("costValue")] public decimal CostValue { get; set; }
        [JsonPropertyName("costDescription")] public string CostDescription { get; set; }
        [JsonPropertyName("order")] public object Order { get; set; }
        [JsonPropertyName("pz")] public Pz Pz { get; set; }
        [JsonPropertyName("patient")] public Patient Patient { get; set; }
        [JsonPropertyName("mpk")] public string MPK { get; set; }
        [JsonPropertyName("managersAccount")] public string ManagersAccount { get; set; }
    }

    public class Invoice1

    {
        [JsonPropertyName("name")] public object Name { get; set; }
        [JsonPropertyName("id")] public string Id { get; set; }
        [JsonPropertyName("url")] public object Url { get; set; }
    }

    public class Agreement
    {
        [JsonPropertyName("name")] public object Name { get; set; }
        [JsonPropertyName("id")] public object Id { get; set; }
        [JsonPropertyName("url")] public object Url { get; set; }

    }

    public class Pz
    {
        [JsonPropertyName("id")] public object Id { get; set; }
        [JsonPropertyName("name")] public object Name { get; set; }
        [JsonPropertyName("realizationDate")] public object RealizationDate { get; set; }
        [JsonPropertyName("issueDate")] public object IssueDate { get; set; }
        [JsonPropertyName("number")] public object Number { get; set; }
        [JsonPropertyName("invoice")] public Invoice2 Invoice { get; set; }
        [JsonPropertyName("contractor")] public Contractor1 Contractor { get; set; }
        [JsonPropertyName("value")] public object Value { get; set; }
        [JsonPropertyName("transaction")] public object Transaction { get; set; }
        [JsonPropertyName("agreementNumber")] public object AgreementNumber { get; set; }
        [JsonPropertyName("orderNumber")] public object OrderNumber { get; set; }
        [JsonPropertyName("daysToPay")] public int DaysToPay { get; set; }
        [JsonPropertyName("description")] public object Description { get; set; }
        [JsonPropertyName("pzItems")] public object[] PzItems { get; set; }
    }

    public class Invoice2
    {
        [JsonPropertyName("name")] public object Name { get; set; }
        [JsonPropertyName("id")] public object Id { get; set; }
        [JsonPropertyName("url")] public object Url { get; set; }
    }

    public class Contractor1
    {
        [JsonPropertyName("name")] public object Name { get; set; }
        [JsonPropertyName("id")] public object Id { get; set; }
        [JsonPropertyName("url")] public object Url { get; set; }
    }

    public class Patient
    {
        [JsonPropertyName("name")] public object Name { get; set; }
        [JsonPropertyName("id")] public object Id { get; set; }
        [JsonPropertyName("url")] public object Url { get; set; }
    }

}
