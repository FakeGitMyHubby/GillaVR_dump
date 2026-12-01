namespace Unity.Properties;

public abstract class ConcreteTypeVisitor : T
{

	protected ConcreteTypeVisitor() { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TElement> properties, ref TElement container) { }

	protected abstract void VisitContainer(ref TSet container) { }

}

