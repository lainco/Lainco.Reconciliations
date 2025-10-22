public abstract class BaseReconciliatorTest {
    public abstract ItemsWithStateReconciliator<string, string> CreateReconciliator();

    [Fact]
    public void EmptySourcesShouldReturnEmptyResult() {
        var sourceA = new List<string>();
        var sourceB = new List<string>();   
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b);
        
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void AEmptySourceShouldReturnEmptyResult() {
        var sourceA = new List<string> { "1" };
        var sourceB = new List<string>();
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b);

        Assert.Single(result.Issues);
        Assert.Equal("1", result.Issues[0].A);
        Assert.Null(result.Issues[0].B);
    }

    [Fact]
    public void BEmptySourceShouldReturnEmptyResult() {
        var sourceA = new List<string>();
        var sourceB = new List<string> { "1" };
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b);
        
        Assert.Single(result.Issues);
        Assert.Null(result.Issues[0].A);
        Assert.Equal("1", result.Issues[0].B);
    }

    [Fact]
    public void OnlySameOneValueAndStateShouldReturnEmptyResult() {
        var sourceA = new List<string> { "1" };
        var sourceB = new List<string> { "1" };
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b);
        
        Assert.Empty(result.Issues);
    }

        [Fact]
    public void OnlySameOneValueButDifferentStateShouldReturnOneIssue() {
        var sourceA = new List<string> { "1" };
        var sourceB = new List<string> { "1" };
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => false);
        
        Assert.Single(result.Issues);
        Assert.Equal("1", result.Issues[0].A);
        Assert.Equal("1", result.Issues[0].B);
    }

    [Fact]
    public void OnlyDifferentOneValueShouldReturnOneIssue() {
        var sourceA = new List<string> { "1" };
        var sourceB = new List<string> { "2" };
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == b);

        Assert.Equal(2, result.Issues.Count);
        Assert.Contains(result.Issues, issue => issue.A == null && issue.B == "2");
        Assert.Contains(result.Issues, issue => issue.A == "1" && issue.B == null);
    }

    [Fact]
    public void OneSameStateOneEqualStateAndTwoMissingForSideShouldWorkAsExpected() {
        var sourceA = new List<string> { "1", "3", "4", "5" };
        var sourceB = new List<string> { "2", "3", "4", "6" };
        var reconciliator = CreateReconciliator();
        
        var result = reconciliator.Reconcile(sourceA, sourceB, (a, b) => a == "3" && a == b);
        
        Assert.Equal(5, result.Issues.Count);
        Assert.Contains(result.Issues, issue => issue.A == "1" && issue.B == null);
        Assert.Contains(result.Issues, issue => issue.A == null && issue.B == "2");
        Assert.Contains(result.Issues, issue => issue.A == "4" && issue.B == "4");
        Assert.Contains(result.Issues, issue => issue.A == "5" && issue.B == null);
        Assert.Contains(result.Issues, issue => issue.A == null && issue.B == "6");
    }
}