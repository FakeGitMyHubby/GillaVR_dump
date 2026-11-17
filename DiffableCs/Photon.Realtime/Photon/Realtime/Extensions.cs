namespace Photon.Realtime;

[Extension]
public static class Extensions
{
	private static readonly List<object> keysWithNullValue; //Field offset: 0x0

	private static Extensions() { }

	[Extension]
	public static bool Contains(int[] target, int nr) { }

	[Extension]
	public static bool CustomPropKeyTypesValid(PhotonHashtable original, bool NullOrZeroAccepted = null) { }

	[Extension]
	public static bool CustomPropKeyTypesValid(object[] array, bool NullOrZeroAccepted = null) { }

	[Extension]
	public static int GetStableHashCode(string str) { }

	[Extension]
	public static void Merge(PhotonHashtable target, PhotonHashtable addHash) { }

	[Extension]
	public static void MergeStringKeys(PhotonHashtable target, PhotonHashtable addHash) { }

	[Extension]
	public static void MergeValidCustomProperties(PhotonHashtable target, PhotonHashtable addHash) { }

	[Extension]
	public static void StripKeysWithNullValues(PhotonHashtable original) { }

	[Extension]
	public static string ToStringFull(PhotonHashtable origin) { }

	[Extension]
	public static string ToStringFull(List<T> data) { }

	[Extension]
	public static string ToStringFull(byte[] list, int count = null) { }

	[Extension]
	public static string ToStringFull(ArraySegment<byte> segment, int count = null) { }

	[Extension]
	public static string ToStringFull(object[] data) { }

}

