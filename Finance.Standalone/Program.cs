using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services
  .AddAuthentication(opts =>
  {
      opts.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
      opts.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
  })
  .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, opts =>
  {
      opts.Cookie.Name = ".finance.auth";
      opts.AccessDeniedPath = "/denied";
      opts.LoginPath = "/signin";

  })
  .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
  {
      options.Authority = "https://localhost:5001";     // your CMS
      options.ClientId = "finance-web";
      options.ClientSecret = "sahan";
      options.ResponseType = "code";

      options.SaveTokens = true;
      options.GetClaimsFromUserInfoEndpoint = true;

      options.Scope.Clear();
      options.Scope.Add("openid");
      options.Scope.Add("profile");
      options.Scope.Add("email");
      options.Scope.Add("roles");

      // Map JSON -> .NET claim types
      options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
      options.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
      options.ClaimActions.MapJsonKey(ClaimTypes.Role, "role");

      options.TokenValidationParameters.NameClaimType = ClaimTypes.Name;
      options.TokenValidationParameters.RoleClaimType = ClaimTypes.Role;

      // Local endpoints must match  CMS app:
      options.CallbackPath = "/signin-oidc";
      options.SignedOutCallbackPath = "/signout-callback-oidc";

      
  });

builder.Services.AddAuthorization(options =>
{
    
    options.AddPolicy("FinanceOfficer", p => p.RequireRole("FinanceOfficer"));
    
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Home -> Dashboard (requires auth)
app.MapGet("/", () => Results.Redirect("/Finance/Dashboard"))
   .RequireAuthorization();

// MVC routes (require auth globally)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Finance}/{action=Dashboard}/{id?}"
).RequireAuthorization();

// Friendly Access Denied page (403)
app.MapGet("/denied", () =>
    Results.Content("<h2>Access denied</h2><p>You don’t have permission for this module.</p>", "text/html")
);

// Logout (ends local & CMS session)
app.MapGet("/logout", async ctx =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    await ctx.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme, new() { RedirectUri = "/" });
});

app.Run();
