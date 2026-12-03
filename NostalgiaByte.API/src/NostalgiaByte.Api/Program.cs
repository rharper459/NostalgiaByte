using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NostalgiaByte.Api.Authorization;
using NostalgiaByte.Api.Exceptions;
using NostalgiaByte.Api.Seeders;
using NostalgiaByte.Api.Services;
using NostalgiaByte.DAL;
using NostalgiaByte.DAL.Data;
using NostalgiaByte.DAO;

var seedOptions = SeedCommandParser.Parse(args);
var builder = WebApplication.CreateBuilder(seedOptions is null ? args : []);

builder.Services.AddControllers();
builder.Services.AddHealthChecks();
builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	options.User.RequireUniqueEmail = true;
	options.Lockout.AllowedForNewUsers = true;
	options.Lockout.MaxFailedAccessAttempts = 5;
	options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
	.AddEntityFrameworkStores<ApplicationDbContext>()
	.AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
	options.Cookie.HttpOnly = true;
	options.Cookie.SameSite = SameSiteMode.Lax;
	options.ExpireTimeSpan = TimeSpan.FromHours(8);
	options.SlidingExpiration = false;
	options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
		? CookieSecurePolicy.SameAsRequest
		: CookieSecurePolicy.Always;
	options.Events.OnRedirectToLogin = context =>
	{
		context.Response.StatusCode = StatusCodes.Status401Unauthorized;
		return Task.CompletedTask;
	};
	options.Events.OnRedirectToAccessDenied = context =>
	{
		context.Response.StatusCode = StatusCodes.Status403Forbidden;
		return Task.CompletedTask;
	};
	options.Events.OnValidatePrincipal = async context =>
	{
		if (context.Principal?.Identity?.IsAuthenticated != true)
			return;

		var userManager = context.HttpContext.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
		var user = await userManager.GetUserAsync(context.Principal);
		var cookieStamp = context.Principal.FindFirstValue(userManager.Options.ClaimsIdentity.SecurityStampClaimType);
		if (user is null || user.IsAccessRevoked ||
			!string.Equals(cookieStamp, await userManager.GetSecurityStampAsync(user), StringComparison.Ordinal))
		{
			context.RejectPrincipal();
			await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
			return;
		}

		var signInManager = context.HttpContext.RequestServices.GetRequiredService<SignInManager<ApplicationUser>>();
		context.ReplacePrincipal(await signInManager.CreateUserPrincipalAsync(user));
	};
});
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddScoped<IdentitySeeder>();
builder.Services.AddScoped<UserSeeder>();
builder.Services.AddScoped<CatalogSeeder>();
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddScoped<IGameConsoleService, GameConsoleService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<IManufacturerLocationService, ManufacturerLocationService>();
builder.Services.AddGameConsoleAuthorization();
builder.Services.AddManufacturerAuthorization();
builder.Services.AddManufacturerLocationAuthorization();
builder.Services.AddCors(options =>
{
	options.AddPolicy("VueClient", policy =>
	{
		policy.WithOrigins("http://localhost:5173")
			.AllowAnyHeader()
			.AllowAnyMethod()
			.AllowCredentials();
	});
});

var app = builder.Build();

if (seedOptions is not null)
{
	if (!app.Environment.IsDevelopment())
		throw new InvalidOperationException("The seed command is only available in Development.");

	using var seedScope = app.Services.CreateScope();
	await seedScope.ServiceProvider.GetRequiredService<DatabaseSeeder>()
		.SeedAsync(seedOptions.Mode, seedOptions.Count);
	return;
}

using (var scope = app.Services.CreateScope())
{
	var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
	dbContext.Database.Migrate();
}

app.UseCors("VueClient");
app.Use(async (context, next) =>
{
	try
	{
		await next();
	}
	catch (DomainValidationException exception)
	{
		context.Response.StatusCode = StatusCodes.Status400BadRequest;
		await context.Response.WriteAsJsonAsync(new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(
			new Dictionary<string, string[]> { [exception.Field] = [exception.Message] })
		{
			Status = StatusCodes.Status400BadRequest,
			Detail = exception.Message
		});
	}
});
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
	if (!HttpMethods.IsGet(context.Request.Method) &&
		!HttpMethods.IsHead(context.Request.Method) &&
		!HttpMethods.IsOptions(context.Request.Method) &&
		!HttpMethods.IsTrace(context.Request.Method))
	{
		var antiforgery = context.RequestServices.GetRequiredService<IAntiforgery>();
		if (!await antiforgery.IsRequestValidAsync(context))
		{
			context.Response.StatusCode = StatusCodes.Status400BadRequest;
			await context.Response.WriteAsync("Invalid or missing antiforgery token.");
			return;
		}
	}

	await next();
});

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
