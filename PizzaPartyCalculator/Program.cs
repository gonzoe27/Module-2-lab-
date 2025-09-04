//Declare variable 
int numberOfGuests;
int slicesPerGuest = 3; //Assume that each guest eats 3 slices 
int slicesPerPizza = 8; // Assuming each pizza has 8 slices 

// Prompting the user to enter the number of guests 
Console.Write("Enter the number of guests: ");
//Call the parse function turn the value the user entered into an int 
numberOfGuests = int.Parse(Console.ReadLine());

//Calculate the total nuber of slice needed 
int totalSlicesNeeded = numberOfGuests * slicesPerGuest;

// Calculate the number of pizzas required 
int pizzasNeeded = (int)Math.Ceiling((double)totalSlicesNeeded / slicesPerPizza);

// Display the output to the user 
Console.WriteLine($"For {numberOfGuests} guest(s), you'll need {pizzasNeeded} pizzas.");