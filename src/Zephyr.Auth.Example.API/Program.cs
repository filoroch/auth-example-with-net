using NHibernate;
using NHibernate.Cfg;
using FluentNHibernate.Cfg;
using NHibernate.Tool.hbm2ddl;
using Zephyr.Auth.Example.Application.Users.Services;
using Zephyr.Auth.Example.CrossCuting;
using Zephyr.Auth.Example.CrossCuting.Transaction;
using Zephyr.Auth.Example.Infra.Users.Mappings;
using Zephyr.Auth.Example.Infra.Users.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ISession = NHibernate.ISession;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddSingleton<ISessionFactory>(_ =>
{
    var configuration = new Configuration();

    configuration.DataBaseIntegration(db =>
    {
        db.ConnectionString = builder.Configuration
            .GetConnectionString("DefaultConnection");

        db.Dialect<NHibernate.Extensions.Sqlite.SqliteDialect>();
        db.Driver<NHibernate.Extensions.Sqlite.SqliteDriver>();

        db.LogSqlInConsole = true;
        db.LogFormattedSql = true;
    });

    Fluently.Configure(configuration)
        .Mappings(mappings => mappings.FluentMappings.AddFromAssemblyOf<UsersMap>())
        .BuildConfiguration();

    new SchemaExport(configuration)
        .Create(false, true);

    return configuration.BuildSessionFactory();
});

builder.Services.AddScoped<ISession>(provider =>
{
    var sessionFactory = provider.GetRequiredService<ISessionFactory>();
    return sessionFactory.OpenSession();
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUsersRepository, UsersRepository>();
builder.Services.AddScoped<IUsersAppService, UsersAppService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
