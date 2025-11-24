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

 static void Main()
    {
        bool flag = true;
        while (flag)
        {
            Console.WriteLine("Main Menu:");
            Console.WriteLine("1.Panel modirat Bimaran");
            Console.WriteLine("2.Panel modirat Doctoran");
            Console.WriteLine("3.Panel modirat Karmandan");
            Console.WriteLine("4.Panel modirat Visitha");
            Console.WriteLine("5.Exite");
            int ch;
            ch = Convert.ToInt32(Console.ReadLine());
            switch (ch)
            {
                case 1:
                    menuPatients();
                    break;
                case 2:
                    menuDoctors();
                    break;
                case 3:
                    menuEmployees();
                    break;
                case 4:
                    menuVisits();
                    break;
                case 5:
                    flag = false;
                    break;
                default:
                    Console.WriteLine("Try again");
                    break;

            }
        }
}
    // -Patients menu -
    static void menuPatients()
    {
        bool flag = true;
        while (flag)
        {
            Console.WriteLine("Panel Bimar:");
            Console.WriteLine("1.Bimaar Jadid");
            Console.WriteLine("2.Jostjo ba Esm");
            Console.WriteLine("3.Jostjo ba id");
            Console.WriteLine("4.Exit");
            int c;
            c = Convert.ToInt32(Console.ReadLine());

            switch (c)
            {
                case 1:
                    addPatient();
                    break;
                case 2:
                    searchPatientName();
                    break;
                case 3:
                    searchPatientId();
                    break;
                case 4:
                    flag = false;
                    break;
            }
        }
    }

