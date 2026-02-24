Console.Title = "ICE TASK 1";
Console.WriteLine("=== ICE TASK 1 ===\n");

// Ask for full name
Console.Write("Enter student's full name: ");
var fullName = Console.ReadLine();

// Capitalize first name and surname
var nameParts = fullName.Split(' ');

for (var i = 0; i < nameParts.Length; i++)
{
    nameParts[i] = char.ToUpper(nameParts[i][0]) +
                   nameParts[i].Substring(1).ToLower();
}

var formattedName = string.Join(" ", nameParts);

// Ask for test scores
Console.Write("Enter first test score: ");
var score1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter second test score: ");
var score2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter third test score: ");
var score3 = Convert.ToDouble(Console.ReadLine());

// Calculate average
var average = (score1 + score2 + score3) / 3;

// Determine grade
var grade = average switch
{
    >= 90 => "A",
    >= 80 => "B",
    >= 70 => "C",
    >= 60 => "D",
    _ => "F"
};

// Display results
Console.WriteLine("\n--- Results ---");
Console.WriteLine($"Student Name: {formattedName}");
Console.WriteLine($"Score 1: {score1}%");
Console.WriteLine($"Score 2: {score2}%");
Console.WriteLine($"Score 3: {score3}%");
Console.WriteLine($"Average: {average:F2}%");
Console.WriteLine($"Grade: {grade}");