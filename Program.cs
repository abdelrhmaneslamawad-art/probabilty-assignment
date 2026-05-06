using System;
namespace Task2_Outliers
{
	class Program
	{
		static void Main()
		{
			int[] numbers = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };
			Array.Sort(numbers);
			int n = numbers.Length;


			int q1Index = (int)((n - 1) * 0.25);
			double q1 = numbers[q1Index];


			int q3Index = (int)((n - 1) * 0.75);
			double q3 = numbers[q3Index];

			double iqr = q3 - q1;

			double lowerBound = q1 - (1.5 * iqr);
			double upperBound = q3 + (1.5 * iqr);


			bool foundOutlier = false;
			for (int i = 0; i < n; i++)
			{
				if (numbers[i] < lowerBound || numbers[i] > upperBound)
				{
					Console.WriteLine($"Number {numbers[i]} is an OUTLIER");
					foundOutlier = true;
				}
			}

			if (!foundOutlier)
			{
				Console.WriteLine("Not an outlier");
			}

			Console.ReadKey();
		}
	}
}