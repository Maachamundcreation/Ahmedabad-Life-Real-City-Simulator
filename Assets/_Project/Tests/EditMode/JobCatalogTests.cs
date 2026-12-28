using System.Collections.Generic;
using AhmedabadLife.Jobs;
using AhmedabadLife.Player;
using NUnit.Framework;

namespace AhmedabadLife.Tests.EditMode
{
    public class JobCatalogTests
    {
        [Test]
        public void Catalog_HasAtLeastSixValidJobs()
        {
            Assert.GreaterOrEqual(JobCatalog.All.Count, 6);
            foreach (JobDefinition job in JobCatalog.All)
            {
                Assert.IsTrue(job.IsValid, "Invalid job: " + job.id);
                Assert.Greater(job.rewardRupees, 0, job.id);
                Assert.Greater(job.durationGameMinutes, 0f, job.id);
            }
        }

        [Test]
        public void Catalog_IdsAreUnique()
        {
            HashSet<string> seen = new HashSet<string>();
            foreach (JobDefinition job in JobCatalog.All)
            {
                Assert.IsTrue(seen.Add(job.id), "Duplicate job id: " + job.id);
            }
        }

        [Test]
        public void AvailableFor_IncludesOpenJobsAndOwnProfession()
        {
            List<JobDefinition> riderJobs = JobCatalog.AvailableFor(ProfessionType.DeliveryRider);
            Assert.IsTrue(riderJobs.Exists(job => job.id == "food_delivery_run"));
            Assert.IsTrue(riderJobs.Exists(job => job.id == "chai_stall_shift"),
                "Open-to-everyone jobs must be available to every profession.");
            Assert.IsFalse(riderJobs.Exists(job => job.id == "auto_rickshaw_trips"),
                "Other professions' jobs must not leak in.");
        }

        [Test]
        public void FindById_UnknownReturnsNull()
        {
            Assert.IsNull(JobCatalog.FindById("no_such_job"));
            Assert.IsNull(JobCatalog.FindById(string.Empty));
            Assert.IsNotNull(JobCatalog.FindById("chai_stall_shift"));
        }
    }
}
