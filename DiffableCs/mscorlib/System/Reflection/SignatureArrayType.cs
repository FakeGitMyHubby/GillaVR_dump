namespace System.Reflection;

internal sealed class SignatureArrayType : SignatureHasElementType
{
	private readonly int _rank; //Field offset: 0x20
	private readonly bool _isMultiDim; //Field offset: 0x24

	public sealed override bool IsSZArray
	{
		 get { } //Length: 16
	}

	public sealed override bool IsVariableBoundArray
	{
		 get { } //Length: 8
	}

	protected sealed override string Suffix
	{
		 get { } //Length: 200
	}

	internal SignatureArrayType(SignatureType elementType, int rank, bool isMultiDim) { }

	public sealed override bool get_IsSZArray() { }

	public sealed override bool get_IsVariableBoundArray() { }

	protected sealed override string get_Suffix() { }

	public sealed override int GetArrayRank() { }

	protected sealed override bool IsArrayImpl() { }

	protected sealed override bool IsByRefImpl() { }

	protected sealed override bool IsPointerImpl() { }

}

