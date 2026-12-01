namespace System.Collections;

internal sealed class CompatibleComparer : IEnumerable<TElement>
{
	private readonly IHashCodeProvider _hcp; //Field offset: 0x10
	private readonly IComparer _comparer; //Field offset: 0x18

	internal IComparer Comparer
	{
		 get { } //Length: 8
	}

	internal IHashCodeProvider HashCodeProvider
	{
		 get { } //Length: 8
	}

	internal CompatibleComparer(IHashCodeProvider hashCodeProvider, IComparer comparer) { }

	public int Compare(object a, object b) { }

	public bool Equals(object a, object b) { }

	internal IComparer get_Comparer() { }

	internal IHashCodeProvider get_HashCodeProvider() { }

	public int GetHashCode(object obj) { }

}

