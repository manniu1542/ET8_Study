using MemoryPack;

namespace ET
{
	[ComponentOf(typeof(LSWorld))]
	[MemoryPackable]
	public partial class LSPlayerComponent: LSEntity, IAwake, ISerializeToEntity,IDestroy
	{
	}
}