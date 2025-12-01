using AuthService.Application.Features.Page.CreatePage;
using AuthService.Application.Features.RolePermissionMapping.CreateRolePermissionMapping;

namespace AuthService.Tests.Features;
public class PageTests
{
    [Fact]
    public void CreatePageCommand_ShouldHaveCorrectProperties()
    {
        // Arrange
        var name = "Dashboard";
        var url = "/dashboard";
        var description = "Main Dashboard";
        var displayOrder = 1;
        // Act
        var command = new CreatePageCommand(name, url, description, displayOrder);
        // Assert
        Assert.Equal(name, command.Name);
        Assert.Equal(url, command.Url);
        Assert.Equal(description, command.Description);
        Assert.Equal(displayOrder, command.DisplayOrder);
    }
    [Theory]
    [InlineData("", "/test")]
    [InlineData(null, "/test")]
    [InlineData("Test", "")]
    [InlineData("Test", null)]
    public void CreatePageCommandValidator_ShouldFailForEmptyRequiredFields(string? name, string? url)
    {
        var validator = new CreatePageCommandValidator();
        var command = new CreatePageCommand(name!, url!, null, 1);
        var result = validator.Validate(command);
        Assert.False(result.IsValid);
    public void CreatePageCommandValidator_ShouldPassForValidData()
    {
        var command = new CreatePageCommand("Dashboard", "/dashboard", "Main Dashboard", 1);
        Assert.True(result.IsValid);
}
public class RolePermissionMappingTests
{
    public void CreateRolePermissionMappingCommand_ShouldHaveCorrectProperties()
    {
        var roleId = Guid.NewGuid();
        var permissionId = Guid.NewGuid();
        var command = new CreateRolePermissionMappingCommand(roleId, permissionId);
        Assert.Equal(roleId, command.RoleId);
        Assert.Equal(permissionId, command.PermissionId);
    public void CreateRolePermissionMappingCommandValidator_ShouldFailForEmptyGuids()
    {
        var validator = new CreateRolePermissionMappingCommandValidator();
        var command = new CreateRolePermissionMappingCommand(Guid.Empty, Guid.Empty);
    public void CreateRolePermissionMappingCommandValidator_ShouldPassForValidData()
    {
        var command = new CreateRolePermissionMappingCommand(Guid.NewGuid(), Guid.NewGuid());

}
}
}
}
}
}