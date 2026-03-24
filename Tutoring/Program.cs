using System.Xml.Linq;
using System;
using System.ComponentModel.DataAnnotations;

namespace Tutoring
{
    public class StringManipulation
    {
        public static void Main(string[] args)
        {

             //LEARNING UNIT 1
             // String manipulation

             string name = "Natalie";
             string surname = "Tsaku";

             // Concatenation
             Console.WriteLine("The fullname is " + name + " " + surname);
             
             Console.WriteLine("The fullname is {0} {1}", "Natalie", "Tsaku"); //the {0} and {1} are placeholders for the variables name and surname respectively

             //Interpolation
             Console.WriteLine($"The fullname is {name} {surname}");

             //Length
             int length = name.Length; //NB spaces aslo count as characters
             Console.WriteLine($"The length of the name is {length}");

             //Substring
             //Substring(Starting Index where 0 represents the first character, Length)
             //(Where do i put my finger down, how many characters do i want to extract)
             Console.WriteLine($"The first three letters of the name are {name.Substring(1, 6)}"); //the 1st parameter is the starting index and the 2nd parameter is the number of characters to extract

             //Splitting
             Console.WriteLine($"The name and surname are {name} {surname}");

             //Comparing strings
             Console.WriteLine(name.Equals(surname)); //returns false because name and surname are different

             //Replacing parts of a string
             string newName = name.Replace("a", "e");//replaces all occurrences of "a" with "e"
             Console.WriteLine($"The new name is {newName}");

             //Convert to upper or lower case
             Console.WriteLine(name.ToUpper());
             Console.WriteLine(name.ToLower());

             //Convert to String
             int age = 25;
             string ageString = age.ToString();
             Console.WriteLine($"The age as a string is {ageString}");


             //Getting USer Input
             //You use WriteLine to prompt the user for input 
             Console.WriteLine("Please enter your name:");
             // and ReadLine to read the input from the console. NB input is returned as a string so convert if need be
             string userName = Console.ReadLine();

             //CONVERSIONS
             Console.WriteLine("Please enter your age:");
             string input = Console.ReadLine();
             int ages = Convert.ToInt32(input);

             //implicitly typed variables
             //looks at the value after = and "figures out" the type for you.
             var city = "Pretoria";

             //Nullable Types: Allows Values to hold null to prevent a crash when a value isnt assigned


             int? year = null;
             if (year.HasValue)
             {
                 Console.WriteLine($"Nkumbu was born in {year.Value}");
             }
             else
             {
                 Console.WriteLine("N/A");
             }
            

            //This is called Instantiation: it is like an example of something, so in this case it is like saying give me an example of a student, and then we can fill in the details of that student.
            var student = new Student(); 
            student.FirstName = "Nkumbu";
            student.LastName = "Kalyepe";
            student.StudentId = 1;

            /*Or you can write it as:
            var student = new { FirstName = "Nkumbu", LastName = "Kalyepe", StudentId = 1 };*/
            Console.WriteLine($"Student Details: {student.FirstName} {student.LastName}, Student ID: {student.StudentId}");


        }


        public class Exercises
        {
            //Exercises:
            //1. Prompt a user for their fullname as input and outputs the first name, last name, and the total number of characters in the full name 
            //2. Create a program that takes a sentence as input and outputs the number of words in the sentence.
            //3. Prompt a user for their name and surname and then output the initials of the user (e.g. Nkumbu Kalyepe -> NK)
            //4. Ask a user to enter their name and then convert that name to uppercase and lowercase and display the results.
            //5. Using implicitly typed variables, calculate the area of a rectangle given its length and width as input from the user.
        }







        //LEARNING UNIT 2
        /*Access Modifiers include: public, private, protected, internal, protected internal, and private protected.
        They control the accessibility of classes, methods, and other members in C#.
        public -> accessible from anywhere
        private -> accessible only within the class
        protected -> accessible within the class and its derived classes
        internal -> accessible within the same assembly

        namespace: is a way to organize code and prevent naming conflicts.
        assembly: is the file that contains the code (e.g. .dll or .exe) 
        value types: is a classification of data 
        reference types: 
        */

        //using Automatic properties to solve a programming problem
        public class Student
        {
            //Declaring properties using automatic properties
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public int StudentId { get; set; }

        }

        public class Exercise
        {

            //1. Create a class called Car with properties for "Make", "Model", and "Year". Then, create an instance of the Car class and set the properties to represent a specific car and display the output

        }



    }

}






























/*//Answers to exercises for Learning Unit 1:
//Question 1
Console.WriteLine("Enter your fullname: ");
string fullname = Console.ReadLine();

int nameLength = fullname.IndexOf(" ");
string firstName = fullname.Substring(0, nameLength);
string lastName = fullname.Substring(nameLength + 1);

Console.WriteLine($"First Name: {firstName}");
Console.WriteLine($"Last Name: {lastName}");
Console.WriteLine($"Total Characters: {fullname.Length}\n");


//Question 2
Console.WriteLine("Enter a sentence: ");
string sentence = Console.ReadLine();

string[] words = sentence.Split(' ');
Console.WriteLine($"Number of words: {words.Length}\n");

//Question 3
Console.WriteLine("Enter your Name: ");
string Name = Console.ReadLine();
Console.WriteLine("Enter your surname");
string surname = Console.ReadLine();
Console.WriteLine(Name.Substring(0, 1) + surname.Substring(0, 1) + "\n");

//Question 4
Console.WriteLine(Name.ToUpper());
Console.WriteLine(Name.ToLower() + "\n");

//Question 5
Console.WriteLine("Enter the length of the rectangle: ");
var length = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter the width of the rectangle: ");
var width = Convert.ToInt32(Console.ReadLine());
var area = length * width;
Console.WriteLine("The area of the rectangle is: " + area);*/


/*Answers for Learning Unit 2 Exercise:
 Question 1
  public class Car
  {
     public string Make { get; set; }
     public string Model { get; set; }
     public int Year { get; set; }
  }
   var cars = new Car();
   cars.Make = "Toyota";
   cars.Model = "Corolla";
   cars.Year = 2020;

   Console.WriteLine($"Car Details: {cars.Make} {cars.Model}, Year: {cars.Year}");

 */

