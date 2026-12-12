
using System;
using System.Globalization;
using System.Text;

namespace DifferentialEquationGrapherPrototype;

public class DifferentialEquationParser
{
    private string input;
    private int position;

    private bool useTaylor;
    private int terms;

    private MathFunctions mathFunctions;

    private Node leftSide;
    private Node rightSide;

    public int Order { get; private set; }

    public DifferentialEquationParser(string equation, bool useTaylor, int terms)
    {
        if (string.IsNullOrWhiteSpace(equation))
        {
            throw new ArgumentException("Enter a differential equation.");
        }

        if (terms < 1 || terms > 30)
        {
            throw new ArgumentException("The number of Taylor terms must be between 1 and 30.");
        }

        equation = equation.Replace('−', '-');
        equation = equation.Replace('×', '*');
        equation = equation.Replace('÷', '/');
        equation = equation.Replace('′', '\'');
        equation = equation.Replace('’', '\'');

        StringBuilder cleanedInput = new StringBuilder();

        foreach (char character in equation)
        {
            if (!char.IsWhiteSpace(character))
            {
                cleanedInput.Append(character);
            }
        }

        string cleanedEquation = cleanedInput.ToString();

        int equalsPosition = cleanedEquation.IndexOf('=');

        if (equalsPosition < 0)
        {
            throw new ArgumentException("A differential equation must contain an equals sign.");
        }

        if (cleanedEquation.IndexOf('=', equalsPosition + 1) >= 0)
        {
            throw new ArgumentException("Only one equals sign is allowed.");
        }

        string leftExpression = cleanedEquation.Substring(0, equalsPosition);
        string rightExpression = cleanedEquation.Substring(equalsPosition + 1);

        this.useTaylor = useTaylor;
        this.terms = terms;

        mathFunctions = new MathFunctions();

        // Parse the left-hand side
        input = leftExpression;
        position = 0;

        leftSide = ParseExpression();

        if (position != input.Length)
        {
            throw new ArgumentException("There is an error on the left side of the equation.");
        }

        // Parse the right-hand side
        input = rightExpression;
        position = 0;

        rightSide = ParseExpression();

        if (position != input.Length)
        {
            throw new ArgumentException("There is an error on the right side of the equation.");
        }

        // Determine the highest derivative order
        Order = Math.Max(
            leftSide.GetHighestDerivativeOrder(),
            rightSide.GetHighestDerivativeOrder()
        );

        if (Order < 1)
        {
            throw new ArgumentException("The equation must contain at least one derivative.");
        }
    }


    // Calculates the highest derivative using the rearranged equation
    public double EvaluateHighestDerivative(double x, double[] values)
    {
        if (values == null || values.Length != Order)
        {
            throw new ArgumentException("The number of initial values must match the order of the equation.");
        }

        if (double.IsNaN(x) || double.IsInfinity(x))
        {
            throw new ArgumentException("Invalid x value.");
        }

        // Evaluate both sides as linear expressions
        AffineValue left = leftSide.EvaluateAsAffine(
            x, values, Order, mathFunctions, useTaylor, terms
        );

        AffineValue right = rightSide.EvaluateAsAffine(
            x, values, Order, mathFunctions, useTaylor, terms
        );

        // Rearrange into A*y^(n) + B = 0
        double coefficient = left.Coefficient - right.Coefficient;
        double constant = left.Constant - right.Constant;

        if (double.IsNaN(coefficient) || double.IsInfinity(coefficient) ||
            double.IsNaN(constant) || double.IsInfinity(constant))
        {
            throw new ArithmeticException("The equation produced an invalid value.");
        }

        if (coefficient == 0)
        {
            throw new ArgumentException(
                "The highest derivative cannot be isolated at this x value."
            );
        }

        // Isolate the highest derivative
        double answer = -constant / coefficient;

        if (double.IsNaN(answer) || double.IsInfinity(answer))
        {
            throw new ArithmeticException("The highest derivative produced an invalid result.");
        }

        return answer;
    }


