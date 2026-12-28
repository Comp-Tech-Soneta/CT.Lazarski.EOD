using CT.Lazarski.EOD;
using CT.Lazarski.EOD.Config;
using CT.Lazarski.EOD.Extensions;
using CT.Lazarski.EOD.Models;
using Soneta.Business;
using Soneta.Business.Db;
using Soneta.Business.UI;
using Soneta.Core;
using Soneta.CRM;
using Soneta.EwidencjaVat;
using Soneta.Kasa;
using Soneta.Ksiega;
using Soneta.Tools;
using Soneta.Types;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using CT.Lazarski.EOD.KSeF;
using static Soneta.Kadry.Pracownik.ZapiszTeczkęDoPlikuWorker;
using static KSeF.Client.Core.Infrastructure.Rest.Routes;

[assembly: Worker(typeof(ImportEod), typeof(DokEwidencja))]
[assembly: Worker(typeof(LinkEod), typeof(DokEwidencji))]

namespace CT.Lazarski.EOD
{
    public partial class ImportEod
    {
        private readonly IHttpClientFactory httpClientFactory;

        public ImportEod(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        [Context, Required]
        public ImportParams Pars { get; set; }

        //ImportInvoices and ImportCorrections NEED REFACTORING AFTER TESTS
        [Action("Import z EOD", Mode = ActionMode.SingleSession, Target = ActionTarget.Toolbar, Priority = 1200)]
        public void ImportInvoices()
        {
            Log log = new Log("Import EOD", true);

            ConfigEod configEod = new ConfigEod() { Session = Pars.Context.Session };

            Uri baseUri = new Uri(configEod.UrlAPI);

            int counter = 1;
            while (true)
            {
                HttpRequestMessage httpRequest = new HttpRequestMessage();

                var uri = baseUri.AddParameter("statusDateFrom", $"{Pars.Okres.From.Year}/{Pars.Okres.From.Month}/{Pars.Okres.From.Day}")
                                 .AddParameter("statusDateTo", $"{Pars.Okres.To.Year}/{Pars.Okres.To.Month}/{Pars.Okres.To.Day}")
                                 .AddParameter("page", counter.ToString())
                                 .AddParameter("pageSize", "100");

                httpRequest.Method = HttpMethod.Get;
                httpRequest.RequestUri = uri;
                httpRequest.Headers.Add("accept", "application/json");
                httpRequest.Headers.Add("api-key", configEod.ApiKey);
                

                var httpClient = httpClientFactory.CreateClient();

                var response = httpClient.SendAsync(httpRequest).GetAwaiter().GetResult();
                var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if (Pars.LogiKatalog != null)
                {
                    System.IO.File.WriteAllText(Pars.LogiKatalog + $"\\log_{Pars.Okres}_{DateTime.Today.ToShortDateString()}.json", content);
                }

                InvoicesResponse invoices = JsonSerializer.Deserialize<InvoicesResponse>(content);

                if (invoices.Invoices.Length == 0)
                {
                    break;
                }

                AddInvoices(invoices, log, configEod);
                counter++;
            }
        }

     //   [Action("Import korekt z EOD", Mode = ActionMode.SingleSession, Target = ActionTarget.Toolbar, Priority = 1200)]
        public void ImportCorrections()
        {
            Log log = new Log("Import korekt EOD", true);

            ConfigEod configEod = new ConfigEod() { Session = Pars.Context.Session };

            Uri baseUri = new Uri(configEod.UrlAPI.Replace("integration/invoice", "integration/correction")); //REMAKE INTO CONFIG + SUFFIX BASED ON METHOD

            int counter = 1;
            while (true)
            {
                HttpRequestMessage httpRequest = new HttpRequestMessage();

                var uri = baseUri.AddParameter("statusDateFrom", $"{Pars.Okres.From.Year}/{Pars.Okres.From.Month}/{Pars.Okres.From.Day}")
                                 .AddParameter("statusDateTo", $"{Pars.Okres.To.Year}/{Pars.Okres.To.Month}/{Pars.Okres.To.Day}")
                                 .AddParameter("page", counter.ToString())
                                 .AddParameter("pageSize", "100");

                httpRequest.Method = HttpMethod.Get;
                httpRequest.RequestUri = uri;
                httpRequest.Headers.Add("accept", "application/json");
                httpRequest.Headers.Add("api-key", configEod.ApiKey);

                var httpClient = httpClientFactory.CreateClient();

                var response = httpClient.SendAsync(httpRequest).GetAwaiter().GetResult();
                var content = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();

                if (Pars.LogiKatalog != null)
                {
                    System.IO.File.WriteAllText(Pars.LogiKatalog + $"\\log_{Pars.Okres}_{DateTime.Today.ToShortDateString()}.json", content);
                }

                CorrectionResponse corrections = JsonSerializer.Deserialize<CorrectionResponse>(content);

                if (corrections.Corrections.Length == 0)
                {
                    break;
                }

                AddCorrections(corrections, log, configEod);
                counter++;
            }
        }

        private void AddInvoices(InvoicesResponse invoices, Log log, ConfigEod configEod)
        {
            foreach (var invoice in invoices.Invoices)
                if (invoice.State!= null && invoice.State.ToString()== "Faktura zaakceptowana")
                {
                    try
                    {
                        var session = Pars.Context.Session;
                        var typ = TypDokumentu.ZakupEwidencja;

                        var zakupyewidencji = session.GetCore().DokEwidencja.WgTyp[typ].CreateView();

                        zakupyewidencji.Condition = new FieldCondition.NotEqual("Definicja.Symbol", "Z_B2B");

                        // if (session.GetCore().DokEwidencja.WgNumeruDokumentu.Any(d => (string)d.Features[configEod.IdFeature] == invoice.Id))
                        if (zakupyewidencji.Any(d => (string)d.Features[configEod.IdFeature] == invoice.Id))
                        {
                            log.WriteLine("Dokument o ID zewn. " + invoice.Id + " już istnieje, import jest pominięty.");
                            continue;
                        }

                        using (ITransaction transaction = session.Logout(true))
                        {
                            ZakupEwidencja zakup = new ZakupEwidencja();
                            session.GetCore().DokEwidencja.AddRow(zakup);

                            Kontrahent kontrahent = null;
                            kontrahent = session.GetCRM().Kontrahenci.WgNIP[invoice.Contractor.NIP].FirstOrDefault();

                            if (kontrahent == null || kontrahent== session.GetCRM().Kontrahenci.Incydentalny)
                            {

                                zakup.Podmiot = session.GetCRM().Kontrahenci.Incydentalny;

                                zakup.DaneKontrahenta.Nazwa =  Regex.Replace(invoice.Contractor.Name.HtmlDecode(), "<.*?>", string.Empty);
                                if (!invoice.Contractor.KodKraju.IsNullOrEmpty())
                                    zakup.DaneKontrahenta.Adres.KodKraju =invoice.Contractor.KodKraju;

                                    if (!invoice.Contractor.Street.IsNullOrEmpty())
                                    zakup.DaneKontrahenta.Adres.Ulica = invoice.Contractor.Street;
                                if (!invoice.Contractor.ZipCode.IsNullOrEmpty()&&invoice.Contractor?.KodKraju=="PL")
                                    zakup.DaneKontrahenta.Adres.KodPocztowy = Convert.ToInt32(invoice.Contractor.ZipCode.Replace("-", ""));
                                else
                                    zakup.DaneKontrahenta.Adres.KodPocztowyS = invoice?.Contractor?.ZipCode;

                                if (!invoice.Contractor.City.IsNullOrEmpty())
                                    zakup.DaneKontrahenta.Adres.Miejscowosc = invoice.Contractor.City;

                                if (!invoice.Contractor.NIP.IsNullOrEmpty())
                                    zakup.DaneKontrahenta.NIP = invoice.Contractor.NIP;

                                //  log.WriteLine($"Kontrahent dla dokumentu o ID zewn. {invoice.Id} nr. {invoice.InvoiceNumber} nie ma numeru NIP; uzupełnij go w systemie zewnętrznym EOD");
                            }
                            else
                            {

                                zakup.Podmiot = kontrahent;
                            }

                            DateTime saleDate;
                            DateTime.TryParse(invoice.SaleDate, out saleDate);
                            DateTime receiptDate;
                            DateTime.TryParse(invoice.ReceiptDate, out receiptDate);
                            DateTime invoiceDate;
                            DateTime.TryParse(invoice.InvoiceDate, out invoiceDate);
                            DateTime paymentDate;
                            DateTime.TryParse(invoice.PaymentDate, out paymentDate);


                            DateTime ksefDate;
                            DateTime.TryParse(invoice.KsefCreationTime, out ksefDate);


                            DefinicjaDokumentu dd = null;
                            string nazwadef= (invoice.DefinicjaEwidencji == null ? "brak" : invoice.DefinicjaEwidencji);

                            var def = session.CoreModule().DefDokumentow.WgTypu[Soneta.Core.TypDokumentu.ZakupEwidencja].CreateView();
                            foreach (var d in def)
                                if (d.Nazwa == nazwadef)
                                    dd = d;
                            
                            
                            if (dd == null) 
                           dd = session.GetCore().DefDokumentow.WgSymbolu[configEod.Definicja];

                            



                            zakup.Definicja = dd;

                            zakup.DataDokumentu = invoiceDate;
                            zakup.DataWplywu = receiptDate;
                            zakup.DataOperacji = saleDate;


                            //KSEF
                            if (invoice.KsefId != null && invoice.KsefXmlContent!=null && invoice.KsefCreationTime!=null)
                            {
                                KSeFKomunikat kSeFKomunikat = new KSeFKomunikat();
                                session.GetCore().KSeFKomunikaty.AddRow(kSeFKomunikat);
                                zakup.KSeFKomunikat = kSeFKomunikat;
                                zakup.KSeFKomunikat.NumerDokumentuKSeF = invoice.KsefId;
                                zakup.KSeFKomunikat.RodzajKonta = Soneta.Core.Enums.RodzajKonta.Produkcyjne;
                                zakup.SetUnikalnoscEwidencjiVerifier();

                                KsefImportHelper.DodajPlikKSeFDoDokumentu(invoice.KsefXmlContent, zakup, ksefDate, invoice.KsefId);
                            }
                            //KSEF

                            if (invoice.Correction)
                            zakup.NrDokumentuK= invoice.CorrectedInvoiceId==null? "null": invoice.CorrectedInvoiceId;
                            zakup.NumerDokumentu = invoice.InvoiceNumber;
                            //   zakup.NumerDodatkowy = invoice.Id;
                            zakup.Wartosc = new Currency(invoice.GrossValue);
                            zakup.Features[configEod.IdFeature] = invoice.Id;
                            zakup.Features[configEod.BarcodeFeature] = invoice.Barcode;
                            string opis = invoice.Description == null ? "Brak opisu dokumentu w  EOD" : Regex.Replace(invoice.Description.HtmlDecode(), "<.*?>", string.Empty);
                            if (opis.Length > 80)
                                opis = opis.Substring(0, 80);

                            zakup.Opis = opis;

                            //OPISY ANALITYCZNE
                            foreach (var cost in invoice.Costs)
                            {
                                ElementOpisuEwidencji elementOpisuEwidencji = new ElementOpisuEwidencji(zakup);
                                session.GetKsiega().OpisAnalityczny.AddRow(elementOpisuEwidencji);
                                elementOpisuEwidencji.Wymiar = cost.CostType.Substring(0, 1);
                                elementOpisuEwidencji.Kwota = cost.CostValue;
                                string oAopis = cost.CostDescription is null ? zakup.Opis : Regex.Replace(cost.CostDescription.HtmlDecode(), "<.*?>", string.Empty);
                                if (oAopis.Length > 80)
                                    oAopis = oAopis.Substring(0, 80);
                                elementOpisuEwidencji.Opis =oAopis;
                                elementOpisuEwidencji.Symbol = cost.CostType;
                                elementOpisuEwidencji.CentrumKosztow = session.GetCore().CentraKosztow.WgNazwy[cost.MPK];

                                ElemSlownika es = null;

                                foreach (ElemSlownika ess in session.GetKsiega().ElemSlownikow)
                                    if (ess.Symbol == cost.ManagersAccount)
                                        es = ess;

                                elementOpisuEwidencji.Features["Słownik"] = es;

                            }

                            //VAT
                            if (invoice.TaxValue is 0)
                            {
                                zakup.PodlegaVAT = false;
                            }
                            else
                            {
                                zakup.PodlegaVAT = true;
                                foreach (var tax in invoice.TaxRates)
                                {
                                    ElemEwidencjiVATZakup vat = new ElemEwidencjiVATZakup(zakup);
                                    session.GetEwidencjaVat().EleEwidencjiVATT.AddRow(vat);

                                    vat.DefinicjaStawki = session.GetCore().DefStawekVat.WgKodu[tax.TaxRate.Replace(".00", "").Replace(".0", "") + "%"];
                                    vat.Netto = tax.NetValue;
                                    vat.VAT = (Currency)tax.VatValue;

                                    if (vat.Netto.Value==0)
                                        vat.Delete();
                                }
                            }

                            //USUNIECIE DOMYSLNEJ PLATNOSCI
                            if (zakup.Platnosci.Any)
                            {
                                foreach (Row item in zakup.Platnosci)
                                {
                                    item.Delete();
                                }
                            }
                            zakup.Note= "Wartość z pola grossValueCurrency "+invoice.BruttoValueCurrency+" "+invoice.Waluta;   

                            //PLATNOSC
                            if (invoice.GrossValue > 0)
                            {
                                Zobowiazanie zobowiazanie = new Zobowiazanie(zakup);

                                session.GetKasa().Platnosci.AddRow(zobowiazanie);
                                zobowiazanie.Kwota = new Currency( invoice.BruttoValueCurrency,invoice.Waluta );
                                if(invoice.Waluta!="PLN")
                                zobowiazanie.KwotaKsiegi = new Currency(invoice.GrossValue);
                                zobowiazanie.Termin = paymentDate;
                                zobowiazanie.EwidencjaSP = session.GetKasa().EwidencjeSP.WgNazwy["Firmowy rachunek bankowy"];
                                zobowiazanie.SposobZaplaty = session.GetKasa().SposobyZaplaty.WgNazwy[invoice.PaymentType is null ? "Przelew" : invoice.PaymentType];
                                zobowiazanie.Opis = invoice.InvoiceNumber;                             //Sprawdzam rachunek bankowy podmiotu

                                if (zobowiazanie.SposobZaplaty.Nazwa == "Przelew")
                                {
                                    var rnkip = session.GetKasa().RachBankPodmiot.WgPodmiot[zobowiazanie.Podmiot].CreateView();
                                    RachunekBankowyPodmiotu rbp = null;

                                    foreach (RachunekBankowyPodmiotu rb in rnkip)
                                        if (rb.Rachunek.Numer.ToString().Replace(" ", "") == invoice.BankAccountNumber)
                                            rbp = rb;

                                    if (rbp == null && invoice.BankAccountNumber != null)
                                    {
                                        RachunekBankowyKontrahenta rbk = new RachunekBankowyKontrahenta(zobowiazanie.Podmiot);

                                        session.GetKasa().RachBankPodmiot.AddRow(rbk);
                                        rbk.Rachunek.Numer.Numer = invoice.BankAccountNumber;
                                        rbk.Domyslne = true;
                                        rbp = rbk;

                                    }

                                    zobowiazanie.Rachunek = rbp;
                                }
                            }
                            if (invoice.GrossValue < 0)
                            {
                                Naleznosc naleznosc = new Naleznosc(zakup);

                                session.GetKasa().Platnosci.AddRow(naleznosc);
                                naleznosc.Kwota =- new Currency(invoice.BruttoValueCurrency, invoice.Waluta);
                                if (invoice.Waluta != "PLN")
                                    naleznosc.KwotaKsiegi =- new Currency(invoice.BruttoValueCurrency);
                                naleznosc.Termin = paymentDate;
                                naleznosc.EwidencjaSP = session.GetKasa().EwidencjeSP.WgNazwy["Firmowy rachunek bankowy"];
                                naleznosc.SposobZaplaty = session.GetKasa().SposobyZaplaty.WgNazwy[invoice.PaymentType is null ? "Przelew" : invoice.PaymentType];
                                naleznosc.Opis = invoice.InvoiceNumber;
                                
                            }
                            //LINK DO EOD
                            if (invoice.File.Name is not null)
                            {
                                Attachment attachment = new Attachment(zakup, AttachmentType.Attachments);
                                session.GetBusiness().Attachments.AddRow(attachment);

                                attachment.SubType = SubTypeType.Https;

                                string nazwa = invoice.File != null ? invoice.File.Name : "";

                                if (nazwa.Length > 255) { nazwa = nazwa.Substring(0, 255); }

                                attachment.Name = nazwa;


                                attachment.Link = invoice.File.Url != null ? invoice.File.Url : "";
                            }

                           

                            
                           

                            //ATTACHMENT
                            Attachment invoiceJsonAttachment = new Attachment(zakup, AttachmentType.Attachments);
                            session.GetBusiness().Attachments.AddRow(invoiceJsonAttachment);

                            invoiceJsonAttachment.Name = $"{DateTime.Now}.json";
                            var invoiceJson = JsonSerializer.Serialize(invoice, new JsonSerializerOptions { WriteIndented = true });

                            using (var stream = GenerateStreamFromString(invoiceJson))
                            {
                                invoiceJsonAttachment.LoadFromStream(stream);
                            }

                            transaction.Commit();
                        }
                    }
                    catch (Exception ex)
                    {
                        log.WriteLine($"Błąd przy imporcie dokumentu o ID zewn. {invoice.Id}, zweryfikuj go w EOD. Wiadomość błędu: {ex.Message}");
                    }
                }
        }
        private void AddCorrections(CorrectionResponse corrections, Log log, ConfigEod configEod)
        {
            foreach (var correction in corrections.Corrections)
            {
                try
                {
                    var session = Pars.Context.Session;
                    var typ = TypDokumentu.ZakupEwidencja;

                    var zakupyewidencji = session.GetCore().DokEwidencja.WgTyp[typ].CreateView();

                    zakupyewidencji.Condition = new FieldCondition.NotEqual("Definicja.Symbol", "Z_B2B");

                    // if (session.GetCore().DokEwidencja.WgNumeruDokumentu.Any(d => (string)d.Features[configEod.IdFeature] == invoice.Id))
                    if (zakupyewidencji.Any(d => (string)d.Features[configEod.IdFeature] == correction.correctionInvoice.Id))
                    {
                        log.WriteLine("Dokument o ID zewn. " + correction.correctionInvoice.Id + " już istnieje, import jest pominięty.");
                        continue;
                    }

                    using (ITransaction transaction = session.Logout(true))
                    {
                        ZakupEwidencja zakup = new ZakupEwidencja();
                        session.GetCore().DokEwidencja.AddRow(zakup);

                        Kontrahent kontrahent = null;
                        kontrahent = session.GetCRM().Kontrahenci.WgNIP[correction.correctionInvoice.Contractor.NIP].FirstOrDefault();

                        if (kontrahent == null || kontrahent== session.GetCRM().Kontrahenci.Incydentalny)
                        {
                            zakup.Podmiot = session.GetCRM().Kontrahenci.Incydentalny;

                            zakup.DaneKontrahenta.Nazwa =  Regex.Replace(correction.correctionInvoice.Contractor.Name.HtmlDecode(), "<.*?>", string.Empty);

                            if (!correction.correctionInvoice.Contractor.Street.IsNullOrEmpty())
                                zakup.DaneKontrahenta.Adres.Ulica = correction.correctionInvoice.Contractor.Street;
                            if (!correction.correctionInvoice.Contractor.ZipCode.IsNullOrEmpty())
                                zakup.DaneKontrahenta.Adres.KodPocztowy = Convert.ToInt32(correction.correctionInvoice.Contractor.ZipCode.Replace("-", ""));
                            if (!correction.correctionInvoice.Contractor.City.IsNullOrEmpty())
                                zakup.DaneKontrahenta.Adres.Miejscowosc = correction.correctionInvoice.Contractor.City;
                        }
                        else
                        {
                            zakup.Podmiot = kontrahent;
                        }

                        DateTime saleDate;
                        DateTime.TryParse(correction.correctionInvoice.SaleDate, out saleDate);
                        DateTime receiptDate;
                        DateTime.TryParse(correction.correctionInvoice.ReceiptDate, out receiptDate);

                        DateTime paymentDate;
                        DateTime.TryParse(correction.correctionInvoice.PaymentDate, out paymentDate);


                        zakup.Definicja = session.GetCore().DefDokumentow.WgSymbolu[configEod.Definicja];

                        zakup.DataWplywu = receiptDate;
                        zakup.DataOperacji = saleDate;
                        zakup.NumerDokumentu = correction.correctionInvoice.InvoiceNumber;
                        //zakup.KorektaDo = (DokEwidencji)zakupyewidencji.FirstOrDefault(d => (string)d.Features[configEod.IdFeature] == correction.mainInvoiceId);
                        zakup.NrDokumentuK = correction.mainInvoiceId;
                        zakup.Wartosc = new Currency(correction.correctionInvoice.GrossValue);
                        zakup.Features[configEod.IdFeature] = correction.correctionInvoice.Id;
                        zakup.Features[configEod.BarcodeFeature] = correction.correctionInvoice.Barcode;
                        string opis = "Brak opisu dokumentu w  EOD";
                        if (opis.Length > 80)
                            opis = opis.Substring(0, 80);

                        zakup.Opis = opis;

                        //OPISY ANALITYCZNE
                        foreach (var cost in correction.correctionInvoice.Costs)
                        {
                            ElementOpisuEwidencji elementOpisuEwidencji = new ElementOpisuEwidencji(zakup);
                            session.GetKsiega().OpisAnalityczny.AddRow(elementOpisuEwidencji);
                            elementOpisuEwidencji.Wymiar = cost.CostType.Substring(0, 1);
                            elementOpisuEwidencji.Kwota = cost.CostValue;
                            string oAopis = cost.CostDescription is null ? zakup.Opis : Regex.Replace(cost.CostDescription.HtmlDecode(), "<.*?>", string.Empty);
                            if (oAopis.Length > 80)
                                oAopis = oAopis.Substring(0, 80);
                            elementOpisuEwidencji.Opis =oAopis;
                            elementOpisuEwidencji.Symbol = cost.CostType;
                            elementOpisuEwidencji.CentrumKosztow = session.GetCore().CentraKosztow.WgNazwy[cost.MPK];

                            ElemSlownika es = null;

                            foreach (ElemSlownika ess in session.GetKsiega().ElemSlownikow)
                                if (ess.Symbol == cost.ManagersAccount)
                                    es = ess;

                            elementOpisuEwidencji.Features["Słownik"] = es;
                        }

                        //VAT
                        if (correction.correctionInvoice.TaxValue is 0)
                        {
                            zakup.PodlegaVAT = false;
                        }
                        else
                        {
                            zakup.PodlegaVAT = true;
                            foreach (var tax in correction.correctionInvoice.TaxRates)
                            {
                                ElemEwidencjiVATZakup vat = new ElemEwidencjiVATZakup(zakup);
                                session.GetEwidencjaVat().EleEwidencjiVATT.AddRow(vat);

                                vat.DefinicjaStawki = session.GetCore().DefStawekVat.WgKodu[tax.TaxRate.Replace(".00", "").Replace(".0", "") + "%"];
                                vat.Netto = tax.NetValue;
                                vat.VAT = (Currency)tax.VatValue;

                                if (vat.Netto.Value==0)
                                    vat.Delete();
                            }
                        }

                        //USUNIECIE DOMYSLNEJ PLATNOSCI
                        if (zakup.Platnosci.Any)
                        {
                            foreach (Row item in zakup.Platnosci)
                            {
                                item.Delete();
                            }
                        }

                        //PLATNOSC
                        Zobowiazanie zobowiazanie = new Zobowiazanie(zakup);

                        session.GetKasa().Platnosci.AddRow(zobowiazanie);
                        zobowiazanie.Kwota = correction.correctionInvoice.GrossValue;
                        //zobowiazanie.TerminDni = correction.correctionInvoice.DaysToPay;
                        zobowiazanie.Termin = paymentDate;
                        zobowiazanie.EwidencjaSP = session.GetKasa().EwidencjeSP.WgNazwy["Firmowy rachunek bankowy"];
                        zobowiazanie.SposobZaplaty = session.GetKasa().SposobyZaplaty.WgNazwy[correction.correctionInvoice.PaymentType is null ? "Przelew" : correction.correctionInvoice.PaymentType];
                        zobowiazanie.Opis = correction.correctionInvoice.InvoiceNumber;

                        //LINK DO EOD
                        if (correction.correctionInvoice.File.Name is not null)
                        {
                            Attachment attachment = new Attachment(zakup, AttachmentType.Attachments);
                            session.GetBusiness().Attachments.AddRow(attachment);

                            attachment.SubType = SubTypeType.Https;

                            string nazwa = correction.correctionInvoice.File != null ? correction.correctionInvoice.File.Name : "";

                            if (nazwa.Length > 255) { nazwa = nazwa.Substring(0, 255); }

                            attachment.Name = nazwa;

                            attachment.Link = correction.correctionInvoice.File.Url != null ? correction.correctionInvoice.File.Url : "";
                        }

                        //ATTACHMENT
                        Attachment invoiceJsonAttachment = new Attachment(zakup, AttachmentType.Attachments);
                        session.GetBusiness().Attachments.AddRow(invoiceJsonAttachment);

                        invoiceJsonAttachment.Name = $"{DateTime.Now}.json";
                        var invoiceJson = JsonSerializer.Serialize(correction.correctionInvoice, new JsonSerializerOptions { WriteIndented = true });

                        using (var stream = GenerateStreamFromString(invoiceJson))
                        {
                            invoiceJsonAttachment.LoadFromStream(stream);
                        }

                        transaction.Commit();
                    }
                }
                catch (Exception ex)
                {
                    log.WriteLine($"Błąd przy imporcie dokumentu o ID zewn. {correction.correctionInvoice.Id}, zweryfikuj go w EOD. Wiadomość błędu: {ex.Message}");
                }
            }
        }
        private static Stream GenerateStreamFromString(string content)
        {
            var stream = new MemoryStream();
            var writer = new StreamWriter(stream);
            writer.Write(content);
            writer.Flush();
            stream.Position = 0;

            return stream;
        }
    }

    public class LinkEod
    {
        [Context]
        public DokEwidencji Dokument { get; set; }

        [Action("Otwórz fakturę w EOD", Mode = ActionMode.SingleSession, Target = ActionTarget.Toolbar, Priority = 1200)]
        public HyperlinkResult GetLink()
        {
            var attachment = (Attachment)Dokument.Attachments.CreateView().First(a => (a as Attachment).SubType == SubTypeType.Https);

            string resLink = attachment.Link;

            return new HyperlinkResult(resLink, NavigationTarget.NewWindow);
        }

        public static bool IsVisibleGetLink(DokEwidencji dokEwidencji)
        {
            return dokEwidencji.Attachments.CreateView().Any(a => (a as Attachment).SubType == SubTypeType.Https);
        }
    }
}
