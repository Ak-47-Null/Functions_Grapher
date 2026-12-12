using System;
using System.Collections.Generic;

public class RungeKutta4
{
    public static List<(double x, double[] values)> Solve(
        Func<double, double[], double> highestDerivative,
        double x0,
        double[] initialValues,
        double h,
        int steps)
    {
        // Validate inputs
        if (highestDerivative == null)
            throw new ArgumentNullException(nameof(highestDerivative));

        if (initialValues == null || initialValues.Length == 0)
            throw new ArgumentException("Initial values are required.");

        if (double.IsNaN(h) || double.IsInfinity(h) || h == 0)
            throw new ArgumentException("Invalid step size.");

        if (double.IsNaN(x0) || double.IsInfinity(x0))
            throw new ArgumentException("Invalid initial x value.");

        if (steps < 0)
            throw new ArgumentException("Number of steps cannot be negative.");

        // Determine the order of the differential equation
        int order = initialValues.Length;

        // Store current values
        double x = x0;
        double[] y = (double[])initialValues.Clone();

        List<(double x, double[] values)> points =
            new List<(double x, double[] values)>();

        points.Add((x, (double[])y.Clone()));

        // Calculate derivatives for the first-order system
        double[] GetDerivatives(double currentX, double[] state)
        {
            double[] result = new double[order];

            for (int j = 0; j < order - 1; j++)
            {
                result[j] = state[j + 1];
            }

            result[order - 1] = highestDerivative(currentX, state);

            return result;
        }

        // Perform RK4 iterations
        for (int i = 0; i < steps; i++)
        {
            // First gradient
            double[] k1 = GetDerivatives(x, y);

            // Second gradient
            double[] temp = new double[order];

            for (int j = 0; j < order; j++)
                temp[j] = y[j] + h * k1[j] / 2;

            double[] k2 = GetDerivatives(x + h / 2, temp);

            // Third gradient
            for (int j = 0; j < order; j++)
                temp[j] = y[j] + h * k2[j] / 2;

            double[] k3 = GetDerivatives(x + h / 2, temp);

            // Fourth gradient
            for (int j = 0; j < order; j++)
                temp[j] = y[j] + h * k3[j];

            double[] k4 = GetDerivatives(x + h, temp);

            // Update all derivative values
            for (int j = 0; j < order; j++)
            {
                y[j] += h * (
                    k1[j] + 2 * k2[j] +
                    2 * k3[j] + k4[j]
                ) / 6;
            }

            // Update x
            x += h;

            // Store calculated point
            points.Add((x, (double[])y.Clone()));
        }

        return points;
    }
}