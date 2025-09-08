#C# Lessons4:TryParse


This repository contains a simple C# console application that demonstrates various methods for parsing strings into numerical data types. The primary focus is on the difference between `Parse` and `TryParse` methods for robust error handling.

## Project Overview

The application showcases three main scenarios for string-to-number conversion:
1.  **`int.Parse()`**: Basic conversion of a clean integer string. This method throws an exception if the string is not a valid integer.
2.  **`double.Parse()`**: Conversion of a string containing a decimal point. This example uses `NumberFormatInfo` to explicitly define the decimal separator, ensuring correct parsing across different cultural settings.
3.  **`int.TryParse()`**: Safe conversion of user input. This method attempts to parse a string and returns a boolean indicating success or failure, avoiding exceptions for invalid input. It is used here to validate user-provided age.

## Getting Started

### Prerequisites
*   .NET Framework 4.7.2
*   Visual Studio or another compatible C# IDE

### Running the Application
1.  Clone the repository to your local machine:
    ```bash
    git clone https://github.com/NikitaVakarenko/Lessons4_TryParse.git
    ```
2.  Navigate to the repository folder:
    ```bash
    cd Lessons4_TryParse
    ```
3.  Open the solution file `Lessons4_TryParse.sln` in Visual Studio.
4.  Build the solution (Build > Build Solution or `Ctrl+Shift+B`).
5.  Run the project by pressing `F5` or selecting Debug > Start Debugging.

## Code Explanation

The core logic is located in `Program.cs`.

### `int.Parse()`
This part converts a simple string `"1234"` into an integer.

```csharp
string strNumber = "1234";
int a = int.Parse(strNumber); // This will throw an exception if strNumber is not a valid integer
Console.WriteLine(a);
```

### `double.Parse()` with `NumberFormatInfo`
Here, a string `"1.2"` is converted to a double. `NumberFormatInfo` is used to specify that the `.` character should be treated as the decimal separator.

```csharp
string strNumber2 = "1.2";
NumberFormatInfo nfi = new NumberFormatInfo();
nfi.NumberDecimalSeparator = ".";
double b = double.Parse(strNumber2, nfi);
Console.WriteLine(b);
```

### `int.TryParse()` for User Input Validation
This is the recommended way to handle user input that needs to be converted to a number. The application prompts the user for their age. `int.TryParse()` attempts the conversion.
*   If the input is a valid integer, the boolean `TryParse` returns is `true`, and the converted value is stored in the `age` variable. A further check is done to see if the age is 21 or greater.
*   If the input is not a valid integer, `TryParse` returns `false`, and an "Invalid age input" message is displayed without crashing the program.

```csharp
string userAge = Console.ReadLine();
if (int.TryParse(userAge, out int age) && age >= 21)
{
    Console.WriteLine($"User age is {age}");
}
else
{
    Console.WriteLine("Invalid age input");
}
