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


class Doctor : Person
{
    public string spec;

    public Doctor(int id, string name, string lastname, int Num, string SP) : base(id, name, lastname, Num)
    {
        spec = SP;
    }
    public override void namayeshEtelaat()
    {
        Console.WriteLine($"Doctor: {Id}/n{name}/n{lastname}\n{Number}\nSpec:{spec}");
    }
}


class Employee : Person
{
    public int salary;

    public Employee(int id, string name, string lastname, int Num, int Salary) : base(id, name, lastname,Num)
    {
       salary = Salary;
    }

    public override void namayeshEtelaat()
    {
        Console.WriteLine($"Employee: {Id}\n{name}\n{lastname}\n{Number}Salary:{salary}");
    }
}



class Program
{
    
    static List<Patient> patients = new List<Patient>();
    static List<Doctor> doctors = new List<Doctor>();
    static List<Employee> employees = new List<Employee>();
    static List<string> visits = new List<string>();




}
