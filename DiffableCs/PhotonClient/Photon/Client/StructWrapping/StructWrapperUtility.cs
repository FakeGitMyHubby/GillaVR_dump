namespace Photon.Client.StructWrapping;

[Extension]
public static class StructWrapperUtility
{

	[Extension]
	public static void BoxAll(PhotonHashtable table, bool recursive = null) { }

	[Extension]
	public static T DisconnectPooling(T table) { }

	[Extension]
	public static T Get(PhotonHashtable table, byte key) { }

	[Extension]
	public static T Get(object obj) { }

	[Extension]
	public static Type GetWrappedType(object obj) { }

	[Extension]
	public static bool IsType(object obj) { }

	[Extension]
	public static List<object> ReleaseAllWrappers(List<object> collection) { }

	[Extension]
	public static object[] ReleaseAllWrappers(object[] collection) { }

	[Extension]
	public static PhotonHashtable ReleaseAllWrappers(PhotonHashtable table) { }

	[Extension]
	public static bool TryGetValue(PhotonHashtable table, byte key, out T value) { }

	[Extension]
	public static bool TryGetValue(PhotonHashtable table, object key, out T value) { }

	[Extension]
	public static bool TryUnwrapValue(PhotonHashtable table, byte key, out T value) { }

	[Extension]
	public static bool TryUnwrapValue(PhotonHashtable table, object key, out T value) { }

	[Extension]
	public static T Unwrap(PhotonHashtable table, byte key) { }

	[Extension]
	public static T Unwrap(object obj) { }

	[Extension]
	public static T Unwrap(PhotonHashtable table, object key) { }

	[Extension]
	public static StructWrapper<byte> Wrap(byte value) { }

	[Extension]
	public static StructWrapper<T> Wrap(T value) { }

	[Extension]
	public static StructWrapper<T> Wrap(T value, bool persistant) { }

	[Extension]
	public static StructWrapper<bool> Wrap(bool value) { }

}

