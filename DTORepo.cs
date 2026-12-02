
using System.ComponentModel.DataAnnotations;

public record TodoRequestDto (int Id,string Title,bool IsDone);
public record TodoUpdateDto([Required,StringLength(100,MinimumLength =1)]string Title,bool IsDone);
public record TodoCreateDto([Required,StringLength(100,MinimumLength = 1)]string Title);