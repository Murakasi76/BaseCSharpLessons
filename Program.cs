namespace HW1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task: Analyze step data for 7 days using arrays and loops

            // Initialize an array with step counts for each day of the week
            int[] stepsPerDay = new int[] { 4600, 12500, 9600, 12430, 3600, 1223, 7900 };

            // Calculate total number of steps
            int totalSteps = 0;
            foreach (int steps in stepsPerDay)
            {
                totalSteps += steps;
            }
            Console.WriteLine($"Total steps over 7 days: {totalSteps}");

            // Calculate average steps per day
            double averageSteps = (double)totalSteps / stepsPerDay.Length;
            Console.WriteLine($"Average steps per day: {averageSteps}");

            // Count how many days had fewer than 5000 steps
            const int STEP_THRESHOLD = 5000;
            int lowActivityDays = 0;
            foreach (int steps in stepsPerDay)
            {
                if (steps < STEP_THRESHOLD)
                    lowActivityDays++;
            }
            Console.WriteLine($"Days with fewer than 5000 steps: {lowActivityDays}");

            // Detect if there is a sequence of 3 consecutive low-activity days
            int consecutiveLowDays = 0;
            for (int i = 0; i < stepsPerDay.Length; i++)
            {
                if (stepsPerDay[i] < STEP_THRESHOLD)
                {
                    consecutiveLowDays++;
                    if (consecutiveLowDays == 3)
                    {
                        Console.WriteLine("Low activity streak: 3 consecutive days with fewer than 5000 steps.");
                        break;
                    }
                }
                else
                {
                    consecutiveLowDays = 0; // reset the counter if the streak is broken
                }
            }
        }
    }
}