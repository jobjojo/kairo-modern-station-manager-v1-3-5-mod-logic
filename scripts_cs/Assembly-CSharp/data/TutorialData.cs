using ext.util;
using java.io;

namespace data;

public class TutorialData : BaseData
{
	public const int TARGET_TYPE_NONE = 0;

	public const int TARGET_TYPE_MENU = 1;

	public const int TARGET_TYPE_FEVER = 2;

	public const int TARGET_TYPE_FLOOR_BUTTON = 3;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_SUSPENDED = 2;

	public const int STATE_COMPLETED = 3;

	public string explain_;

	public int[][] findTermScript_;

	public int[][] endTermScript_;

	public int targetType_;

	public int targetSubject_;

	public int state_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public override void SerializeShare(OutputStream stream)
	{
	}

	public override void DeserializeShare(InputStream stream)
	{
	}
}
