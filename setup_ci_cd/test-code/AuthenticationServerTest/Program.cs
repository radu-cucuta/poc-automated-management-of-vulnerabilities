using AuthenticationServerTest.Describers;
using AuthenticationServerTest.models;
using AuthenticationServerTest.Services.Authenticator;
using AuthenticationServerTest.Services.PasswordHashers;
using AuthenticationServerTest.Services.RefreshTokenRepository;
using AuthenticationServerTest.Services.TokenGenerators;
using AuthenticationServerTest.Services.TokenValidators;
using AuthenticationServerTest.Services.UserRepositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using System.Xml.XPath;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(builder.Configuration.GetSection("Authentication")));
// Add services to the container.
builder.Services.Configure<AuthenticationConfig>(builder.Configuration.GetSection("Authentication"));
builder.Services.AddControllers();
builder.Services.AddSingleton<AuthenticationConfig>();
builder.Services.AddSingleton<Authenticator>();
builder.Services.AddSingleton<TokenGenerator>();
builder.Services.AddSingleton<RefreshTokenValidator>();
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IRefreshTokenRepository, InMemoryRefreshTokenRepository>();
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

AuthenticationConfig authConfig = builder.Configuration.GetSection("Authentication").Get<AuthenticationConfig>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidIssuer = authConfig.Issuer,

        ValidateAudience = true,
        ValidAudience = authConfig.Audience,

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authConfig.AccessTokenSecret)),

        //default un token este acceptat 5 minute chiar daca e expirat asa ca punem pe zero
        ClockSkew = TimeSpan.Zero
    };
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    //options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    //{
    //    Title = "New Swagger",
    //    Description = "new Desc",
    //    Version = "v1"
    //});

    //add summary models and fields to swagger ui
    var filename = Assembly.GetExecutingAssembly().GetName().Name + ".xml";
    var filepath = Path.Combine(AppContext.BaseDirectory, filename);
    options.IncludeXmlComments(filepath);


    //add enum summary to swagger ui
    var dir = new DirectoryInfo(AppContext.BaseDirectory);

    foreach (var fi in dir.EnumerateFiles("*.xml"))
    {
        var doc = XDocument.Load(fi.FullName);
        options.IncludeXmlComments(() => new XPathDocument(doc.CreateReader()), true);
        options.SchemaFilter<DescribeEnumMembers>(doc);
    }
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

//app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
