using FluentAssertions;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.UnitTests.Domain;

public class VisitAndInventoryTests
{
    [Fact]
    public void Visit_checkin_complete_flow()
    {
        var rep = Guid.NewGuid();
        var visit = Visit.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), rep, DateTime.UtcNow.AddHours(1));
        visit.CheckIn(10.7, 106.6, rep);
        visit.Status.Should().Be(VisitStatus.InProgress);
        visit.Complete("ok", rep);
        visit.Status.Should().Be(VisitStatus.Completed);
    }

    [Fact]
    public void Inventory_adjust_rejects_negative()
    {
        var inv = InventoryBalance.Create(Guid.NewGuid(), Guid.NewGuid(), "SKU1", "P", 5);
        var act = () => inv.Adjust(-10);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void UserDataScope_tenant_type_is_effective()
    {
        var s = UserDataScope.Create(Guid.NewGuid(), Guid.NewGuid(), DataScopeType.Tenant);
        s.IsEffective(DateTime.UtcNow).Should().BeTrue();
    }
}
