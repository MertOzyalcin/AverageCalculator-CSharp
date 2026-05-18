# Dynamic Average Calculator
![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)

A secure C# console application that safely collects multiple numbers from the user...

## ✨ Features

*   **Dynamic Range Definition:** Users can dynamically define exactly how many numbers they want to include in the average calculation process.
*   **Robust Input Validation:** Utilizes `int.TryParse` to ensure the application never crashes due to format exceptions when a user inputs invalid characters (e.g., letters or symbols).
*   **Intelligent Loop Correction:** If an invalid input is entered during the number collection phase, the application intelligently catches the error, alerts the user, and repeats the current prompt without breaking the loop or skipping a step.
*   **Safe Execution:** Prevents `DivideByZeroException` and `NaN` (Not a Number) logical errors by validating that the initial count of numbers is strictly greater than zero.
*   **Precise Floating-Point Calculation:** Ensures accurate mathematical results by casting integers to floats during the final calculation, displaying the output neatly formatted to two decimal places (e.g., `14.50`).

## Image From Terminal
<img width="534" height="179" alt="image" src="https://github.com/user-attachments/assets/5a7a3cbe-d83e-43e4-8820-66817d2f3394" />
