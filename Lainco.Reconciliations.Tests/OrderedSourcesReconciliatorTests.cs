public class OrderedSourcesReconciliatorTests : BaseReconciliatorTest
{
    public override ItemsWithStateReconciliator<string, string> CreateReconciliator()
        => new SortableReconciliator<string, string>();

    [Fact]
    public void UnorderedSourceAShouldFail()
    {
        var sourceA = new List<string> { "2", "1" };
        var sourceB = new List<string> {  };
        var reconciliator = CreateReconciliator();
        
        Assert.Throws<Exception>(() => reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b));
    }

    [Fact]
    public void RepeatedSourceAShouldFail()
    {
        var sourceA = new List<string> { "1", "2", "2" };
        var sourceB = new List<string> {  };
        var reconciliator = CreateReconciliator();
        
        Assert.Throws<Exception>(() => reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b));
    }

    [Fact]
    public void UnorderedSourceBShouldFail()
    {
        var sourceA = new List<string> {  };
        var sourceB = new List<string> { "2", "1" };
        var reconciliator = CreateReconciliator();
        
        Assert.Throws<Exception>(() => reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b));
    }

    [Fact]
    public void RepeatedSourceBShouldFail()
    {
        var sourceA = new List<string> { "1", "2", "2" };
        var sourceB = new List<string> {  };
        var reconciliator = CreateReconciliator();
        
        Assert.Throws<Exception>(() => reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b));
    }
}