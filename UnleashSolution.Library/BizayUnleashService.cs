using Unleash;
using UnleashSolution.Library.Interfaces;

namespace UnleashSolution.Library
{
    public class BizayUnleashService : IBizayUnleashService
    {
        private readonly IUnleash unleash;
        private readonly UnleashContext context;

        public BizayUnleashService(IUnleash unleash, IBizayUnleashContextBuilder contextBuilder)
        {
            this.unleash = unleash;
            this.context = contextBuilder.BuildContext();
        }

        public TValue GetValue<TValue>(string configuration) where TValue : class
        {
            var variant = unleash.GetVariant(configuration, context);

            if (variant.Enabled)
            {
                return variant.Payload?.Value as TValue;
            }
            else
            {
                return default;
            }
        }
    }
}
