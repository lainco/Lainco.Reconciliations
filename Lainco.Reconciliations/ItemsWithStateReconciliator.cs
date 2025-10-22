public abstract class ItemsWithStateReconciliator<A, B> where A:class where B:class{
    public abstract ReconciliationResult<A, B> Reconcile(IEnumerable<A> a, IEnumerable<B> b, Func<A, B, bool> areSameState);
}
