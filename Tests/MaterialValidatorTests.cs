using NUnit.Framework;
using NUnit.Framework.Legacy;
using MyComfort.Validation;

namespace MaterialManagementAuth.Tests
{
    [TestFixture]
    public class MaterialValidatorTests
    {
        [Test]
        public void IsValidName_EmptyName_ReturnsFalse()
        {
            bool result = MaterialValidator.IsValidName("");
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void IsValidName_ValidName_ReturnsTrue()
        {
            bool result = MaterialValidator.IsValidName("Гвозди");
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void IsValidQuantity_Negative_ReturnsFalse()
        {
            bool result = MaterialValidator.IsValidQuantity(-5);
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void IsValidQuantity_Valid_ReturnsTrue()
        {
            bool result = MaterialValidator.IsValidQuantity(10);
            ClassicAssert.IsTrue(result);
        }

        [Test]
        public void IsValidPrice_Zero_ReturnsFalse()
        {
            bool result = MaterialValidator.IsValidPrice(0);
            ClassicAssert.IsFalse(result);
        }

        [Test]
        public void IsValidPrice_Valid_ReturnsTrue()
        {
            bool result = MaterialValidator.IsValidPrice(150);
            ClassicAssert.IsTrue(result);
        }
    }
}