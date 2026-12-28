using Elms.Domain;
using Elms.Application;

namespace Elms.Tests;

public class RuleTests
{
    [Fact]
    public void UnionRequiresBothRoleAndPermission()
    {
        Guid a = Guid.NewGuid(), b = Guid.NewGuid();
        Grant[] roles = [new("1", "reader", Scope.Branch, true), new("2", "other", Scope.Global, false)];
        BranchGrant[] links = [new("1", a), new("1", a), new("2", b)];
        Assert.Equal(new[] { a }, Access.Resolve(roles, links).BranchIds);
        Assert.Equal(Scope.Branch, Access.Resolve(roles, []).Scope);
        Assert.False(Access.Resolve([new("3", "technician", Scope.Assigned, true)], links).CanRead);
        Assert.Equal(Scope.Global, Access.Resolve([new("4", "admin", Scope.Global, true)], []).Scope);
    }

    [Theory]
    [InlineData(1, 100, "name", true)]
    [InlineData(2, 1, "-code", true)]
    [InlineData(0, 10, "code", false)]
    [InlineData(1, 101, "code", false)]
    [InlineData(int.MaxValue, 100, "code", false)]
    [InlineData(1, 1, "unsupported", false)]
    public void CheckPage(int page, int size, string sort, bool valid) =>
        Assert.Equal(valid, new BranchQuery(page, size, sort, null, null).Valid);
}
