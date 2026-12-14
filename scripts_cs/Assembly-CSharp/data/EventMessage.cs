using ext.util;

namespace data;

public class EventMessage : BaseData
{
	public const int EVENT_MSG_CUSTOMER_EVENT = 1;

	public const int EVENT_MSG_NEW_CUSTOMER = 2;

	public const int EVENT_MSG_OPENING = 5;

	public const int EVENT_MSG_BUILDING_LEVEL_UP = 6;

	public const int EVENT_MSG_RANKING_COMPLETE = 7;

	public const int EVENT_MSG_NEW_BUILDING = 8;

	public const int EVENT_MSG_NEW_TRAIN = 9;

	public const int EVENT_MSG_GET_MONEY = 10;

	public const int EVENT_MSG_GET_COIN = 11;

	public const int EVENT_MSG_GET_POINT = 12;

	public const int EVENT_MSG_GET = 13;

	public const int EVENT_MSG_RECRUIT = 14;

	public const int EVENT_MSG_USE_ITEM = 15;

	public const int EVENT_MSG_MOVE = 16;

	public const int EVENT_MSG_CHARA_LEVEL_LIMIT_UP = 18;

	public const int EVENT_MSG_ADD_BUILDING = 19;

	public const int EVENT_MSG_ADD_TRAIN = 20;

	public const int EVENT_MSG_FIND_ROUTE = 21;

	public int type_;

	public string title_;

	public string text_;

	public byte isFullScreen_;

	public override void Load(StringArrayStream sa)
	{
	}
}
