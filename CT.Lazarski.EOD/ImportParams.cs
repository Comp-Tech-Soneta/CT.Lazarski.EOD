using Soneta.Business;
using Soneta.Types;
using System;

namespace CT.Lazarski.EOD
{
    public partial class ImportEod
    {
        public class ImportParams : ContextBase
        {
            public ImportParams(Context context) : base(context)
            {
                LogiKatalog = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            }
            [Required]
            FromTo okres=Date.Today.ToYearMonth();
            public FromTo Okres 
                { get { return okres; } set { okres = value; } }

            [Caption("(NIE USTAWIAJ) Opcjonalny katalog dla logów")]
            public string LogiKatalog { get; set; }
        }
    }
}
