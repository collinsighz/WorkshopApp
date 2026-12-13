namespace workshops;

public class Registration
{
    public string name;
    public int age;
    public string workshop;
    public bool laptop;

    public Registration(string name,int age,string workshop,bool laptop)
    {
        this.name=name;
        this.age=age;
        this.workshop=workshop;
        this.laptop=laptop;
    }
}