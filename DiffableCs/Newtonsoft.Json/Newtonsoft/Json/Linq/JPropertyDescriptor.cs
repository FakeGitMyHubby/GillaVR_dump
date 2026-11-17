namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
public class JPropertyDescriptor : PropertyDescriptor
{

	public override Type ComponentType
	{
		 get { } //Length: 96
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
	}

	protected override int NameHashCode
	{
		 get { } //Length: 8
	}

	public override Type PropertyType
	{
		 get { } //Length: 48
	}

	public JPropertyDescriptor(string name) { }

	public override bool CanResetValue(object component) { }

	private static JObject CastInstance(object instance) { }

	public override Type get_ComponentType() { }

	public override bool get_IsReadOnly() { }

	protected override int get_NameHashCode() { }

	public override Type get_PropertyType() { }

	[NullableContext(2)]
	public override object GetValue(object component) { }

	public override void ResetValue(object component) { }

	[NullableContext(2)]
	public override void SetValue(object component, object value) { }

	public override bool ShouldSerializeValue(object component) { }

}

