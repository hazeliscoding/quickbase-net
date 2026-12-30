using QuickbaseNet.Helpers;

namespace QuickbaseNet.UnitTests.Tests;

public class QuickbaseCommandBuilderTests
{
    [Fact]
    public void BuildInsertUpdateCommand_IncludesBothNewRecordsAndReturnFields()
    {
        var builder = new QuickbaseCommandBuilder()
            .ForTable("orders")
            .AddNewRecord(record => record.AddField(6, "First"))
            .AddNewRecord(record => record.AddField(6, "Second"))
            .ReturnFields(3, 6);

        var request = builder.BuildInsertUpdateCommand();

        Assert.Equal("orders", request.To);
        Assert.Collection(request.Data,
            first => Assert.Equal("First", first["6"].Value),
            second => Assert.Equal("Second", second["6"].Value));
        Assert.Equal(new[] { 3, 6 }, request.FieldsToReturn);
    }

    [Fact]
    public void UpdateRecord_AddsStringRecordIdAlongsideConfiguredFields()
    {
        var builder = new QuickbaseCommandBuilder()
            .UpdateRecord(8, record => record.AddField(6, "Shipped"));

        var request = builder.BuildInsertUpdateCommand();

        var record = Assert.Single(request.Data);
        Assert.Equal("8", record["3"].Value);
        Assert.Equal("Shipped", record["6"].Value);
    }

    [Fact]
    public void AddFields_SetsEveryField()
    {
        var builder = new QuickbaseCommandBuilder.RecordBuilder()
            .AddFields((6, "Open"), (7, 42), (8, true));

        var record = builder.Build();

        Assert.Equal("Open", record["6"].Value);
        Assert.Equal(42, record["7"].Value);
        Assert.Equal(true, record["8"].Value);
    }

    [Fact]
    public void AddField_KeepsLastValue_WhenFieldIdIsRepeated()
    {
        var builder = new QuickbaseCommandBuilder.RecordBuilder()
            .AddField(6, "Open")
            .AddField(6, "Closed");

        var record = builder.Build();

        Assert.Single(record);
        Assert.Equal("Closed", record["6"].Value);
    }

    [Fact]
    public void BuildDeleteCommand_CopiesTableAndDeletionCriteria()
    {
        var builder = new QuickbaseCommandBuilder()
            .ForTable("orders")
            .WithDeletionCriteria("{3.EX.'8'}");

        var request = builder.BuildDeleteCommand();

        Assert.Equal("orders", request.From);
        Assert.Equal("{3.EX.'8'}", request.Where);
    }
}
