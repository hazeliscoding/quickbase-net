using QuickbaseNet.Helpers;

namespace QuickbaseNet.UnitTests.Tests;

public class QuickbaseQueryBuilderTests
{
    [Fact]
    public void Build_CopiesTableFieldsAndCriteria()
    {
        var builder = new QuickbaseQueryBuilder()
            .From("orders")
            .Select(3, 6, 7)
            .Where("{6.EX.'Open'}");

        var request = builder.Build();

        Assert.Equal("orders", request.From);
        Assert.Equal(new[] { 3, 6, 7 }, request.Select);
        Assert.Equal("{6.EX.'Open'}", request.Where);
    }

    [Fact]
    public void Build_PreservesSortOrder_WhenSortByIsCalledTwice()
    {
        var builder = new QuickbaseQueryBuilder()
            .SortBy(9, "DESC")
            .SortBy(6, "ASC");

        var request = builder.Build();

        Assert.Collection(request.SortBy,
            first => Assert.Equal((9, "DESC"), (first.FieldId, first.Order)),
            second => Assert.Equal((6, "ASC"), (second.FieldId, second.Order)));
    }

    [Fact]
    public void Build_PreservesGroupOrder_WhenGroupByIsCalledTwice()
    {
        var builder = new QuickbaseQueryBuilder()
            .GroupBy(9, "equal-values")
            .GroupBy(6, "first-word");

        var request = builder.Build();

        Assert.Collection(request.GroupBy,
            first => Assert.Equal((9, "equal-values"), (first.FieldId, first.Grouping)),
            second => Assert.Equal((6, "first-word"), (second.FieldId, second.Grouping)));
    }

    [Fact]
    public void Build_UsesLastSelection_WhenSelectIsCalledTwice()
    {
        var builder = new QuickbaseQueryBuilder()
            .Select(3, 6)
            .Select(9, 7);

        var request = builder.Build();

        Assert.Equal(new[] { 9, 7 }, request.Select);
    }

    [Fact]
    public void Build_LeavesSortByGroupByAndOptionsNull_WhenNothingIsSet()
    {
        var builder = new QuickbaseQueryBuilder();

        var request = builder.Build();

        Assert.Null(request.SortBy);
        Assert.Null(request.GroupBy);
        Assert.Null(request.Options);
    }
}
