#nullable disable
using Rocket.API;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace ClearPlugin
{
    public class ClearPluginConfiguration : IRocketPluginConfiguration
    {
        [XmlElement("EnableLogging")]
        public bool EnableLogging { get; set; } = true;

        [XmlArray("ItemsToRemove")]
        [XmlArrayItem("ItemID")]
        public List<ushort> ItemsToRemove { get; set; } = new List<ushort>();

        public void LoadDefaults()
        {
            EnableLogging = true;

            // Сюда вписывайте ID брони, мусора и прочих предметов,
            // которые должны удаляться при выпадении со смерти.
            // Оружие и расходники сюда НЕ вписывать.
            ItemsToRemove = new List<ushort>
            {
                //BackPacks ---
                37472, 37476, 253, 
                //BackPacks ---
                
                //fraction items ---
                20160, 20158, 20644, 20226,
                20180, 20200, 20187, 20232,
                20166, 20211, 20184, 20257, 
                20255, 20645, 20310, 20329,
                20277, 20297, 20280, 20335,
                20263, 20308, 20281, 20213,
                //fraction items ---
                
                // map items----
                37, 38, 39, 40, 41, 42, 61,
                62, 63, 64, 65, 66, 67, 68,
                69, 70, 71, 72, 73, 74, 75,
                // map items ----
                
                //radio --
                49494, 1446,
                //radio --
                
                // Cosmetics --
                20481, 20475, 37550, 37549,
                37547, 20660, 37543, 20436,
                20315, 20216, 20091, 20438,
                20317, 20217, 20093, 20442,
                20321, 20097, 20440, 20319,
                20095
                // Cosmetics --
            };
        }
    }
}