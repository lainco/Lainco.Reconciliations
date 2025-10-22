public class ReconciliationIssue<TA, TB> where TA : class where TB : class {
    public TA? A { get; set; }
    public TB? B { get; set; }

    public ReconciliationIssue(TA? a, TB? b)
    {
        this.A = a;
        this.B = b;
    }
}