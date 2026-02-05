using System;
using System.Collections.Generic;
using Unleash;
using UnleashSolution.Library.Interfaces;

namespace UnleashSolution.Library
{
    public class BizayUnleashContextBuilder : IBizayUnleashContextBuilder
    {
        private readonly IBizayUnleashContextProvider contextProvider;
        private readonly string Environment;

        public BizayUnleashContextBuilder(IBizayUnleashContextProvider contextProvider, string environment)
        {
            this.contextProvider = contextProvider;
            this.Environment = environment;
        }

        public UnleashContext BuildContext()
        {
            return new UnleashContext
            {
                Environment = this.Environment,
                CurrentTime = DateTime.UtcNow,
                Properties = new Dictionary<string, string>
                {
                    { "Region", contextProvider.GetRegion() },
                    { "Market", contextProvider.GetMarket() },
                    { "SellingCountry", contextProvider.GetSellingCountry() }
                }
            };
        }
    }
}
