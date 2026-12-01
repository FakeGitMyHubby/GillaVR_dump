namespace UnityEngine.InputSystem.Utilities;

internal static class MiscHelpers
{
	public struct BitRegion
	{
		public uint bitOffset; //Field offset: 0x0
		public uint sizeInBits; //Field offset: 0x4

		public bool isEmpty
		{
			 get { } //Length: 16
		}

		public BitRegion(uint bitOffset, uint sizeInBits) { }

		public BitRegion(uint byteOffset, uint bitOffset, uint sizeInBits) { }

		public bool get_isEmpty() { }

		public BitRegion Overlap(BitRegion other) { }

	}


	public static IEnumerable<TKey> EveryNth(IEnumerable<TKey> enumerable, int n, int start = null) { }

	public static TValue GetValueOrDefault(Dictionary<TValue, TValue> dictionary, TValue key) { }

	public static int IndexOf(IEnumerable<TValue> enumerable, TValue value) { }

}