    // Parses addition and subtraction
    private Node ParseExpression()
    {
        Node answer = ParseTerm();

        while (position < input.Length)
        {
            if (Match('+'))
            {
                answer = new Node(NodeType.Add, answer, ParseTerm());
            }
            else if (Match('-'))
            {
                answer = new Node(NodeType.Subtract, answer, ParseTerm());
            }
            else
            {
                break;
            }
        }

        return answer;
    }


    // Parses multiplication, division and implicit multiplication
    private Node ParseTerm()
    {
        Node answer = ParseUnary();

        while (position < input.Length)
        {
            if (Match('*'))
            {
                answer = new Node(NodeType.Multiply, answer, ParseUnary());
            }
            else if (Match('/'))
            {
                answer = new Node(NodeType.Divide, answer, ParseUnary());
            }
            else if (CanStartImplicitMultiplication())
            {
                answer = new Node(NodeType.Multiply, answer, ParseUnary());
            }
            else
            {
                break;
            }
        }

        return answer;
    }


    // Parses positive and negative signs
    private Node ParseUnary()
    {
        if (Match('+'))
        {
            return ParseUnary();
        }

        if (Match('-'))
        {
            return new Node(NodeType.Negate, ParseUnary());
        }

        return ParsePower();
    }


    // Parses powers
    private Node ParsePower()
    {
        Node answer = ParsePrimary();

        if (Match('^'))
        {
            answer = new Node(NodeType.Power, answer, ParseUnary());
        }

        return answer;
    }


    // Parses numbers, variables, derivatives and brackets
    private Node ParsePrimary()
    {
        if (position >= input.Length)
        {
            throw new ArgumentException("A value was expected.");
        }

        char current = input[position];

        if (current == '(')
        {
            position++;

            Node answer = ParseExpression();

            Require(')');

            return answer;
        }

        if (char.IsDigit(current) || current == '.')
        {
            return ParseNumber();
        }

        if (current == 'x')
        {
            position++;

            return new Node(NodeType.X);
        }

        if (current == 'y')
        {
            position++;

            // Count the number of prime symbols
            int derivativeOrder = 0;

            while (Match('\''))
            {
                derivativeOrder++;
            }

            return new Node(NodeType.Derivative, derivativeOrder: derivativeOrder);
        }

        if (char.IsLetter(current))
        {
            return ParseName();
        }

        throw new ArgumentException("An invalid character was found: " + current);
    }


    // Parses numerical values
    private Node ParseNumber()
    {
        int start = position;
        bool hasDigit = false;

        while (position < input.Length && char.IsDigit(input[position]))
        {
            hasDigit = true;
            position++;
        }

        if (position < input.Length && input[position] == '.')
        {
            position++;

            while (position < input.Length && char.IsDigit(input[position]))
            {
                hasDigit = true;
                position++;
            }
        }

        if (!hasDigit)
        {
            throw new ArgumentException("Invalid number.");
        }

        if (position < input.Length &&
            (input[position] == 'e' || input[position] == 'E'))
        {
            int exponentPosition = position + 1;

            if (exponentPosition < input.Length &&
                (input[exponentPosition] == '+' || input[exponentPosition] == '-'))
            {
                exponentPosition++;
            }

            if (exponentPosition < input.Length &&
                char.IsDigit(input[exponentPosition]))
            {
                position = exponentPosition + 1;

                while (position < input.Length &&
                       char.IsDigit(input[position]))
                {
                    position++;
                }
            }
        }

        string numberText = input.Substring(start, position - start);

        double number;

        if (!double.TryParse(numberText, NumberStyles.Float,
            CultureInfo.InvariantCulture, out number))
        {
            throw new ArgumentException("Invalid number.");
        }

        return new Node(NodeType.Number, number: number);
    }


