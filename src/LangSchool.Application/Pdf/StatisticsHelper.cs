namespace LangSchool.Application.Pdf;

public static class StatisticsHelper
{
    public static double CalculateAverage(List<double> values)
    {
        if (values == null || values.Count == 0) return 0;
        return values.Average();
    }
    public static double CalculateVariance(List<double> values)
    {
        if (values == null || values.Count <= 1) return 0;
        double average = values.Average();
        double sumOfSquares = values.Sum(v => Math.Pow(v - average, 2));
        return sumOfSquares / (values.Count - 1);
    }
    public static double CalculatePercentage(int part, int total)
    {
        if (total == 0) return 0;
        return (double)part / total * 100;
    }
}