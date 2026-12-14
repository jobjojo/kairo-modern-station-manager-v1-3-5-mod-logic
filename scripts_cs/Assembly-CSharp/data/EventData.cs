using ext.util;
using java.io;

namespace data;

public class EventData : BaseData
{
	public const int FLAG_IOS_UNSUPPORTED = 1;

	public const int EVENT_TYPE_GET_MONEY = 0;

	public const int EVENT_TYPE_GET_COIN = 1;

	public const int EVENT_TYPE_GET_POINT = 2;

	public const int EVENT_TYPE_GET_TRAIN = 3;

	public const int EVENT_TYPE_GET_CHIP = 4;

	public const int EVENT_TYPE_GET_ITEM = 5;

	public static readonly int[] GET_EVENT_MESSAGES;

	public byte onceLimit_;

	public int[][] termScript_;

	public int[][] execScript_;

	public int execNum_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public override void SerializeShare(OutputStream stream)
	{
	}

	public override void DeserializeShare(InputStream stream)
	{
	}
}
