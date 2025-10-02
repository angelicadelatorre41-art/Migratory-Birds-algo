using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'migratoryBirds' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts INTEGER_ARRAY arr as parameter.
     */

    public static int migratoryBirds(List<int> arr)
    {
        int[] birdCount = new int[6]; // We use index 1 to 5, index 0 is unused

        // Count occurrences of each bird type
        foreach (int bird in arr)
        {
            birdCount[bird]++;
        }

        // Find the bird type with the maximum count
        int maxCount = 0;
        int birdType = 0;

        for (int i = 1; i < birdCount.Length; i++)
        {
            if (birdCount[i] > maxCount)
            {
                maxCount = birdCount[i];
                birdType = i;
            }
            else if (birdCount[i] == maxCount)
            {
                birdType = Math.Min(birdType, i); // Choose the smaller bird type
            }
        }

        return birdType;
    
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int arrCount = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> arr = Console.ReadLine().TrimEnd().Split(' ').ToList().Select(arrTemp => Convert.ToInt32(arrTemp)).ToList();

        int result = Result.migratoryBirds(arr);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
