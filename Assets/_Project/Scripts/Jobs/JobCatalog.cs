using System.Collections.Generic;
using AhmedabadLife.Player;

namespace AhmedabadLife.Jobs
{
    /// <summary>
    /// Starter jobs, flavoured for Ahmedabad life. Ids are written into save
    /// files (active job), so never rename an existing id; only add new jobs.
    /// Rewards are balanced against food prices (a meal costs about Rs.60).
    /// </summary>
    public static class JobCatalog
    {
        private static readonly JobDefinition[] Jobs =
        {
            new JobDefinition(
                "chai_stall_shift", "Chai Stall Shift",
                "Serve chai and snacks at a roadside stall in Maninagar.",
                ProfessionType.Unemployed, 300, 240f, 18f, 14f),
            new JobDefinition(
                "shop_helper", "Shop Helper",
                "Arrange stock and help customers at a kirana store.",
                ProfessionType.Unemployed, 400, 300f, 20f, 16f),
            new JobDefinition(
                "food_delivery_run", "Food Delivery Run",
                "Deliver food orders around Maninagar and Kankaria.",
                ProfessionType.DeliveryRider, 550, 180f, 24f, 20f),
            new JobDefinition(
                "parcel_delivery", "Parcel Delivery",
                "Drop parcels across the east side of the city.",
                ProfessionType.DeliveryRider, 700, 240f, 28f, 22f),
            new JobDefinition(
                "auto_rickshaw_trips", "Auto Rickshaw Trips",
                "Take passengers between Maninagar station and Kankaria Lake.",
                ProfessionType.AutoRickshawDriver, 650, 240f, 22f, 18f),
            new JobDefinition(
                "auto_school_run", "School Run",
                "Morning school trips for children in the neighbourhood.",
                ProfessionType.AutoRickshawDriver, 450, 120f, 12f, 10f),
            new JobDefinition(
                "shop_counter_day", "Shop Counter Day",
                "Run your shop counter for the day and serve walk-in customers.",
                ProfessionType.ShopOwner, 900, 360f, 24f, 20f),
            new JobDefinition(
                "tuition_classes", "Tuition Classes",
                "Teach evening tuition to school students nearby.",
                ProfessionType.Student, 350, 120f, 10f, 8f)
        };

        public static IReadOnlyList<JobDefinition> All
        {
            get { return Jobs; }
        }

        public static JobDefinition FindById(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            foreach (JobDefinition job in Jobs)
            {
                if (job.id == id)
                {
                    return job;
                }
            }

            return null;
        }

        /// <summary>Jobs open to a profession: its own jobs plus jobs open to everyone.</summary>
        public static List<JobDefinition> AvailableFor(ProfessionType profession)
        {
            List<JobDefinition> result = new List<JobDefinition>();
            foreach (JobDefinition job in Jobs)
            {
                if (job.profession == ProfessionType.Unemployed || job.profession == profession)
                {
                    result.Add(job);
                }
            }

            return result;
        }
    }
}