    // Parses mathematical function names
    private Node ParseName()
    {
        int start = position;

        while (position < input.Length && char.IsLetter(input[position]))
        {
            position++;
        }

        string name = input.Substring(start, position - start);

        if (name == "e")
        {
            return new Node(NodeType.Number, number: Math.E);
        }

        if (name == "pi")
        {
            return new Node(NodeType.Number, number: Math.PI);
        }

        if (!IsFunction(name))
        {
            throw new ArgumentException("Unknown function: " + name);
        }

        Require('(');

        Node value = ParseExpression();

        Require(')');

        return new Node(NodeType.Function, value, functionName: name);
    }


    private bool IsFunction(string name)
    {
        if (name == "sin") return true;
        else if (name == "cos") return true;
        else if (name == "tan") return true;
        else if (name == "asin") return true;
        else if (name == "acos") return true;
        else if (name == "atan") return true;
        else if (name == "sqrt") return true;
        else if (name == "abs") return true;
        else if (name == "ln") return true;
        else if (name == "log") return true;
        else if (name == "exp") return true;

        return false;
    }


    // Checks whether implicit multiplication is possible
    private bool CanStartImplicitMultiplication()
    {
        if (position >= input.Length)
        {
            return false;
        }

        char current = input[position];

        if (current == '(' || current == 'x' ||
            current == 'y' || char.IsLetter(current))
        {
            return true;
        }

        return false;
    }


    private bool Match(char wanted)
    {
        if (position < input.Length && input[position] == wanted)
        {
            position++;
            return true;
        }

        return false;
    }


    private void Require(char wanted)
    {
        if (!Match(wanted))
        {
            throw new ArgumentException("Missing bracket or invalid expression.");
        }
    }


    // Types of mathematical expressions
    private enum NodeType
    {
        Number,
        X,
        Derivative,
        Add,
        Subtract,
        Multiply,
        Divide,
        Power,
        Negate,
        Function
    }


    // Represents a linear expression A*y^(n) + B
    private struct AffineValue
    {
        public double Coefficient { get; }
        public double Constant { get; }
        public bool ContainsHighestDerivative { get; }

        public AffineValue(double coefficient, double constant, bool contains)
        {
            Coefficient = coefficient;
            Constant = constant;
            ContainsHighestDerivative = contains;
        }
    }


    // Represents individual parts of the parsed expression
    private sealed class Node
    {
        private NodeType Type;

        private Node Left;
        private Node Right;

        private double Number;
        private int DerivativeOrder;
        private string FunctionName;

        public Node(
            NodeType type,
            Node left = null,
            Node right = null,
            double number = 0,
            int derivativeOrder = 0,
            string functionName = null)
        {
            Type = type;
            Left = left;
            Right = right;
            Number = number;
            DerivativeOrder = derivativeOrder;
            FunctionName = functionName;
        }


        // Finds the highest derivative in the expression
        public int GetHighestDerivativeOrder()
        {
            int highest = -1;

            if (Type == NodeType.Derivative)
            {
                highest = DerivativeOrder;
            }

            if (Left != null)
            {
                highest = Math.Max(highest, Left.GetHighestDerivativeOrder());
            }

            if (Right != null)
            {
                highest = Math.Max(highest, Right.GetHighestDerivativeOrder());
            }

            return highest;
        }


