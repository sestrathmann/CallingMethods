// See https://aka.ms/new-console-template for more information
//In the Main() program, ask the user what number they want to do the math operations on.


using CallingMethods;

Console.WriteLine("Please enter a number");
try
{
    int number = Convert.ToInt32(Console.ReadLine());

    //Create an object of the class in which we created the methods.
    OtherClass otherClass = new OtherClass();


    //Call each method in turn, passing the user input to the method. Display the result of each method call on the screen.
    int resultOne = otherClass.AddFive(number);
    Console.WriteLine(resultOne);

    int resultTwo = otherClass.DivideByTwo(number);
    Console.WriteLine(resultTwo);

    int resultThree = otherClass.MultiplyByTen(number);
    Console.WriteLine(resultThree);
}//exception handling for format errors
catch(Exception ex)
{
    Console.WriteLine(ex.Message);
}

