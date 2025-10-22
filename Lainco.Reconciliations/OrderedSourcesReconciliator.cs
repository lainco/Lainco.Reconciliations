using System.Formats.Asn1;

public class SortableReconciliator<A, B> : ItemsWithStateReconciliator<A, B> where A : class, IComparable<A>, IComparable<B> where B : class, IComparable<B>, IComparable<A> {
    public override ReconciliationResult<A, B> Reconcile(IEnumerable<A> a, IEnumerable<B> b, Func<A, B, bool> areSameState) {
        var result = new ReconciliationResult<A, B>();
        while (a.Any() || b.Any()) {
            if (!a.Any()) {
                result.AddIssue(new ReconciliationIssue<A, B>(null, b.First()));
                b = MoveNext(b);
            }
            else if (!b.Any()) {
                result.AddIssue(new ReconciliationIssue<A, B>(a.First(), null));
                a = MoveNext(a);
            }
            else if (a.First().CompareTo(b.First()) < 0) {
                result.AddIssue(new ReconciliationIssue<A, B>(a.First(), null));
                a = MoveNext(a);
            } else if (a.First().CompareTo(b.First()) > 0) {
                result.AddIssue(new ReconciliationIssue<A, B>(null, b.First()));
                b = MoveNext(b);
            } else  {
                if (!areSameState(a.First(), b.First()))
                    result.AddIssue(new ReconciliationIssue<A, B>(a.First(), b.First()));
                a = MoveNext(a);
                b = MoveNext(b);
            }
        }
        return result;
    }

    public IEnumerable<T> MoveNext<T>(IEnumerable<T> source) where T : class, IComparable<T> {
        var previous = source.First();
        source = source.Skip(1);
        if (source.Any() && previous.CompareTo(source.First()) >= 0) {
            throw new Exception("Source is not ordered");
        }
        return source;
    }
}