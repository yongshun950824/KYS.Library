using KYS.Library.Extensions;
using NUnit.Framework;
using System.Runtime.Serialization;

namespace KYS.Library.Tests.ExtensionsUnitTests
{
    internal class EnumExtensionsUnitTest
    {
        [Test]
        public void GetEnumValues_ShouldReturnDistinctValues()
        {
            // Arrange
            var values = EnumExtensions.GetEnumValues<Foo>();

            // Act & Assert
            Assert.AreEqual(values.Count(), values.Distinct().Count());
        }

        [Test]
        public void ToDescription_WithDescriptionAttribute_ShouldReturnDescription()
        {
            // Arrange
            var value = Foo.First;
            var expectedDescription = "1st";

            // Act
            var actualDescription = value.ToDescription();

            // Assert
            Assert.AreEqual(expectedDescription, actualDescription);
        }

        [Test]
        public void ToDescription_WithoutDescriptionAttribute_ShouldReturnDescription()
        {
            // Arrange
            var value = Foo.Third;
            var expectedDescription = "Third";

            // Act
            var actualDescription = value.ToDescription();

            // Assert
            Assert.AreEqual(expectedDescription, actualDescription);
        }

        [Test]
        public void ToDescription_WithNullEnum_ShouldReturnNull()
        {
            // Arrange
            Enum? value = null;

            // Act
            var actualDescription = value.ToDescription();

            // Assert
            Assert.IsNull(actualDescription);
        }

        [Test]
        public void GetEnumNames_ShouldGetAllEnumDescription()
        {
            // Arrange
            string[] expectedValues = ["1st", "2nd", "Third"];

            // Act
            string[] actualValues = EnumExtensions.GetEnumNames<Foo>()
                .ToArray();

            // Assert
            Assert.AreEqual(expectedValues.Length, actualValues.Length);
            Assert.IsTrue(expectedValues.SequenceEqual(actualValues));
        }

        [Test]
        public void ToDictionary_ShouldReturnDictionary()
        {
            // Arrange
            var expectedValue = new Dictionary<Foo, string>
            {
                { Foo.First, "1st" },
                { Foo.Second, "2nd" },
                { Foo.Third, "Third" },
            };

            // Act
            var actualValue = EnumExtensions.ToDictionary<Foo>();

            // Assert
            Assert.AreEqual(expectedValue.Count, actualValue.Count);
            Assert.IsTrue(expectedValue.SequenceEqual(actualValue));
        }

        [Test]
        public void GetValueByDescription_WithDescriptionAttribute_ShouldReturnEnumValue()
        {
            // Arrange
            Foo expectedValue = Foo.First;

            // Arrange
            Foo? actualValue = EnumExtensions.GetValueByDescription<Foo>("1st");

            // Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [TestCase(null)]
        [TestCase("")]
        public void GetValueByDescription_WithNullOrEmptyDescription_ShouldReturnNull(string? description)
        {
            // Act
            Foo? actualValue = EnumExtensions.GetValueByDescription<Foo>(description);

            // Assert
            Assert.IsNull(actualValue);
        }

        [Test]
        public void GetValueByDescription_WithoutDescriptionAttribute_ShouldThrowInvalidOperationException()
        {
            // Act
            var actualEx = Assert.Throws<InvalidOperationException>(
                () => EnumExtensions.GetValueByDescription<Foo>("3rd")
            );

            // Assert
            Assert.AreEqual("Sequence contains no matching element", actualEx?.Message);
        }

        [Test]
        public void GetValueByDescription_WithInvalidDescription_ShouldThrowInvalidOperationException()
        {
            // Act
            var actualEx = Assert.Throws<InvalidOperationException>(
                () => EnumExtensions.GetValueByDescription<Foo>("invalid")
            );

            // Assert
            Assert.AreEqual("Sequence contains no matching element", actualEx?.Message);
        }

        [Test]
        public void GetEnumMemberValue_WithoutEnumMemberAttribute_ShouldReturnEnumMemberValue()
        {
            // Arrange
            var status = Status.Canceled;
            var expectedValue = "Canceled";

            // Act
            var actualValue = status.GetEnumMemberValue();

            // Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [Test]
        public void GetEnumMemberValue_WithEnumMemberAttribute_ShouldReturnEnumMemberValue()
        {
            // Arrange
            var status = Status.New;
            var expectedValue = "N";

            // Act
            var actualValue = status.GetEnumMemberValue();

            // Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [Test]
        public void EnumMemberValueToEnum_WithInvalidValue_ShouldThrowKeyNotFoundException()
        {
            // Arrange
            var input = "X";
            var expectedException = new KeyNotFoundException($"{input} is not found.");

            // Act
            var actualException = Assert.Throws<KeyNotFoundException>(
                () => EnumExtensions.EnumMemberValueToEnum<Status>(input)
            );

            // Assert
            Assert.AreEqual(expectedException.GetType(), actualException?.GetType());
            Assert.AreEqual(expectedException.Message, actualException?.Message);
        }

        [Test]
        public void EnumMemberValueToEnum_WithEnumDoesNotHaveEnumMemberAttribute_ShouldGetEnum()
        {
            // Arrange
            var input = "Canceled";
            var expectedValue = Status.Canceled;

            // Act
            var actualValue = EnumExtensions.EnumMemberValueToEnum<Status>(input);

            // Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [Test]
        public void EnumMemberValueToEnum_WithEnumDHasEnumMemberAttribute_ShouldGetEnum()
        {
            // Arrange
            var input = "I";
            var expectedValue = Status.InProgress;

            // Act
            var actualValue = EnumExtensions.EnumMemberValueToEnum<Status>(input);

            // Assert
            Assert.AreEqual(expectedValue, actualValue);
        }

        [TestCase(null)]
        [TestCase("")]
        public void EnumMemberValueToEnum_WithNullOrEmptyValue_ShouldReturnNull(string? input)
        {
            // Act
            Status? actualValue = EnumExtensions.EnumMemberValueToEnum<Status>(input);

            // Assert
            Assert.IsNull(actualValue);
        }

        [Test]
        public void GetEnumMemberValue_WithNullEnum_ShouldReturnNull()
        {
            // Arrange
            Enum? status = null;

            // Act
            var actualValue = status.GetEnumMemberValue();

            // Assert
            Assert.IsNull(actualValue);
        }

        enum Foo
        {
            [System.ComponentModel.Description("1st")]
            First = 1,
            [System.ComponentModel.Description("2nd")]
            Second,
            Third
        }

        enum Status
        {
            [EnumMember(Value = "N")]
            New = 0,
            [EnumMember(Value = "I")]
            InProgress,
            [EnumMember(Value = "F")]
            Finished,
            Canceled
        }
    }
}
