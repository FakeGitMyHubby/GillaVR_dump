namespace JetBrains.Annotations;

[Flags]
public enum CollectionAccessType : int
{
	None = null,
	Read = null,
	ModifyExistingContent = null,
	UpdatedContent = null,
}

