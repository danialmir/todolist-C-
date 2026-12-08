using DTOs;

public class Todo
{
    public int Id {get;set;}
    public string Title {get;set;} ="";
    public bool Isdone {get;set;} = false;

    public TodoStates States {get; set;}= TodoStates.NotSeen;
}