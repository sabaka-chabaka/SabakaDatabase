namespace SabakaDatabase;

public class DatabaseMember
{
    public string Name { get; set; }
    public List<DatabaseParameter> Parameters { get; set; } 
    
    public DatabaseMember(string name, List<DatabaseParameter> parameters)
    {
        Name = name;
        Parameters = parameters;
    }
    
    public void RemoveParameter(DatabaseParameter parameter)
    {
        Parameters.Remove(parameter);
    }

    public void AddParameter(DatabaseParameter parameter)
    {
        Parameters.Add(parameter);
    }

    public DatabaseParameter? GetParameter(string name)
    {
        return Parameters.Find(parameter => parameter.Key == name);
    }
}