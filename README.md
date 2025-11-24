## 🏥 Hospital Management System (C# Console Application)

### A simple console-based hospital management system written in C#, demonstrating the use of OOP concepts such as inheritance, abstraction, and polymorphism.
The program allows you to manage:

- Patients

- Doctors

- Employees

V- isits/Appointments

This project is beginner-friendly and great for practicing Object-Oriented Programming.



## 📌 Features
## 👤 Person Management (Base Class)

- Abstract class Person contains shared properties:

  - Id

  - name

  - lastname

  - Number (Phone number)

- Abstract method namayeshEtelaat() implemented by subclasses.

## 🧑‍⚕️ Patient Panel

- Add new patients

- Search patients by name

- Search patients by ID

## 🩺 Doctor Panel

- Add doctors (with specialization)

- Display all registered doctors
  
## 🧑‍💼 Employee Panel

- Add employees

- Search employees by name

- Search employees by ID

## 📅 Visit/Appointment Panel

- Add a new visit by matching patient ID and doctor ID

- Delete a visit using any keyword (time, name, etc.)

- Display all visits

## 🧱 Project Structure

Person (abstract)<br>
 ├── Patient <br>
 ├── Doctor <br>
 └── Employee

Program.cs
 - Patient Management Menu
 - Doctor Management Menu
 - Employee Management Menu
 - Visit Management Menu


## 📂 Classes Overview
`Person` (abstract)
```csharp
abstract class Person
{
    public int Id { get; set; }
    public string name;
    public string lastname;
    public int Number { get; set; }

    public Person(int id, string nam, string lname, int Num) { ... }

    public abstract void namayeshEtelaat();
}
```

### `Patient`

Implements the abstract method and stores basic patient info.

`Doctor`

Extends Person with extra field:

- spec = specialization

### `Employee`

Extends Person with extra field:

- salary

## ▶️ How to Run
1.Clone the repository:
```bash
git clone https://github.com/your-username/your-repo-name.git
```
2.Open the project in Visual Studio or any C# IDE.

3.Run the program:
```bash
dotnet run
```
4.Use the interactive console menu to manage hospital data.

## 📷 Sample Console Menu

```mathematica
Main Menu:
1. Panel modirat Bimaran
2. Panel modirat Doctoran
3. Panel modirat Karmandan
4. Panel modirat Visitha
5. Exit
```
## 💡 Concepts Demonstrated

- Inheritance

- Abstraction

- Polymorphism

- Encapsulation (with properties and private fields)

- Working with lists

- Basic console input/output

- Menu-based program design

## 🚀 Future Improvements

- You can upgrade this project by adding features such as:

- File/database storage for persistence

- Editing or updating records

- Improved validation

- Better UI (WINFORM or WPF)

- Using LINQ for search operations

### 📜 License

This project is open-source and free to use.
