using KYS.Library.Extensions;
using NUnit.Framework;

namespace KYS.Library.Tests.ExtensionsUnitTests
{
    internal class DateTimeExtensionsUnitTest
    {
        [Test]
        public void ToIso8601String_WithAnyDate_ShouldReturnIso8601Format()
        {
            // Arrange
            DateTime date = new DateTime(2025, 09, 10, 10, 50, 00, DateTimeKind.Unspecified);
            string expectedValue = "2025-09-10T10:50:00.0000000";

            // Act
            string actualValue = date.ToIso8601String();

            // Assert
            Assert.That(expectedValue, Is.EqualTo(actualValue));
        }

        [Test]
        public void GetFirstDateOfMonth_WithAnyDate_ShouldReturnFirstDateOfMonth()
        {
            // Arrange
            DateTime date = new DateTime(2025, 09, 10, 10, 50, 00, DateTimeKind.Unspecified);
            DateTime expectedFirstDateOfMonth = new DateTime(date.Year, date.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);

            // Act
            DateTime actualFirstDateOfMonth = date.GetFirstDateOfMonth();

            // Assert
            Assert.That(expectedFirstDateOfMonth, Is.EqualTo(actualFirstDateOfMonth));
        }

        [Test]
        public void GetLastDateOfMonth_WithAnyDate_ShouldReturnLastDateOfMonth()
        {
            // Arrange
            DateTime dateForJan = new DateTime(2025, 01, 01, 00, 00, 00, DateTimeKind.Unspecified);
            DateTime dateForFeb = new DateTime(2025, 02, 05, 00, 00, 00, DateTimeKind.Unspecified);
            DateTime dateForSep = new DateTime(2025, 09, 21, 00, 00, 00, DateTimeKind.Unspecified);

            DateTime expectedLastDateOfMonthForJan = new DateTime(dateForJan.Year, dateForJan.Month, 31, 0, 0, 0, DateTimeKind.Unspecified);
            DateTime expectedLastDateOfMonthForFeb = new DateTime(dateForFeb.Year, dateForFeb.Month, 28, 0, 0, 0, DateTimeKind.Unspecified);
            DateTime expectedLastDateOfMonthForSep = new DateTime(dateForSep.Year, dateForSep.Month, 30, 0, 0, 0, DateTimeKind.Unspecified);

            // Act
            DateTime actualLastDateOfMonthForJan = dateForJan.GetLastDateOfMonth();
            DateTime actualLastDateOfMonthForFeb = dateForFeb.GetLastDateOfMonth();
            DateTime actualLastDateOfMonthForSep = dateForSep.GetLastDateOfMonth();

            // Assert
            Assert.That(expectedLastDateOfMonthForJan, Is.EqualTo(actualLastDateOfMonthForJan));
            Assert.That(expectedLastDateOfMonthForFeb, Is.EqualTo(actualLastDateOfMonthForFeb));
            Assert.That(expectedLastDateOfMonthForSep, Is.EqualTo(actualLastDateOfMonthForSep));
        }

        [Test]
        public void GetFirstDateOfYear_WithAnyDate_ShouldReturnFirstDateOfYear()
        {
            // Arrange
            DateTime date = new DateTime(2025, 09, 10, 10, 50, 00, DateTimeKind.Unspecified);
            DateTime expectedFirstDateOfYear = new DateTime(date.Year, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

            // Act
            DateTime actualFirstDateOfYear = date.GetFirstDateOfYear();

            // Assert
            Assert.That(expectedFirstDateOfYear, Is.EqualTo(actualFirstDateOfYear));
        }

        [Test]
        public void GetLastDateOfYear_WithAnyDate_ShouldReturnLastDateOfYear()
        {
            // Arrange
            DateTime date = new DateTime(2025, 09, 10, 10, 50, 00, DateTimeKind.Unspecified);
            DateTime expectedLastDateOfYear = new DateTime(date.Year, 12, 31, 0, 0, 0, DateTimeKind.Unspecified);

            // Act
            DateTime actualLastDateOfYear = date.GetLastDateOfYear();

            // Assert
            Assert.That(expectedLastDateOfYear, Is.EqualTo(actualLastDateOfYear));
        }

        [Test]
        public void ConvertToThaiBuddhistDateTime_WithAnyDate_ShouldReturnDateInThaiBuddhistCalendar()
        {
            // Arrange
            DateTime date = new DateTime(2025, 09, 21, 00, 00, 00, DateTimeKind.Unspecified);
            DateTime expectedThaiBuddhistDate = new DateTime(2568, 9, 21, 0, 0, 0, DateTimeKind.Unspecified);

            // Act
            DateTime actualThaiBuddhistDate = date.ConvertToThaiBuddhistDateTime();

            // Assert
            Assert.That(expectedThaiBuddhistDate, Is.EqualTo(actualThaiBuddhistDate));
        }

        [Test]
        public void GetAge_FromToday_ShouldReturnAge()
        {
            // Arrange
            DateTime dob = new DateTime(1990, 09, 21, 00, 00, 00, DateTimeKind.Unspecified);
            DateTime today = DateTime.Now;
            int expectedAge = (int)Math.Truncate((today - dob).TotalDays / 365);

            // Act
            int actualAge = dob.GetAge();

            // Assert
            Assert.That(expectedAge, Is.EqualTo(actualAge));
        }

        [Test]
        public void GetAge_FromCalculatedDate_ShouldReturnAge()
        {
            // Arrange
            DateTime calculatedDate = new DateTime(2025, 01, 01, 00, 00, 00, DateTimeKind.Unspecified);
            DateTime dob = new DateTime(1990, 09, 21, 00, 00, 00, DateTimeKind.Unspecified);
            int expectedAge = (int)Math.Truncate((calculatedDate - dob).TotalDays / 365);

            // Act
            int actualAge = dob.GetAge(calculatedDate);

            // Assert
            Assert.That(expectedAge, Is.EqualTo(actualAge));
        }
    }
}
