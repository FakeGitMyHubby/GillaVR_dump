namespace UnityEngineInternal;

[AttributeUsage(64)]
public class TypeInferenceRuleAttribute : Attribute
{
	private readonly string _rule; //Field offset: 0x10

	public TypeInferenceRuleAttribute(TypeInferenceRules rule) { }

	public TypeInferenceRuleAttribute(string rule) { }

	public override string ToString() { }

}

