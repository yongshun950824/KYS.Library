using System.ComponentModel.DataAnnotations;
using KYS.Library.Helpers;
using KYS.Library.Validations;
using NUnit.Framework;

namespace KYS.Library.Tests.ValidationsUnitTests
{
    internal class RequiredIfComparisonAttributeUnitTest
    {
        public static IEnumerable<TestCaseData> TestCases
        {
            get
            {
                List<List<object?>> testCases = new List<List<object?>>()
                {
                    #region Equal cases
                    new List<object?>
                    {
                        new EqualWithCustomMessageModel { Prop1 = 1, Prop2 = "Provided" },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new EqualWithCustomMessageModel  { Prop1 = 1 },
                        false,
                        1,
                        $"{nameof(EqualWithCustomMessageModel.Prop2)} must be provided when {nameof(EqualWithCustomMessageModel.Prop1)} is 1."
                    },
                    new List<object?>
                    {
                        new EqualWithCustomMessageModel { Prop1 = 0 },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new EqualWithDefaultMessageModel { Prop1 = 1 },
                        false,
                        1,
                        $"{nameof(EqualWithDefaultMessageModel.Prop2)} must be provided when {nameof(EqualWithDefaultMessageModel.Prop1)} is equal to 1."
                    },
                    #endregion Equal cases

                    #region Less Than cases
                    new List<object?>
                    {
                        new LessThanWithCustomMessageModel { Prop1 = -1, Prop2 = "Provided" },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new LessThanWithCustomMessageModel { Prop1 = -1 },
                        false,
                        1,
                        $"{nameof(LessThanWithCustomMessageModel.Prop2)} must be provided when {nameof(LessThanWithCustomMessageModel.Prop1)} is less than 0."
                    },
                    new List<object?>
                    {
                        new LessThanWithCustomMessageModel { Prop1 = 0 },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new LessThanWithCustomMessageModel { Prop1 = -1 },
                        false,
                        1,
                        $"{nameof(LessThanWithDefaultMessageModel.Prop2)} must be provided when {nameof(LessThanWithDefaultMessageModel.Prop1)} is less than 0."
                    },
                    #endregion Less Than cases

                    #region Less Than Or Equal cases
                    new List<object?>
                    {
                        new LessThanOrEqualWithCustomMessageModel { Prop1 = 0, Prop2 = "Provided" },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new LessThanOrEqualWithCustomMessageModel { Prop1 = 0 },
                        false,
                        1,
                        $"{nameof(LessThanOrEqualWithCustomMessageModel.Prop2)} must be provided when {nameof(LessThanWithCustomMessageModel.Prop1)} is less than or equal to 0."
                    },
                    new List<object?>
                    {
                        new LessThanOrEqualWithCustomMessageModel { Prop1 = 1 },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new LessThanOrEqualWithDefaultMessageModel { Prop1 = 0 },
                        false,
                        1,
                        $"{nameof(LessThanOrEqualWithDefaultMessageModel.Prop2)} must be provided when {nameof(LessThanWithDefaultMessageModel.Prop1)} is less than or equal to 0."
                    },
                    #endregion Less Than Or Equal cases

                    #region Greater Than cases
                    new List<object?>
                    {
                        new GreaterThanWithCustomMessageModel { Prop1 = 101, Prop2 = "Provided" },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new GreaterThanWithCustomMessageModel { Prop1 = 101 },
                        false,
                        1,
                        $"{nameof(GreaterThanWithCustomMessageModel.Prop2)} must be provided when {nameof(GreaterThanWithCustomMessageModel.Prop1)} is greater than 100."
                    },
                    new List<object?>
                    {
                        new GreaterThanWithCustomMessageModel { Prop1 = 100 },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new GreaterThanWithDefaultMessageModel { Prop1 = 101 },
                        false,
                        1,
                        $"{nameof(GreaterThanWithDefaultMessageModel.Prop2)} must be provided when {nameof(GreaterThanWithDefaultMessageModel.Prop1)} is greater than 100."
                    },
                    #endregion Greater Than cases

                    #region Greater Than Or Equal cases
                    new List<object?>
                    {
                        new GreaterThanOrEqualWithCustomMessageModel { Prop1 = 100, Prop2 = "Provided" },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new GreaterThanOrEqualWithCustomMessageModel { Prop1 = 100 },
                        false,
                        1,
                        $"{nameof(GreaterThanOrEqualWithCustomMessageModel.Prop2)} must be provided when {nameof(GreaterThanOrEqualWithCustomMessageModel.Prop1)} is greater than or equal to 100."
                    },
                    new List<object?>
                    {
                        new GreaterThanOrEqualWithCustomMessageModel { Prop1 = 99 },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new GreaterThanOrEqualWithDefaultMessageModel { Prop1 = 100 },
                        false,
                        1,
                        $"{nameof(GreaterThanOrEqualWithDefaultMessageModel.Prop2)} must be provided when {nameof(GreaterThanOrEqualWithDefaultMessageModel.Prop1)} is greater than or equal to 100."
                    },
                    #endregion Greater Than Or Equal cases

                    #region Not Equal cases
                    new List<object?>
                    {
                        new NotEqualWithCustomMessageModel { Prop1 = true, Prop2 = "Provided" },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new NotEqualWithCustomMessageModel { Prop1 = true },
                        false,
                        1,
                        $"{nameof(NotEqualWithCustomMessageModel.Prop2)} must be provided when {nameof(NotEqualWithCustomMessageModel.Prop1)} is not false."
                    },
                    new List<object?>
                    {
                        new NotEqualWithCustomMessageModel { Prop1 = false },
                        true,
                        0,
                        null
                    },
                    new List<object?>
                    {
                        new NotEqualWithDefaultMessageModel { Prop1 = true },
                        false,
                        1,
                        $"{nameof(NotEqualWithDefaultMessageModel.Prop2)} must be provided when {nameof(NotEqualWithDefaultMessageModel.Prop1)} is not equal to False."
                    },
                    new List<object?>
                    {
                        new NotEqualWithDefaultMessageModelForStringComparison { Prop1 = true },
                        false,
                        1,
                        $"{nameof(NotEqualWithDefaultMessageModelForStringComparison.Prop2)} must be provided when {nameof(NotEqualWithDefaultMessageModelForStringComparison.Prop1)} is not equal to False."
                    },
                    new List<object?>
                    {
                        new NotEqualWithDefaultMessageModelForStringProperty { Prop1 = "No" },
                        false,
                        1,
                        $"{nameof(NotEqualWithDefaultMessageModelForStringProperty.Prop2)} must be provided when {nameof(NotEqualWithDefaultMessageModelForStringProperty.Prop1)} is not equal to Yes."
                    },
                    #endregion Greater Than Or Equal cases
                };

                // Iterate to create `TestCaseData` with different arguments
                // Without index, will treat as same test case even the reference (type) is different
                for (int i = 0; i < testCases.Count; i++)
                {
                    yield return new TestCaseData(testCases[i][0],
                        testCases[i][1],
                        testCases[i][2],
                        testCases[i][3],
                        i);
                }
            }
        }

