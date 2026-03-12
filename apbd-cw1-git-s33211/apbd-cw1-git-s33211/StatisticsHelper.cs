using System.ComponentModel.DataAnnotations;

namespace apbd_cw1_git_s33211;

public class StatisticsHelper
{
    public static double Max(List<Double> list)
    {
        if (list == null || list.Count == 0)
        {
            throw new Exception("List is empty");
        }
        
        double max = list[0];
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i] > max)
            {
                max = list[i];
            }
        }
        return max;
    }

    public static double Min(List<Double> list)
    {
        if (list == null || list.Count == 0)
        {
            throw new Exception("List is empty");
        }
        double min = list[0];
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i] < min)
            {
                min = list[i];
            }
        }

        return min;
    }

    public static double CalculateAverage(List<Double> list)
    {
        double sum = 0;
        for (int i = 0; i < list.Count; i++)
        {
            sum += list[i];
        }
        return sum / list.Count;
    }

    public static int CalculateMax(int[] values)
    {
        int max =  values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
            }
        }

        return max;
    }

    public static int CalculateMin(int[] values)
    {
        int min = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < min)
            {
                min = values[i];
            }
        }
        return min;
    }
}