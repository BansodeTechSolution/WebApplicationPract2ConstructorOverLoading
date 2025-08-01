namespace WebApplicationPract2ConstructorOverLoading
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }

        // Default constructor
        public Student()
        {
            Name = "Unknown";
            Age = 0;
        }

        // Parameterized constructor Constructor with Name only 
        public Student(string name)
        {
            Name = name;
            Age = 0;
        }

        // Overloaded constructor with only name and age
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string GetInfo()
        {
            return$"Name: {Name}, Age: {Age}";
        }
    }
}