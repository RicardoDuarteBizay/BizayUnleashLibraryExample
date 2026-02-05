using UnleashSolution.Library.Interfaces;

namespace UnleashSolution.NetApi
{
    public class BizayUnleashContextProvider : IBizayUnleashContextProvider
    {
        public string GetMarket()
        {
            return "PT";
        }

        public string GetRegion()
        {
            return "EU";
        }

        public string GetSellingCountry()
        {
            return "PT";
        }
    }
}
