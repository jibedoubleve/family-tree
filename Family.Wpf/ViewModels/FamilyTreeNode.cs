using Family.Wpf.Models;

namespace Family.Wpf.ViewModels;

public class FamilyTreeNode(FamilyMember member)
{
    #region Properties

    public IList<FamilyTreeNode> Children { get; } = [];
    public FamilyMember Member { get; } = member;

    #endregion
}