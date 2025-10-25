namespace tests;
using System;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AuthenticationServerTest.models;
using AuthenticationServerTest.Services.Authenticator;
using AuthenticationServerTest.Services.PasswordHashers;
using AuthenticationServerTest.Services.RefreshTokenRepository;
using AuthenticationServerTest.Services.TokenValidators;
using AuthenticationServerTest.Services.UserRepositories;
using Xunit;
using Xunit.Abstractions;



public class AutenticaionTest
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly Authenticator _authenticator;
    private readonly RefreshTokenValidator _tokenValidator;
    private readonly AuthenticationConfig _config;


    private readonly ITestOutputHelper _output;

    public AutenticaionTest(AuthenticationConfig config, ITestOutputHelper output, IUserRepository userRepository, IPasswordHasher passwordHasher, IRefreshTokenRepository refreshTokenRepository, RefreshTokenValidator tokenValidator, Authenticator authenticator)
    {
        _config = config;
        _output = output;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenValidator = tokenValidator;
        _authenticator = authenticator;
    }

    [Fact]
    public void AssertTestsWork()
    {
        Assert.True(true);
    }
    [Fact]
    public async void AssertRegisterCreateAccount()
    {
        _output.WriteLine(System.Text.Json.JsonSerializer.Serialize(_config));

        User user = new User { Email = "radu.cucuta@yahoo.ro", Username = "radu", PasswordHash = _passwordHasher.HashPassword("pass") };
        // Console.WriteLine(user.Email);
        User createdUser = await _userRepository.Create(user);
        Assert.NotNull(createdUser);
    }
    [Fact]
    public async void AssertLogin()
    {

        User user2 = new User { Email = "radu.cucuta@yahoo.ro", Username = "radu", PasswordHash = _passwordHasher.HashPassword("pass") };
        // Console.WriteLine(user.Email);
        User createdUser = await _userRepository.Create(user2);
        User user = await _userRepository.GetByUsername("radu");
        Assert.NotNull(user);

        Assert.True(_passwordHasher.VerifyPassword("pass", user.PasswordHash));
        Assert.NotNull(_authenticator.Authenticate(user));
    }
    [Fact]
    public async void AssertLogout()
    {

        User user2 = new User { Email = "radu.cucuta@yahoo.ro", Username = "radu", PasswordHash = _passwordHasher.HashPassword("pass") };
        // Console.WriteLine(user.Email);
        User createdUser = await _userRepository.Create(user2);
        User user = await _userRepository.GetByUsername("radu");
        Assert.NotNull(user);

        Assert.True(_passwordHasher.VerifyPassword("pass", user.PasswordHash));
        Assert.NotNull(_authenticator.Authenticate(user));

        await _refreshTokenRepository.DeleteByIdUser(user.Id);

    }
}
