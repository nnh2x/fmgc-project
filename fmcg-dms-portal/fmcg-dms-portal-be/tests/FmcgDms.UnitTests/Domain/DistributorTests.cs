using FluentAssertions;
using FmcgDms.Domain.Entities;
using FmcgDms.Domain.Enums;
using FmcgDms.Domain.Exceptions;

namespace FmcgDms.UnitTests.Domain;

public class DistributorTests
{
    [Fact]
    public void Create_normalizes_code()
    {
        var d = Distributor.Create(Guid.NewGuid(), " dist-01 ", "  Acme  ");
        d.Code.Should().Be("DIST-01");
        d.Name.Should().Be("Acme");
    }

    [Fact]
    public void Create_requires_name()
    {
        var act = () => Distributor.Create(Guid.NewGuid(), "X", " ");
        act.Should().Throw<DomainException>();
    }
}

public class SalesOrderTests
{
    [Fact]
    public void Approve_requires_submitted()
    {
        var order = SalesOrder.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "SO-1");
        order.AddLine("SKU1", "Product", 1, 10);
        var act = () => order.Approve(Guid.NewGuid());
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Submit_and_approve_flow()
    {
        var actor = Guid.NewGuid();
        var order = SalesOrder.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "SO-2");
        order.AddLine("SKU1", "Product", 2, 15);
        order.Submit(actor);
        order.Approve(actor);
        order.Status.Should().Be(SalesOrderStatus.Approved);
        order.TotalAmount.Should().Be(30);
    }
}
