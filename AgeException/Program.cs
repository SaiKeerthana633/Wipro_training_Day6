using System;
class InvalidException : Exception
{
    public InvalidException() : base("Invalid age to apply the job"){ }
    public InvalidException(string message) : base(message) { }
}
class MainProgram
{
    static void ValidateAge(int age)
    {
        if (age < 20)
        {
            throw new InvalidException();
        }
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the age");
        int age = int.Parse(Console.ReadLine());
        // ValidateAge(age);
        try
        {
            ValidateAge(age);
            Console.WriteLine("You are Eligible");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