//Adding new p in list of p
    static void addPatient()
    {
        Console.Write("Esm: ");
        string n = Console.ReadLine();
        Console.Write("Shomare:");
        int num = 0;
        try
        {
          num = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("invallid number");
        }
        Console.Write("Bimar Id:");
        int id = Convert.ToInt32(Console.ReadLine());
        Console.Write("Lname: ");
        string l = Console.ReadLine();
        patients.Add(new Patient(id, n, l,num ));
    }


    //jost jo bimar esm in p list
    static void searchPatientName()
    {
        bool found = false;
        Console.Write("Esm Bimar: ");
        string n = Console.ReadLine();
        foreach (var p in patients)
            if (p.name == n)
            {
                p.namayeshEtelaat();
                found = true;
            }
        if (!found)
            Console.WriteLine("Not found");

    }

     //jost jo bimar id in p llisty

    static void searchPatientId()
    {
        Console.Write("Id Bimar");
        int id = Convert.ToInt32(Console.ReadLine());
        foreach (var p in patients)
            if (p.Id == id)
            {
                p.namayeshEtelaat();
                return;
            }
        Console.WriteLine("Not found");
    }

 // ===== Doctors =====
    static void menuDoctors()
    {
        bool flag = true;
        while (flag)
        {
            Console.WriteLine("Panel Doctor:");
            Console.WriteLine("1.Doctor Jadid");
            Console.WriteLine("2.Namayesh doctor");
            Console.WriteLine("3.Exit");
            int c;
            c = Convert.ToInt32(Console.ReadLine());

            switch (c)
            {
                case 1:
                    addDoctor();
                    break;
                case 2:
                    showDoctors();
                    break;
                case 3:
                    flag = false;
                    break;
                default:
                    Console.Write("Peyda nashood !");
                    break;

            }
        }
    }


 //new doctor
    static void addDoctor()
    {
        Console.Write("Name: ");
        string n = Console.ReadLine();

        Console.Write("Doctor Id");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("shomare:");
        int num = 0 ;
        try
        {
           num = Convert.ToInt32(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("invallid number");
        }

        Console.Write("Lastname: ");
        string l = Console.ReadLine();

        Console.Write("Spec: ");
        string s = Console.ReadLine();

        doctors.Add(new Doctor(id, n, l,num, s));
    }

   //tedad doctor 
    static void showDoctors()
    {
        if (doctors.Count == 0)
            Console.WriteLine("No doctors");
        else
            foreach (var d in doctors)
                d.namayeshEtelaat();
    }


    static void menuEmployees()
    {
        bool Flag = true;
        while (Flag)
        {
            Console.WriteLine(" panel Karmandan:");
            Console.WriteLine("1.Karmand jadid");
            Console.WriteLine("2.Jstjo ba Esm ");
            Console.WriteLine("3.Jostjo ba id");
            Console.WriteLine("4.Exit");
            int c;
            c = Convert.ToInt32(Console.ReadLine());

            switch (c)
            {
                case 1:
                    addEmployee();
                    break;
                case 2:
                    searchEmployeeName();
                    break;
                case 3:
                    searchEmployeeId();
                    break;
                case 4:
                    Flag = false;
                    break;
                default:
                    Console.Write("Try again . . .");
                    break;
            }
        }
    }



    static void addEmployee()
    {
        Console.Write("Esm: ");
        string n = Console.ReadLine();

        Console.Write("Id:");
        int id = Convert.ToInt32(Console.ReadLine());

     
        Console.Write("shomare:");
        int num = Convert.ToInt32(Console.ReadLine());

        Console.Write("Lastname: ");
        string l = Console.ReadLine();

        Console.Write("salary: ");
        int s = Convert.ToInt32(Console.ReadLine());
        employees.Add(new Employee(id, n, l,num, s));
    }


    static void searchEmployeeName()
    {
        bool found = false;
        Console.Write("Enter name: ");
        string n = Console.ReadLine();

        foreach (var e in employees)
            if (e.name == n)
            {
                e.namayeshEtelaat();
                found = true;
            }
        if (!found)
            Console.WriteLine("Not found");
    }


    static void searchEmployeeId()
    {
        Console.WriteLine("Id Karmand:");
        int id = Convert.ToInt32(Console.ReadLine());
        foreach (var e in employees)
            if (e.Id == id)
            {
                e.namayeshEtelaat();
                return;
            }
        Console.WriteLine("Not found");
    }



    static void menuVisits()
    {
        bool flag = true;
        while (flag)
        {
            Console.WriteLine("Panel Visits: ");
            Console.WriteLine("1.Visit jadid");
            Console.WriteLine("2.delet visit");
            Console.WriteLine("3.namayesh Visits");
            Console.WriteLine("4.Exit");
            int c;
            c = Convert.ToInt32(Console.ReadLine());

            switch (c)
            {
                case 1:
                    addVisit();
                    break;
                case 2:
                    deleteVisit();
                    break;
                case 3:
                    showVisits();
                    break;
                case 4:
                    flag = false;
                    break;
                default:
                    Console.Write("Try again . . .");
                    break;

            }
        }
    }


    static void addVisit()
    {
                                                            //Doctor  ro  ba boimar mach  kardan to list be onvaneh yek set .
        Console.Write("Id Bimar");
        int pid = Convert.ToInt32(Console.ReadLine());
        Console.Write("\" Id doctor");
        int did = Convert.ToInt32(Console.ReadLine());
        Console.Write("Time: ");
        string t = Console.ReadLine();

                                                            //Ba kami estefadeh az mataleb motrfavet  true ,  false  braye etminan vojod doctor bimar .
        Patient p = patients.Find(x => x.Id == pid);
        Doctor d = doctors.Find(x => x.Id == did);

        if (p != null && d != null)
        {
            visits.Add($"Patient {p.name} {p.lastname} with Dr.{d.lastname} at {t}");
            Console.WriteLine("Visit added");
        }
        else Console.WriteLine("Invalid ids!");
    }



    static void deleteVisit()
                                                    //in bakhsh braye in kar niaz be esm ya time dard ! . . .
    {                                                                      
        Console.Write("Enter keyword to delete (part of visit text) time/name:  ");
        string key = Console.ReadLine();
        string v = visits.Find(x => x.Contains(key));
        if (v != null)
        {
            visits.Remove(v);
            Console.WriteLine("Visit deleted . . .");
        }
        else Console.WriteLine("Not found!");
    }


    static void showVisits()
    {
                                            //Ba check kardan tedad azaye list haye marbote be doctor bimar ya visit mishavad fahmid tedad doctor ya visits hara
        if (visits.Count == 0)
            Console.WriteLine("No visits");
        foreach (var v in visits)
            Console.WriteLine(v);
    }

}
