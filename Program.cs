using System.ComponentModel;
using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;


abstract class Person
{
    private int id;
    public string name;
    public string lastname;
    private int  number ;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public int Number
    {
        get {return number; }
        set {number = value; }
    }

    public Person(int id, string nam, string lname,int Num)
    {
        Id = id;
        name = nam;
        lastname = lname;
        Number = Num;
    }

    public abstract void namayeshEtelaat();
}


class Patient : Person
{
    public Patient(int id, string name, string lastname, int Num) : base(id, name, lastname, Num) { }

    public override void namayeshEtelaat()
    {
        Console.WriteLine($"Patient: {Id} \n{name} \n{lastname}\n {Number}");
    }
}
