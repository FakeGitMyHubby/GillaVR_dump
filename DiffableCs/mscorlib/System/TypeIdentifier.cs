namespace System;

internal interface TypeIdentifier : IComparer<T>, T
{

	public string InternalName
	{
		 get { } //Length: 0
	}

	public string get_InternalName() { }

}