        [TestCaseSource("TestCases")]
        public void RequiredIfComparisonAttribute_WithTestCase_ShouldProcessValidationCorrectly(
            dynamic testInput,
            bool expectedResult,
            int expectedErrorCount,
            string expectedErrorMessage,
            int index)
        {
            // Arrange
            ValidationContext validationContext = new ValidationContext(testInput);
            List<ValidationResult> results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(testInput, validationContext, results, true);

            // Assert
            Assert.AreEqual(expectedResult, isValid);
            Assert.AreEqual(expectedErrorCount, results.Count);
            Assert.AreEqual(expectedErrorMessage, results.FirstOrDefault()?.ErrorMessage);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNotMatchedOtherPropertyType_ShouldPassValidation()
        {
            // Arrange
            var testInput = new MismatchedOtherPropertyTypeModel { Prop1 = "1", Prop2 = "Provided" };

            ValidationContext validationContext = new ValidationContext(testInput);
            List<ValidationResult> results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(testInput, validationContext, results, true);

            // Assert
            Assert.IsTrue(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithSecondConstructorAndValidData_ShouldPassValidation()
        {
            // Arrange
            var testInput = new EqualWithDefaultOperatorModel { Prop1 = 1, Prop2 = "Provided" };

            ValidationContext validationContext = new ValidationContext(testInput);
            List<ValidationResult> results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(testInput, validationContext, results, true);

            // Assert
            Assert.IsTrue(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithThirdConstructorAndValidData_ShouldPassValidation()
        {
            // Arrange
            var testInput = new EqualWithTwoArgumentConstructorModel { Prop1 = 1, Prop2 = "Provided" };

            ValidationContext validationContext = new ValidationContext(testInput);
            List<ValidationResult> results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(testInput, validationContext, results, true);

            // Assert
            Assert.IsTrue(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithThirdConstructorAndInvalidData_ShouldFailValidation()
        {
            // Arrange
            var testInput = new EqualWithTwoArgumentConstructorModel { Prop1 = 1, Prop2 = null };

            ValidationContext validationContext = new ValidationContext(testInput);
            List<ValidationResult> results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(testInput, validationContext, results, true);

            // Assert
            Assert.IsFalse(isValid);
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Prop2 must be provided when Prop1 is 1.", results.FirstOrDefault()?.ErrorMessage);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNullableValue_ShouldCompareUnderlyingValue()
        {
            var testInput = new NullableEqualModel { Prop1 = 1, Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNullNullableValue_ShouldPassValidation()
        {
            var testInput = new NullableEqualModel { Prop1 = null, Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsTrue(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithMissingOtherProperty_ShouldPassValidation()
        {
            var testInput = new MissingOtherPropertyModel { Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsTrue(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNullReferenceAndEqualNull_ShouldFailValidation()
        {
            var testInput = new NullableEqualWithNullMatchedValueModel { Prop1 = null, Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNullReferenceAndNotEqualValue_ShouldFailValidation()
        {
            var testInput = new NullableNotEqualWithNonNullMatchedValueModel { Prop1 = null, Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsFalse(isValid);
        }

        [TestCaseSource(nameof(NullMatchedValueComparisonTestCases))]
        public void RequiredIfComparisonAttribute_WithNonNullReferenceAndNullMatchedValue_ShouldApplyOperator(
            object testInput,
            bool expectedResult)
        {
            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.AreEqual(expectedResult, isValid);
        }

        public static IEnumerable<TestCaseData> NullMatchedValueComparisonTestCases
        {
            get
            {
                yield return new TestCaseData(new LessThanWithNullMatchedValueModel(), true);
                yield return new TestCaseData(new LessThanOrEqualWithNullMatchedValueModel(), true);
                yield return new TestCaseData(new GreaterThanWithNullMatchedValueModel(), false);
                yield return new TestCaseData(new GreaterThanOrEqualWithNullMatchedValueModel(), false);
            }
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithEmptyString_ShouldFailValidation()
        {
            var testInput = new EqualWithCustomMessageModel { Prop1 = 1, Prop2 = string.Empty };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithDefaultObjectInstance_ShouldFailValidation()
        {
            var testInput = new DefaultObjectInstanceModel
            {
                Prop1 = 1,
                Prop2 = new DefaultObjectValue()
            };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithUnsupportedOperatorAndNullMatchedValue_ShouldThrow()
        {
            var testInput = new UnsupportedOperatorWithNullMatchedValueModel { Prop1 = 1, Prop2 = null };

            Assert.Throws<InvalidOperationException>(() =>
                Validator.TryValidateObject(testInput, new ValidationContext(testInput), [], true));
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNullMatchedValueAndNotEqual_ShouldFailValidation()
        {
            var testInput = new NullableNotEqualWithNullMatchedValueModel { Prop1 = 1, Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsFalse(isValid);
        }

        [Test]
        public void RequiredIfComparisonAttribute_WithNullMatchedValueAndBothNull_ShouldPassValidation()
        {
            var testInput = new NullableNotEqualWithNullMatchedValueModel { Prop1 = null, Prop2 = null };

            bool isValid = Validator.TryValidateObject(testInput,
                new ValidationContext(testInput),
                [],
                true);

            Assert.IsTrue(isValid);
        }

        #region Equal Models
        private class EqualWithCustomMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1,
                @operator: CompareOperator.CompareOperatorConstants.Equal,
                errorMessage: "Prop2 must be provided when Prop1 is 1.")]
            public string? Prop2 { get; set; }
        }

        private class EqualWithDefaultMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1,
                @operator: CompareOperator.CompareOperatorConstants.Equal)]
            public string? Prop2 { get; set; }
        }

        private class MismatchedOtherPropertyTypeModel
        {
            public string Prop1 { get; set; } = null!;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1,
                @operator: CompareOperator.CompareOperatorConstants.Equal)]
            public string? Prop2 { get; set; }
        }

        private class EqualWithDefaultOperatorModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1)]
            public string? Prop2 { get; set; }
        }

        private class EqualWithTwoArgumentConstructorModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1,
                errorMessage: "Prop2 must be provided when Prop1 is 1.")]
            public string? Prop2 { get; set; }
        }

        private class NullableEqualModel
        {
            public int? Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1,
                @operator: CompareOperator.CompareOperatorConstants.Equal)]
            public string? Prop2 { get; set; }
        }

        private class NullableNotEqualWithNullMatchedValueModel
        {
            public int? Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: CompareOperator.CompareOperatorConstants.NotEqual)]
            public string? Prop2 { get; set; }
        }

        private class MissingOtherPropertyModel
        {
            [RequiredIfComparison(otherPropertyName: "MissingProperty",
                matchedValue: null)]
            public string? Prop2 { get; set; }
        }

        private class NullableEqualWithNullMatchedValueModel
        {
            public int? Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: CompareOperator.CompareOperatorConstants.Equal)]
            public string? Prop2 { get; set; }
        }

        private class NullableNotEqualWithNonNullMatchedValueModel
        {
            public int? Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1,
                @operator: CompareOperator.CompareOperatorConstants.NotEqual)]
            public string? Prop2 { get; set; }
        }

        private class DefaultObjectInstanceModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 1)]
            public DefaultObjectValue? Prop2 { get; set; }
        }

