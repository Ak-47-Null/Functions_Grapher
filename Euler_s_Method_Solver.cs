using System;
using System.Collections.Generic;
using System.Text;

namespace DifferentialEquationGrapherPrototype;

public sealed class EulerSolver
{
    private const int MaximumSteps = 250000;

    // Solves in either the forward or backward direction.
    public List<(double X, double Y)> Solve(
        Func<double, double, double> derivative,
        double x0,
        double y0,
        double xEnd,
        double stepSize)
    {
        ArgumentNullException.ThrowIfNull(derivative);

        if (!double.IsFinite(x0) || !double.IsFinite(y0) || !double.IsFinite(xEnd))
            throw new ArgumentException("Initial values must be finite.");

        if (!double.IsFinite(stepSize) || stepSize <= 0)
            throw new ArgumentException("Step size must be positive.");

        var points = new List<(double X, double Y)>
        {
            (x0, y0)
        };

        // Automatically determine direction.
        double direction = Math.Sign(xEnd - x0);

        double x = x0;
        double y = y0;
        int steps = 0;

        while (direction * (xEnd - x) > 0)
        {
            if (steps >= MaximumSteps)
                throw new InvalidOperationException(
                    "Too many steps. Increase the step size.");

            double remaining = Math.Abs(xEnd - x);

            // Positive h forwards, negative h backwards.
            double h = direction * Math.Min(stepSize, remaining);

            double gradient = derivative(x, y);

            if (!double.IsFinite(gradient))
                throw new ArithmeticException(
                    "The derivative is undefined at this point.");

            // Euler's method.
            double nextY = y + h * gradient;

            if (!double.IsFinite(nextY))
                throw new ArithmeticException(
                    "The numerical solution is not finite.");

            double nextX = Math.Abs(h) >= remaining
                ? xEnd
                : x + h;

            if (nextX == x)
                throw new InvalidOperationException(
                    "Step size is too small to advance x.");

            x = nextX;
            y = nextY;

            points.Add((x, y));

            steps++;
        }

        return points;
    }

    // Solves across a complete interval using the initial condition.
    public List<(double X, double Y)> SolveRange(
        Func<double, double, double> derivative,
        double initialX,
        double initialY,
        double xMin,
        double xMax,
        double stepSize)
    {
        if (!double.IsFinite(xMin) ||
            !double.IsFinite(xMax))
            throw new ArgumentException("Range limits must be finite.");

        if (xMin > xMax)
            throw new ArgumentException(
                "Minimum x must be less than maximum x.");

        if (initialX < xMin || initialX > xMax)
            throw new ArgumentException(
                "Initial x must be inside the requested interval.");

        // Solve backwards from the initial condition.
        var backward = Solve(
            derivative, initialX, initialY,
            xMin, stepSize);

        // Solve forwards from the initial condition.
        var forward = Solve(
            derivative, initialX, initialY,
            xMax, stepSize);

        var result = new List<(double X, double Y)>();

        // Reverse the backward points so x increases.
        for (int i = backward.Count - 1; i >= 0; i--)
        {
            result.Add(backward[i]);
        }

        // Add forward points, excluding the duplicate initial point.
        for (int i = 1; i < forward.Count; i++)
        {
            result.Add(forward[i]);
        }

        return result;
    }
}

