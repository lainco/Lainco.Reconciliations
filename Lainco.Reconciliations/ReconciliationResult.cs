public class ReconciliationResult<A, B>  where A : class where B : class {
    public List<ReconciliationIssue<A, B>> Issues { get; set; }

    public ReconciliationResult() {
        Issues = new List<ReconciliationIssue<A, B>>();
    }

    public void AddIssue(ReconciliationIssue<A, B> issue) {
        Issues.Add(issue);
    }
}