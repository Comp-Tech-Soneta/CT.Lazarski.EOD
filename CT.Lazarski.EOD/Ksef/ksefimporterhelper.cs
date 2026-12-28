using System;
using System.Xml.Linq;
using Soneta.Business;
using Soneta.Core;
using Soneta.EwidencjaVat;
using Soneta.KSeF;
using Soneta.Tools;
using Soneta.Types;

namespace CT.Lazarski.EOD.KSeF;

public static class KsefImportHelper
{
    public static KSeFPlik DodajPlikKSeFDoDokumentu(string ksefXml, DokEwidencji dokument, Date data, string numerKsef)
    {
        if (string.IsNullOrWhiteSpace(ksefXml))
        {
            throw new ArgumentException("Wartość XML KSeF nie może być pusta.".Translate(), nameof(ksefXml));
        }
        if (dokument == null)
        {
            throw new ArgumentNullException(nameof(dokument));
        }

      
        if (string.IsNullOrWhiteSpace(numerKsef))
        {
            throw new RowException(dokument, "Brak numeru KSeF na dokumencie ewidencji.".Translate());
        }

        string xml = Helpers.RemoveByteOrderMarkUtf8(ksefXml);
        RodzajDokumentuKSeFZapytanieOFa rodzajDokumentu = ((dokument is ZakupEwidencja)
            ? RodzajDokumentuKSeFZapytanieOFa.Zakup
            : RodzajDokumentuKSeFZapytanieOFa.Sprzedaz);

        CoreModule core = CoreModule.GetInstance(dokument.Session);
        KSeFPlik kSeFPlik = new KSeFPlik
        {
            NumerKSeF = numerKsef,
            Kategoria = KategoriaKSeF.Ewidencja,
            Rodzaj = rodzajDokumentu,
            Dokument = (IKomunikatKSeFHost)dokument,
            DataKSeF=data,
            
            
           
           
        };
        core.KSeFPliki.AddRow(kSeFPlik);
        core.ImpExpXml.AddRow(new ImportExportXml
        {
            Xml = xml,
            Plik = numerKsef,
            Parent = kSeFPlik,
            Selektor = SelektorDefXml.KSeF,
            Rodzaj = RodzajOperacji.Import,
            DefinicjaXmlNag = dokument.Session.GetCore().DefsXmlNag.WgNazwa["e-faktura KSeF FA (3)"]
            
     


        }); ; ;
        return kSeFPlik;
    }
}
