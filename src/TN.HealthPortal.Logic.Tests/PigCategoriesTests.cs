using TN.HealthPortal.Logic.DTOs;
using Xunit;

namespace TN.HealthPortal.Logic.Tests
{
    public class PigCategoriesTests
    {
        [Fact]
        public void ForFarm_ShouldReturnDefaults_WhenFarmHasNoSchemes()
        {
            // Act
            var categories = PigCategories.ForFarm(Enumerable.Empty<string>());

            // Assert
            Assert.Equal(new[] { "Gilts", "Sows", "Piglets" }, categories);
        }

        [Fact]
        public void ForFarm_ShouldReturnEachCategoryOnce_WhenFarmUsesDefaultAndOtherCategories()
        {
            // Act
            var categories = PigCategories.ForFarm(new[] { "Sows", "Boars" });

            // Assert
            Assert.Equal(new[] { "Gilts", "Sows", "Piglets", "Boars" }, categories);
        }
    }
}