        private class DefaultObjectValue
        {
            public override string ToString() => "Default";
        }

        #endregion Equal Models

        #region Less Than Models
        private class LessThanWithCustomMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 0,
                @operator: CompareOperator.CompareOperatorConstants.LessThan,
                errorMessage: "Prop2 must be provided when Prop1 is less than 0.")]
            public string? Prop2 { get; set; }
        }

        private class LessThanWithDefaultMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 0,
                @operator: CompareOperator.CompareOperatorConstants.LessThan)]
            public string? Prop2 { get; set; }
        }
        #endregion Less Than Models

        #region Less Than Or Equal Models
        private class LessThanOrEqualWithCustomMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 0,
                @operator: CompareOperator.CompareOperatorConstants.LessThanOrEqual,
                errorMessage: "Prop2 must be provided when Prop1 is less than or equal to 0.")]
            public string? Prop2 { get; set; }
        }

        private class LessThanOrEqualWithDefaultMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 0,
                @operator: CompareOperator.CompareOperatorConstants.LessThanOrEqual)]
            public string? Prop2 { get; set; }
        }

        private class LessThanWithNullMatchedValueModel
        {
            public int Prop1 { get; set; } = 1;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: CompareOperator.CompareOperatorConstants.LessThan)]
            public string? Prop2 { get; set; }
        }

        private class LessThanOrEqualWithNullMatchedValueModel
        {
            public int Prop1 { get; set; } = 1;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: CompareOperator.CompareOperatorConstants.LessThanOrEqual)]
            public string? Prop2 { get; set; }
        }

        private class GreaterThanWithNullMatchedValueModel
        {
            public int Prop1 { get; set; } = 1;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: CompareOperator.CompareOperatorConstants.GreaterThan)]
            public string? Prop2 { get; set; }
        }

        private class GreaterThanOrEqualWithNullMatchedValueModel
        {
            public int Prop1 { get; set; } = 1;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: CompareOperator.CompareOperatorConstants.GreaterThanOrEqual)]
            public string? Prop2 { get; set; }
        }

        private class UnsupportedOperatorWithNullMatchedValueModel
        {
            public int Prop1 { get; set; } = 1;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: null,
                @operator: (CompareOperator.CompareOperatorConstants)int.MaxValue)]
            public string? Prop2 { get; set; }
        }
        #endregion Less Than Or Equal Models

        #region Greater Than Models
        private class GreaterThanWithCustomMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 100,
                @operator: CompareOperator.CompareOperatorConstants.GreaterThan,
                errorMessage: "Prop2 must be provided when Prop1 is greater than 100.")]
            public string? Prop2 { get; set; }
        }

        private class GreaterThanWithDefaultMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 100,
                @operator: CompareOperator.CompareOperatorConstants.GreaterThan)]
            public string? Prop2 { get; set; }
        }
        #endregion Greater Than Models

        #region Greater Than Or Equal Models
        private class GreaterThanOrEqualWithCustomMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 100,
                @operator: CompareOperator.CompareOperatorConstants.GreaterThanOrEqual,
                errorMessage: "Prop2 must be provided when Prop1 is greater than or equal to 100.")]
            public string? Prop2 { get; set; }
        }

        private class GreaterThanOrEqualWithDefaultMessageModel
        {
            public int Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: 100,
                @operator: CompareOperator.CompareOperatorConstants.GreaterThanOrEqual)]
            public string? Prop2 { get; set; }
        }
        #endregion Greater Than Or Equal Models

        #region Not Equal Models
        private class NotEqualWithCustomMessageModel
        {
            public bool Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: false,
                @operator: CompareOperator.CompareOperatorConstants.NotEqual,
                errorMessage: "Prop2 must be provided when Prop1 is not false.")]
            public string? Prop2 { get; set; }
        }

        private class NotEqualWithDefaultMessageModel
        {
            public bool Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: false,
                @operator: CompareOperator.CompareOperatorConstants.NotEqual)]
            public string? Prop2 { get; set; }
        }

        private class NotEqualWithDefaultMessageModelForStringComparison
        {
            public bool Prop1 { get; set; }

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: false,
                @operator: CompareOperator.CompareOperatorConstants.NotEqual)]
            public string? Prop2 { get; set; }
        }

        private class NotEqualWithDefaultMessageModelForStringProperty
        {
            public string Prop1 { get; set; } = null!;

            [RequiredIfComparison(otherPropertyName: nameof(Prop1),
                matchedValue: "Yes",
                @operator: CompareOperator.CompareOperatorConstants.NotEqual)]
            public int Prop2 { get; set; }
        }
        #endregion Not Equal Models
    }
}
