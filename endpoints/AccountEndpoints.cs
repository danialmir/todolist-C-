using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using DTOs;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Endpoints.Accounts;

public static class AccountsEndPoints
{
    static public void MapAccountsEndPoints(this IEndpointRouteBuilder app)
    {
        var accounts =  app.MapGroup("/accounts").RequireAuthorization();

        accounts.MapGet("/me",async (ClaimsPrincipal claims, UserManager<IdentityUser> userManager) =>
        {
            var userId =  claims.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var user = await userManager.FindByIdAsync(userId);

            if (user is null) return Results.NotFound();

            return Results.Ok(new UserInterfaceDto(Email: user.Email, Username: user.UserName));
            
        });
        accounts.MapPost("/change-password",async (ClaimsPrincipal claims,ChangePasswordDto changePasswordDto , UserManager<IdentityUser> userManager) =>
        {
            var userId =  claims.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var user = await userManager.FindByIdAsync(userId);

            if (user is null) return Results.NotFound();

            if (await userManager.CheckPasswordAsync(user , changePasswordDto.OldPassword)) return Results.Unauthorized();

           var result = await userManager.ChangePasswordAsync(user,changePasswordDto.OldPassword , changePasswordDto.NewPassword);
            return result.Succeeded ? Results.NoContent() : Results.BadRequest(result.Errors.Select(e => e.Description));
        });

        accounts.MapPost("/reset-password" , async (ResetPasswordDto resetPasswordDto , ClaimsPrincipal claims , UserManager<IdentityUser> userManager) =>
        {
            var userId =  claims.FindFirstValue(JwtRegisteredClaimNames.Sub);
            var user = await userManager.FindByIdAsync(userId);

            if (user is null) return Results.Unauthorized();

            var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user,resetToken,resetPasswordDto.NewPassword);
            return result.Succeeded ? Results.NoContent(): Results.BadRequest(result.Errors.Select(e => e.Description));
        });

    } 
}