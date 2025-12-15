using Microsoft.AspNetCore.Components;

namespace YourAppName.Pages
{
    public partial class Calculator : ComponentBase
    {
        // Variables bound to input fields
        private double Number1 { get; set; }
        private double Number2 { get; set; }

        // Result variable
        private string Result { get; set; } = string.Empty;

        // Button event handlers
        private void Add() => Result = (Number1 + Number2).ToString();
        private void Subtract() => Result = (Number1 - Number2).ToString();
        private void Multiply() => Result = (Number1 * Number2).ToString();
        private void Divide()
        {
            if (Number2 != 0)
                Result = (Number1 / Number2).ToString();
            else
                Result = "Cannot divide by zero!";
        }
    }
}
