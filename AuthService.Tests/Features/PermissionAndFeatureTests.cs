using AuthService.Application.Features.Feature.CreateFeature;
using AuthService.Application.Features.Permission.CreatePermission;

namespace AuthService.Tests.Features;
public class PermissionTests
{
    [Fact]
    public void CreatePermissionCommand_ShouldHaveCorrectProperties()
    {
        // Arrange
        var name = "ViewReports";
        var description = "View Reports Permission";
        // Act
        var command = new CreatePermissionCommand(name, description);
        // Assert
        Assert.Equal(name, command.Name);
        Assert.Equal(description, command.Description);
    }
    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void CreatePermissionCommandValidator_ShouldFailForEmptyName(string? name)
    {
        var validator = new CreatePermissionCommandValidator();
        var command = new CreatePermissionCommand(name!, null);
        var result = validator.Validate(command);
        Assert.False(result.IsValid);
    public void CreatePermissionCommandValidator_ShouldPassForValidData()
    {
        var command = new CreatePermissionCommand("ViewReports", "View Reports Permission");
        Assert.True(result.IsValid);
}
public class FeatureTests
{
    public void CreateFeatureCommand_ShouldHaveCorrectProperties()
    {
        var name = "Reporting";
        var description = "Reporting Feature";
        var command = new CreateFeatureCommand(name, description);
    public void CreateFeatureCommandValidator_ShouldPassForValidData()
    {
        var validator = new CreateFeatureCommandValidator();
        var command = new CreateFeatureCommand("Reporting", "Reporting Feature");

}
}
}
}
}