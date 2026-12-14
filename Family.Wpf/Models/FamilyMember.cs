namespace Family.Wpf.Models;

public record FamilyMember
{
    #region Properties

    public int Id { get; init; }
    public int IdParent { get; init; }
    public string Name { get; init; } = "";
    public string Surname { get; init; } = "";

    public override string ToString() => $"{Name} {Surname}";
    #endregion
}