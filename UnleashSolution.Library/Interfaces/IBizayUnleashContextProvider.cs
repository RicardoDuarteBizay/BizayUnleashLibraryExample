using System;
using System.Collections.Generic;
using System.Text;

namespace UnleashSolution.Library.Interfaces
{
    public interface IBizayUnleashContextProvider
    {
        string GetRegion();
        string GetMarket();
        string GetSellingCountry();
    }
}
