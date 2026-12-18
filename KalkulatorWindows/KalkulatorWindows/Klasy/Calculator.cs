using System;
using System.Collections.Generic;
using System.Globalization;

namespace KalkulatorWindows
{
    public record HistoryItem(string Expression, string Result);

    public class Calculator
    {
        static readonly Dictionary<string, Func<decimal, decimal, decimal>> Operations = new()
        {
            ["+"] = Add,
            ["−"] = Subtract,
            ["×"] = Multiply,
            ["÷"] = Divide,
        };

        public static decimal Add(decimal a, decimal b) => a + b;
        public static decimal Subtract(decimal a, decimal b) => a - b;
        public static decimal Multiply(decimal a, decimal b) => a * b;
        public static decimal Divide(decimal a, decimal b) => a / b;

        decimal? storedValue;
        string? pendingOperator;
        string currentInput = "0";
        bool startNewInput;
        bool replaceInput;

        public event Action<string, string>? Calculated;

        public bool HasError { get; private set; }

        public string DisplayText => currentInput;

        public string ExpressionText
        {
            get
            {
                if (storedValue is null) return "";
                string text = Format(storedValue.Value) + " " + pendingOperator;
                return startNewInput ? text : text + " " + currentInput;
            }
        }

        public string PreviewText
        {
            get
            {
                if (pendingOperator == null || storedValue == null || startNewInput) return "";

                try
                {
                    return "= " + Format(Operations[pendingOperator](storedValue.Value, Parse(currentInput)));
                }
                catch (ArithmeticException)
                {
                    return "";
                }
            }
        }

        public void InputDigit(string digit)
        {
            if (startNewInput || replaceInput || currentInput == "0")
                currentInput = digit;
            else if (currentInput == "-0")
                currentInput = "-" + digit;
            else if (currentInput.Length < 16)
                currentInput += digit;

            startNewInput = false;
            replaceInput = false;
        }

        public void InputDecimalSeparator()
        {
            if (startNewInput || replaceInput)
            {
                currentInput = "0";
                startNewInput = false;
                replaceInput = false;
            }

            if (!currentInput.Contains('.'))
                currentInput += ".";
        }

        public void ToggleSign()
        {
            currentInput = currentInput.StartsWith("-")
                ? currentInput.Substring(1)
                : "-" + currentInput;
        }

        public void Backspace()
        {
            if (startNewInput) return;

            currentInput = currentInput.Length > 1 && !(currentInput.Length == 2 && currentInput[0] == '-')
                ? currentInput[..^1]
                : "0";
        }

        public void InputOperator(string op)
        {
            if (!Operations.ContainsKey(op)) return;

            if (pendingOperator != null && !startNewInput)
                Calculate();

            if (HasError) return;

            storedValue = Parse(currentInput);
            pendingOperator = op;
            startNewInput = true;
        }

        public void Calculate()
        {
            if (pendingOperator == null || storedValue == null) return;

            try
            {
                decimal a = storedValue.Value;
                decimal b = Parse(currentInput);
                string op = pendingOperator;

                decimal result = Operations[op](a, b);
                currentInput = Format(result);
                storedValue = null;
                pendingOperator = null;
                startNewInput = true;

                Calculated?.Invoke($"{Format(a)} {op} {Format(b)} =", currentInput);
            }
            catch (ArithmeticException)
            {
                SetError();
            }
        }

        public void Percent()
        {
            try
            {
                decimal value = Parse(currentInput) / 100;

                if (storedValue != null && (pendingOperator == "+" || pendingOperator == "−"))
                    value *= storedValue.Value;

                currentInput = Format(value);
                startNewInput = false;
                replaceInput = true;
            }
            catch (ArithmeticException)
            {
                SetError();
            }
        }

        public void RestoreValue(string text)
        {
            Clear();
            currentInput = text;
            replaceInput = true;
        }

        public bool TryPaste(string text)
        {
            text = text.Trim().Replace(" ", "").Replace(',', '.');

            if (!decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value))
                return false;

            currentInput = Format(value);
            startNewInput = false;
            replaceInput = true;
            return true;
        }

        public void Clear()
        {
            storedValue = null;
            pendingOperator = null;
            currentInput = "0";
            startNewInput = false;
            replaceInput = false;
            HasError = false;
        }

        void SetError()
        {
            Clear();
            HasError = true;
        }

        static decimal Parse(string text) =>
            decimal.Parse(text, CultureInfo.InvariantCulture);

        static string Format(decimal value) =>
            value.ToString("0.##########", CultureInfo.InvariantCulture);
    }
}