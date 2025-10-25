using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationServerTest.models;
using AuthenticationServerTest.Services.Authenticator;
using AuthenticationServerTest.Services.PasswordHashers;
using AuthenticationServerTest.Services.RefreshTokenRepository;
using AuthenticationServerTest.Services.TokenGenerators;
using AuthenticationServerTest.Services.TokenValidators;
using AuthenticationServerTest.Services.UserRepositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace tests
{
    public class Startup
    {
        public void ConfigureHost(IHostBuilder hostBuilder) => hostBuilder
        .ConfigureHostConfiguration(config =>
            {
                config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            })
        .ConfigureServices((context, services) =>
        {
            services.Configure<AuthenticationConfig>(context.Configuration.GetSection("Authentication"));
            services.AddSingleton<AuthenticationConfig>();

            services.AddSingleton<Authenticator>();
            services.AddSingleton<TokenGenerator>();
            services.AddSingleton<RefreshTokenValidator>();
            services.AddSingleton<IUserRepository, InMemoryUserRepository>();
            services.AddSingleton<IRefreshTokenRepository, InMemoryRefreshTokenRepository>();
            services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        });
    }
}