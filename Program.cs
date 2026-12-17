using System.Text;
using DTOs;
using Endpoints.Accounts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<TodoDb>(o => o.UseSqlite("Data Source= todos.db"));
builder.Services.AddIdentityCore<IdentityUser>(Options => {
    Options.User.RequireUniqueEmail = true;
    Options.Password.RequiredLength = 8;
}).AddEntityFrameworkStores<TodoDb>().AddDefaultTokenProviders();


builder.Services.AddSingleton<ITokenService,TokenService>();

var jwt = builder.Configuration.GetSection("Jwt");
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["key"]!));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(Options =>
{
    Options.MapInboundClaims = false;
    Options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = ctx =>
        {
            Console.WriteLine("JWT failed: " + ctx.Exception.Message);  // prints the exact reason
            return Task.CompletedTask;
        }
    };
    Options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt["Issuer"],
        ValidateAudience = true,
        ValidAudience =  jwt["Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateLifetime = true,
        ClockSkew  = TimeSpan.FromSeconds(30)
    };


});

builder.Services.AddAuthorization();

builder.Services.AddScoped<ITodoServices , TodoServices>();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();


var app = builder.Build(); 
app.UseStatusCodePages();
app.UseExceptionHandler();

app.MapPost("/register" , async (RegisterDto registerDto , UserManager<IdentityUser> userManager) =>
{
    var user = new IdentityUser {UserName = registerDto.Email ,  Email = registerDto.Email};
    var result = await userManager.CreateAsync(user , registerDto.password);

    if(!result.Succeeded) return Results.BadRequest(result.Errors.Select(e => e.Description));

    return Results.Ok(new {message = "user created"});
    
});

app.MapPost("/login",async (RegisterDto registerDto , UserManager<IdentityUser> userManager , ITokenService token) =>
{
    var user = await userManager.FindByEmailAsync(registerDto.Email);

    if(user is null || !await userManager.CheckPasswordAsync(user,registerDto.password)) return Results.Unauthorized();
    
    var (accesToken,expiersAt) = token.CreateToken(user);

    return Results.Ok(new LoginDto(accesToken,expiersAt));
});

app.MapAccountsEndPoints();
app.MapTodoEndpoints();


app.Run();
