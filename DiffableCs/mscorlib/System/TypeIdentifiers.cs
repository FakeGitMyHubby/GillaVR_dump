namespace System;

internal class TypeIdentifiers
{
	internal abstract class ATypeName : IComparer<U>, T
	{

		public abstract string DisplayName
		{
			 get { } //Length: 0
		}

		protected ATypeName() { }

		public bool Equals(TypeName other) { }

		public override bool Equals(object other) { }

		public abstract string get_DisplayName() { }

		public override int GetHashCode() { }

	}


	internal static TypeIdentifier FromDisplay(string displayName) { }

}

