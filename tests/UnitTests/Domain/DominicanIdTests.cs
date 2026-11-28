using EmployeeManagement.Domain.Common;
using EmployeeManagement.Domain.ValueObjects;

namespace EmployeeManagement.UnitTests.Domain;

public sealed class DominicanIdTests
{
    [Theory]
    [InlineData("001-1234567-3", "00112345673", "001-1234567-3")]
    [InlineData("00112345673", "00112345673", "001-1234567-3")]
    [InlineData("402-2045678-0", "40220456780", "402-2045678-0")]
    [InlineData("031 0456789 0", "03104567890", "031-0456789-0")]
    [InlineData("223-0123456-7", "22301234567", "223-0123456-7")]
    public void Create_WithValidDominicanId_ReturnsSuccessAndFormatsCorrectly(
        string rawInput,
        string expectedNormalized,
        string expectedFormatted)
    {
        Result<DominicanId> result = DominicanId.Create(rawInput);

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedNormalized, result.Value.Value);
        Assert.Equal(expectedFormatted, result.Value.Formatted);
    }

    [Theory]
    [InlineData("001-1234567-9")]
    [InlineData("402-2045678-5")]
    public void Create_WithInvalidCheckDigit_ReturnsValidationError(string invalidCedula)
    {
        Result<DominicanId> result = DominicanId.Create(invalidCedula);

        Assert.True(result.IsFailure);
        Assert.Equal("DominicanId.InvalidCheckDigit", result.Error.Code);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("12345")]
    [InlineData("001-123456A-3")]
    [InlineData("000-0000000-0")]
    public void Create_WithMalformedOrInvalidMunicipality_ReturnsFailure(string malformedInput)
    {
        Result<DominicanId> result = DominicanId.Create(malformedInput);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }
}
