
public class Person
{
    string _name;
    string _address;
    public Person(string name, string address)
    {
        _name = name;
        _address = address;
    }
    public string GetName()
    {
        return $"The name is {_name}";
    }
    public string GetAddress()
    {
        return $"The address is {_address}";
    }
    public void SetAddress(string address)
    {
        _address = address;
    }
    public virtual string ToString()
    {
        return $"{_name} {_address}";
    }
}