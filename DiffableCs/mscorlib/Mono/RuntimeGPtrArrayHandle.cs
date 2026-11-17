namespace Mono;

[DefaultMember("Item")]
internal struct RuntimeGPtrArrayHandle
{
	private GPtrArray* value; //Field offset: 0x0

	internal nint Item
	{
		 get { } //Length: 4
	}

	internal int Length
	{
		 get { } //Length: 24
	}

	internal RuntimeGPtrArrayHandle(nint ptr) { }

	internal static void DestroyAndFree(ref RuntimeGPtrArrayHandle h) { }

	internal nint get_Item(int i) { }

	internal int get_Length() { }

	private static void GPtrArrayFree(GPtrArray* value) { }

	internal nint Lookup(int i) { }

}

