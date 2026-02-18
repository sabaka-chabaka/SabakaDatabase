namespace SabakaDatabase;

public class DatabaseParameter
{
    public string Key { get; set; }
    public object? Value { get; set; }
    
    public DatabaseParameter(string key, string value)
    {
        Key = key;
        Value = value;
    }
    
    public void ChangeValue(object newValue)
    {
        Value = newValue;
    }
}