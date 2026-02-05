using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using Unleash;
using Unleash.ClientFactory;
using UnleashSolution.Library.Interfaces;
using UnleashSolution.Library.Options;

namespace UnleashSolution.Library
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBizayUnleash(
            this IServiceCollection services,
            IBizayUnleashContextProvider contextProvider,
            Action<BizayUnleashOptions> configure)
        {
            var options = new BizayUnleashOptions();

            configure.Invoke(options);

            // Register the Unleash client as singleton
            services.AddSingleton(sp =>
            {
                var settings = new UnleashSettings()
                {
                    AppName = options.AppName,
                    UnleashApi = new Uri(options.ApiUrl),
                    CustomHttpHeaders = new Dictionary<string, string>()
                    {
                            { "Authorization", options.ApiToken }
                    },
                    FetchTogglesInterval = TimeSpan.FromSeconds(options.FetchIntervalSeconds)
                };

                var unleashFactory = new UnleashClientFactory();

                return unleashFactory.CreateClient(settings, synchronousInitialization: options.SynchronousInitialization);
            });

            services.AddScoped(sp => contextProvider);

            services.AddScoped<IBizayUnleashContextBuilder, BizayUnleashContextBuilder>(
                x => new BizayUnleashContextBuilder(x.GetRequiredService<IBizayUnleashContextProvider>(), options.Environment));

            services.AddScoped<IBizayUnleashService, BizayUnleashService>();

            return services;
        }
    }
}