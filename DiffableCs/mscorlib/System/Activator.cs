namespace System;

[ClassInterface(0)]
[ComDefaultInterface(typeof(_Activator))]
[ComVisible(True)]
public sealed class Activator
{

	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture) { }

	public static object CreateInstance(Type type, BindingFlags bindingAttr, Binder binder, object[] args, CultureInfo culture, object[] activationAttributes) { }

	public static object CreateInstance(Type type, object[] args) { }

	public static object CreateInstance(Type type, object[] args, object[] activationAttributes) { }

	public static object CreateInstance(Type type) { }

	public static object CreateInstance(Type type, bool nonPublic) { }

	internal static object CreateInstance(Type type, bool nonPublic, bool wrapExceptions) { }

	public static T CreateInstance() { }

}

