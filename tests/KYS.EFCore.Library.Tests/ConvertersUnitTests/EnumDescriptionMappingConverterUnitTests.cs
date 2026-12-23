using KYS.EFCore.Library.Converters;
using NUnit.Framework;

namespace KYS.EFCore.Library.Tests.ConvertersUnitTests;

public class EnumDescriptionMappingConverterUnitTests
{
    #region Enum
    private enum Foo
    {
        [System.ComponentModel.Description("Alpha Description")]
        Alpha,
        [System.ComponentModel.Description("Beta Description")]
        Beta
    }
    #endregion

    [Test]
    public void ConvertToProvider_ShouldReturnDescriptionForEnum()
    {
        // Arrange
        var conv = new EnumDescriptionMappingConverter<Foo>();
        var toProvider = conv.ConvertToProviderExpression.Compile();

        // Act / Assert
        Assert.AreEqual("Alpha Description", toProvider(Foo.Alpha));
        Assert.AreEqual("Beta Description", toProvider(Foo.Beta));
    }

    [Test]
    public void ConvertToProvider_WithNullEnum_ShouldReturnNull()
    {
        // Arrange
        var conv = new EnumDescriptionMappingConverter<Foo>();
        var toProvider = conv.ConvertToProviderExpression.Compile();

        // Act
        var actual = toProvider(null);

        // Assert
        Assert.IsNull(actual);
    }

    [Test]
    public void ConvertFromProvider_ShouldReturnEnumForDescription()
    {
        // Arrange
        var conv = new EnumDescriptionMappingConverter<Foo>();
        var fromProvider = conv.ConvertFromProviderExpression.Compile();

        // Act & Assert
        Assert.AreEqual(Foo.Alpha, fromProvider("Alpha Description"));
        Assert.AreEqual(Foo.Beta, fromProvider("Beta Description"));
    }

    [TestCase(null)]
    [TestCase("")]
    public void ConvertFromProvider_WithNullOrEmptyDescription_ShouldReturnNull(string? description)
    {
        // Arrange
        var conv = new EnumDescriptionMappingConverter<Foo>();
        var fromProvider = conv.ConvertFromProviderExpression.Compile();

        // Act
        var actual = fromProvider(description);

        // Assert
        Assert.IsNull(actual);
    }
}

