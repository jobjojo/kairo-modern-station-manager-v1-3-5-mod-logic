using ext.util;

namespace data;

public class MailData : BaseData
{
	public const int TypeReport = 0;

	public const int TypeResearch = 1;

	public const int TypeNews = 2;

	public const int TypeEnd = 3;

	public static readonly string[] MailStrs;

	public const int CategoryAddFloor = 0;

	public const int CategoryResearchReport = 1;

	public const int CategoryResearchComplete = 2;

	public const int CategoryGeneral = 3;

	public const int FLAG_READ_DELETE = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public string name_;

	public int type_;

	public int category_;

	public int chara_;

	public int[][] script_;

	public string text_;

	public string popup_;

	public int state_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}
}
