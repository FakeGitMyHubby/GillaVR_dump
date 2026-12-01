namespace System.ComponentModel;

public interface IRevertibleChangeTracking : IEquatable<T>
{

	public void RejectChanges() { }

}