        // Evaluates an expression in the form A*y^(n) + B
        public AffineValue EvaluateAsAffine(
            double x,
            double[] values,
            int highestOrder,
            MathFunctions mathFunctions,
            bool useTaylor,
            int terms)
        {
            switch (Type)
            {
                case NodeType.Number:
                    return new AffineValue(0, Number, false);


                case NodeType.X:
                    return new AffineValue(0, x, false);


                case NodeType.Derivative:

                    if (DerivativeOrder == highestOrder)
                    {
                        return new AffineValue(1, 0, true);
                    }

                    if (DerivativeOrder > highestOrder ||
                        DerivativeOrder >= values.Length)
                    {
                        throw new ArgumentException("Invalid derivative order.");
                    }

                    return new AffineValue(0, values[DerivativeOrder], false);


                case NodeType.Negate:

                    AffineValue negative = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    return new AffineValue(
                        -negative.Coefficient,
                        -negative.Constant,
                        negative.ContainsHighestDerivative
                    );


                case NodeType.Add:

                    AffineValue addLeft = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    AffineValue addRight = Right.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    return new AffineValue(
                        addLeft.Coefficient + addRight.Coefficient,
                        addLeft.Constant + addRight.Constant,
                        addLeft.ContainsHighestDerivative || addRight.ContainsHighestDerivative
                    );


                case NodeType.Subtract:

                    AffineValue subLeft = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    AffineValue subRight = Right.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    return new AffineValue(
                        subLeft.Coefficient - subRight.Coefficient,
                        subLeft.Constant - subRight.Constant,
                        subLeft.ContainsHighestDerivative || subRight.ContainsHighestDerivative
                    );


                case NodeType.Multiply:

                    AffineValue multLeft = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    AffineValue multRight = Right.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    if (multLeft.ContainsHighestDerivative &&
                        multRight.ContainsHighestDerivative)
                    {
                        throw new ArgumentException(
                            "The highest derivative appears nonlinearly."
                        );
                    }

                    if (multLeft.ContainsHighestDerivative)
                    {
                        return new AffineValue(
                            multLeft.Coefficient * multRight.Constant,
                            multLeft.Constant * multRight.Constant,
                            true
                        );
                    }

                    if (multRight.ContainsHighestDerivative)
                    {
                        return new AffineValue(
                            multRight.Coefficient * multLeft.Constant,
                            multRight.Constant * multLeft.Constant,
                            true
                        );
                    }

                    return new AffineValue(
                        0,
                        multLeft.Constant * multRight.Constant,
                        false
                    );


                case NodeType.Divide:

                    AffineValue divLeft = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    AffineValue divRight = Right.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    if (divRight.ContainsHighestDerivative)
                    {
                        throw new ArgumentException(
                            "The highest derivative cannot appear in the denominator."
                        );
                    }

                    if (divRight.Constant == 0)
                    {
                        throw new DivideByZeroException("Division by zero.");
                    }

                    return new AffineValue(
                        divLeft.Coefficient / divRight.Constant,
                        divLeft.Constant / divRight.Constant,
                        divLeft.ContainsHighestDerivative
                    );


                case NodeType.Power:

                    AffineValue powerLeft = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    AffineValue powerRight = Right.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    if (powerLeft.ContainsHighestDerivative ||
                        powerRight.ContainsHighestDerivative)
                    {
                        // Allow the special case y^(n) to the power of 1
                        if (powerLeft.ContainsHighestDerivative &&
                            !powerRight.ContainsHighestDerivative &&
                            Right.Type == NodeType.Number &&
                            Right.Number == 1)
                        {
                            return powerLeft;
                        }

                        throw new ArgumentException(
                            "The highest derivative cannot appear in a power."
                        );
                    }

                    return new AffineValue(
                        0,
                        mathFunctions.Power(powerLeft.Constant, powerRight.Constant),
                        false
                    );


                case NodeType.Function:

                    AffineValue functionValue = Left.EvaluateAsAffine(
                        x, values, highestOrder, mathFunctions, useTaylor, terms
                    );

                    if (functionValue.ContainsHighestDerivative)
                    {
                        throw new ArgumentException(
                            "The highest derivative cannot appear inside a function."
                        );
                    }

                    return new AffineValue(
                        0,
                        mathFunctions.Apply(
                            FunctionName,
                            functionValue.Constant,
                            useTaylor,
                            terms
                        ),
                        false
                    );
            }

            throw new ArgumentException("Invalid expression.");
        }
    }
}
