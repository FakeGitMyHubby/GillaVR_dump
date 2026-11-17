namespace System.Reflection;

internal sealed class SignaturePointerType : SignatureHasElementType
{

	public sealed override bool IsSZArray
	{
		 get { } //Length: 8
	}

	public sealed override bool IsVariableBoundArray
	{
		 get { } //Length: 8
	}

	protected sealed override string Suffix
	{
		 get { } //Length: 64
	}

	internal SignaturePointerType(SignatureType elementType) { }

	public sealed override bool get_IsSZArray() { }

	public sealed override bool get_IsVariableBoundArray() { }

	protected sealed override string get_Suffix() { }

	public sealed override int GetArrayRank() { }

	protected sealed override bool IsArrayImpl() { }

	protected sealed override bool IsByRefImpl() { }

	protected sealed override bool IsPointerImpl() { }

}

