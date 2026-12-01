namespace UnityEngine.Assertions;

public static class Assert
{
	public static bool raiseExceptions; //Field offset: 0x0

	private static Assert() { }

	public static void AreEqual(int expected, int actual) { }

	public static void AreEqual(int expected, int actual, string message) { }

	public static void AreEqual(T expected, T actual, string message, IEqualityComparer<T> comparer) { }

	public static void AreEqual(T expected, T actual, string message) { }

	public static void AreEqual(Object expected, Object actual, string message) { }

	public static void AreEqual(T expected, T actual) { }

	private static void Fail(string message, string userMessage) { }

	public static void IsFalse(bool condition, string message) { }

	public static void IsFalse(bool condition) { }

	public static void IsNotNull(T value) { }

	public static void IsNotNull(T value, string message) { }

	public static void IsNotNull(Object value, string message) { }

	public static void IsNull(T value) { }

	public static void IsNull(T value, string message) { }

	public static void IsNull(Object value, string message) { }

	public static void IsTrue(bool condition, string message) { }

	public static void IsTrue(bool condition) { }

}

