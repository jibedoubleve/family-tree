using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dapper;
using Family.Wpf.Infra;
using Family.Wpf.Models;

namespace Family.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    #region Fields

    private const string Sql = """
                               with recursive tree (id, name, surname, id_parent) as (
                               
                                   select id, name, surname, id_parent 
                                   from person 
                                   where 
                                        id_parent = id
                                        and id = @id
                                   
                                   union all
                                   
                                   select p.id, p.name, p.surname, p.id_parent
                                   from 
                                       person p
                                       inner join tree t on p.id_parent = t.id
                                   where p.id <> t.id
                               )
                               select
                                id        as Id,
                                name      as Name,
                                surname   as Surname,
                                id_parent as IdParent  
                               from tree;
                               """;

    #endregion

    #region Properties

    [ObservableProperty]
    public partial ObservableCollection<FamilyTreeNode> FamilyMembers { get; set; } = [];

    [ObservableProperty]
    public partial ObservableCollection<FamilyMember> Parents { get; set; } = [];

    [ObservableProperty]
    public partial FamilyMember? SelectedMember { get; set; }

    #endregion

    #region Methods

    private static ObservableCollection<FamilyTreeNode> BuildNodes(List<FamilyMember> members)
    {
        var family = members.ToDictionary(r => r.Id, r => new FamilyTreeNode(r));
        var nodes = new List<FamilyTreeNode>();

        foreach (var node in family.Values)
        {
            if (node.Member.Id == node.Member.IdParent)
            {
                nodes.Add(node);
            }
            else
            {
                family[node.Member.IdParent].Children.Add(node);
            }
        }

        return [.. nodes];
    }

    [RelayCommand]
    private static void OnClosing() => Db.CloseDb();

    [RelayCommand]
    private void OnLoaded()
    {
        Db.CreateFreshDb();
        const string sql = """
                           select
                            id        as Id,
                            name      as Name,
                            surname   as Surname,
                            id_parent as IdParent
                            from person
                            where id_parent = id
                           """;
        var parents = Db.Connection.Query<FamilyMember>(sql).ToList();
        Parents = [.. parents];
    }

    [RelayCommand]
    private void OnSelectParent()
    {
        var members = Db.Connection
                        .Query<FamilyMember>(Sql, new { id = SelectedMember?.Id ?? 0 })
                        .ToList();
        FamilyMembers = BuildNodes(members);
    }

    #endregion
}