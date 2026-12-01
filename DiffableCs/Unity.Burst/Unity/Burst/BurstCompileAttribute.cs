namespace Unity.Burst;

public class BurstCompileAttribute : Attribute
{
	private FloatMode <FloatMode>k__BackingField; //Field offset: 0x10
	private FloatPrecision <FloatPrecision>k__BackingField; //Field offset: 0x14
	internal Nullable<bool> _compileSynchronously; //Field offset: 0x18
	internal Nullable<bool> _debug; //Field offset: 0x1A
	internal Nullable<bool> _disableSafetyChecks; //Field offset: 0x1C
	internal Nullable<bool> _disableDirectCall; //Field offset: 0x1E
	private OptimizeFor <OptimizeFor>k__BackingField; //Field offset: 0x20
	private string[] <Options>k__BackingField; //Field offset: 0x28

	public bool CompileSynchronously
	{
		 get { } //Length: 108
		 set { } //Length: 104
	}

	public bool Debug
	{
		 get { } //Length: 108
		 set { } //Length: 104
	}

	public bool DisableDirectCall
	{
		 get { } //Length: 108
		 set { } //Length: 104
	}

	public bool DisableSafetyChecks
	{
		 get { } //Length: 108
		 set { } //Length: 104
	}

	public FloatMode FloatMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FloatPrecision FloatPrecision
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public OptimizeFor OptimizeFor
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string[] Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal BurstCompileAttribute(string[] options) { }

	public BurstCompileAttribute() { }

	public BurstCompileAttribute(FloatPrecision floatPrecision, FloatMode floatMode) { }

	public bool get_CompileSynchronously() { }

	public bool get_Debug() { }

	public bool get_DisableDirectCall() { }

	public bool get_DisableSafetyChecks() { }

	public FloatMode get_FloatMode() { }

	public FloatPrecision get_FloatPrecision() { }

	public OptimizeFor get_OptimizeFor() { }

	internal string[] get_Options() { }

	public void set_CompileSynchronously(bool value) { }

	public void set_Debug(bool value) { }

	public void set_DisableDirectCall(bool value) { }

	public void set_DisableSafetyChecks(bool value) { }

	public void set_FloatMode(FloatMode value) { }

	public void set_FloatPrecision(FloatPrecision value) { }

	public void set_OptimizeFor(OptimizeFor value) { }

	internal void set_Options(string[] value) { }

}

