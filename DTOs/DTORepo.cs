namespace DTOs;
using System.ComponentModel.DataAnnotations;

public record TodoRequestDto (int Id,string Title,bool IsDone,TodoStates State);
public record TodoUpdateDto([Required,StringLength(100,MinimumLength =1)]string Title,bool IsDone);
public record TodoCreateDto([Required,StringLength(100,MinimumLength = 1)]string Title);

public enum TodoStates  {
    NotSeen,
    Ongoing,
    Done
}