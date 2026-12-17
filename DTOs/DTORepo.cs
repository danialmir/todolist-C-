namespace DTOs;

using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public record TodoRequestDto (int Id,string Title,bool IsDone,TodoStates State);
public record TodoUpdateDto([Required,StringLength(100,MinimumLength =1)]string Title,bool IsDone);
public record TodoCreateDto([Required,StringLength(100,MinimumLength = 1)]string Title);

public record RegisterDto([Required]string Email , [Required,StringLength(100,MinimumLength = 8)]string password);

public record LoginDto(string Token,DateTime Expiers);

public record ChangePasswordDto(string NewPassword,string OldPassword);
public record TempResetAnyoneDto(string Username,string OldPassword);
public record ResetPasswordDto(string NewPassword);
public record UserInterfaceDto(string Username , string Email);

public enum TodoStates  {
    NotSeen,
    Ongoing,
    Done
}