using System.Text.RegularExpressions;

internal interface IPerson
{
    string Name { get; set;  }
    int Age { get; set; }
    string GetDescription();
}

public class Student : IPerson
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Group { get; set; }

    public string GetDescription()
    {
        return $"Студент: {Name}, Возраст: {Age}, Группа: {Group}";
    }
}

public class Teacher : IPerson
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string ObjectWork { get; set; }

    public string GetDescription()
    {
        return $"Студент: {Name}, Возраст: {Age}, Кафедра: {ObjectWork}";
    }
}