namespace UnityEngine.UIElements;

public abstract class CustomBinding : Binding
{

	protected CustomBinding() { }

	protected internal virtual BindingResult Update(in BindingContext context) { }

}

