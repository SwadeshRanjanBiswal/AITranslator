using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Common
{
    public static class GetSector
    {
        public static string ClassifySector(string title)
        {
            if (title.IndexOf("bank", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("finance", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Finance";

            if (title.IndexOf("technology", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("IT", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Technology";

            if (title.IndexOf("oil", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("energy", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Energy";

            if (title.IndexOf("pharma", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("healthcare", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("hospital", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Healthcare";

            if (title.IndexOf("auto", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("car", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("vehicle", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Automobile";

            if (title.IndexOf("FMCG", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("consumer goods", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("food", StringComparison.OrdinalIgnoreCase) >= 0)
                return "FMCG";

            if (title.IndexOf("real estate", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("property", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("construction", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Real Estate";

            if (title.IndexOf("telecom", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("communication", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("network", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Telecommunication";

            if (title.IndexOf("metal", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("mining", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("steel", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Metals & Mining";

            if (title.IndexOf("retail", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("ecommerce", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("shopping", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Retail";

            if (title.IndexOf("agriculture", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("farming", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("crop", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Agriculture";

            if (title.IndexOf("infrastructure", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("road", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("bridge", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Infrastructure";

            if (title.IndexOf("media", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("entertainment", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("film", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Media & Entertainment";

            if (title.IndexOf("power", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("electricity", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("renewable", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Power";

            if (title.IndexOf("chemical", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("fertilizer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("paint", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Chemical";

            if (title.IndexOf("textile", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("fabric", StringComparison.OrdinalIgnoreCase) >= 0 ||
                title.IndexOf("clothing", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Textile";

            return "General";
        }
    }
}
