using System.Text.Json;

namespace SabakaDatabase;

public class Database
{
    public List<DatabaseMember> Members;

    public Database()
    {
        Members = new();
    }
    
    public void AddMember(DatabaseMember member)
    {
        Members.Add(member);
    }

    public void RemoveMember(DatabaseMember member)
    {
        Members.Remove(member);
    }

    public DatabaseMember? GetMember(string name)
    {
        return Members.Find(member => member.Name == name);
    }

    public void Save(string path)
    {
        var json = JsonSerializer.Serialize(Members);
        File.WriteAllText(path, json);
    }
    
    public void Load(string path)
    {
        var json = File.ReadAllText(path);
        Members.Clear();
        var members = JsonSerializer.Deserialize<List<DatabaseMember>>(json);
        if (members != null) Members = members;
    }
}