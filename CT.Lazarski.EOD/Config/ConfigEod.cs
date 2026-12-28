using CT.Lazarski.EOD.Config;
using Soneta.Business;
using Soneta.Business.Db;
using Soneta.Config;
using Soneta.Core;
using System.Linq;

[assembly: Worker(typeof(ConfigEod))]
namespace CT.Lazarski.EOD.Config
{
    public class ConfigEod
    {
        private const string Node1 = "CompTech";
        private const string Node2 = "EOD";

        [Context]
        public Session Session { get; set; }

        public string UrlAPI
        {
            get { return GetValue("UrlAPI", ""); }
            set
            {
                SetValue("UrlAPI", value, AttributeType._string);
            }
        }

        public string Definicja
        {
            get { return GetValue("Definicja", ""); }
            set
            {
                SetValue("Definicja", value, AttributeType._string);
            }
        }

        public string IdFeature
        {
            get { return GetValue("IdFeature", ""); }
            set
            {
                SetValue("IdFeature", value, AttributeType._string);
            }
        }

        public string BarcodeFeature
        {
            get { return GetValue("BarcodeFeature", ""); }
            set
            {
                SetValue("BarcodeFeature", value, AttributeType._string);
            }
        }


        public string ApiKey
        {
            get { return GetValue("ApiKey", ""); }
            set
            {
                SetValue("ApiKey", value, AttributeType._string);
            }
        }

        public string[] GetListDefinicja()
        {
            return Session.GetCore().DefDokumentow.WgTypu[TypDokumentu.ZakupEwidencja].Select(d => d.Symbol).ToArray();
        }

        public string[] GetListIdFeature()
        {
            return Session.GetBusiness().FeatureDefs.ByName.Where(fd => fd.TableName == "DokEwidencja").Select(fd => fd.Name).ToArray();
        }

        public string[] GetListBarcodeFeature()
        {
            return Session.GetBusiness().FeatureDefs.ByName.Where(fd => fd.TableName == "DokEwidencja").Select(fd => fd.Name).ToArray();
        }

        #region CONFIG METHODS
        private void SetValue<T>(string name, T value, AttributeType type, string nodeOne = Node1, string nodeTwo = Node2)
        {
            SetValue(Session, name, value, type, nodeOne, nodeTwo);
        }

        private T GetValue<T>(string name, T def, string nodeOne = Node1, string nodeTwo = Node2)
        {
            return GetValue(Session, name, def, nodeOne, nodeTwo);
        }

        public static void SetValue<T>(Session session, string name, T value, AttributeType type, string nodeOne = Node1, string nodeTwo = Node2)
        {
            using (var t = session.Logout(true))
            {
                var cfgManager = new CfgManager(session);
                var node1 = cfgManager.Root.FindSubNode(nodeOne, false) ?? cfgManager.Root.AddNode(nodeOne, CfgNodeType.Node);
                var node2 = node1.FindSubNode(nodeTwo, false) ?? node1.AddNode(nodeTwo, CfgNodeType.Leaf);

                var attr = node2.FindAttribute(name, false);
                if (attr == null)
                    node2.AddAttribute(name, type, value.ToString());
                else
                    attr.Value = value.ToString();

                t.CommitUI();
            }
        }

        public static T GetValue<T>(Session session, string name, T def, string nodeOne = Node1, string nodeTwo = Node2)
        {
            var cfgManager = new CfgManager(session);

            var node1 = cfgManager.Root.FindSubNode(nodeOne, false);
            if (node1 == null)
                return def;

            var node2 = node1.FindSubNode(nodeTwo, false);

            if (node2 == null)
                return def;

            var attr = node2.FindAttribute(name, false);

            if (attr == null)
                return def;

            if (attr.Value == null)
                return def;

            return (T)attr.Value;
        }

        #endregion
    }
}
