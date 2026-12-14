using ext.util;

namespace data;

public class CharaEventData : BaseData
{
	public static readonly int[] EVENT_LEVELS;

	public int[][][] script_;

	public override void Load(StringArrayStream sa)
	{
	}

	public string GetEventText(int index)
	{
		return null;
	}

	public static void ExecEvent(int level, int eventId, int charaId)
	{
	}

	private static int[][] CreateScriptAppend(int[][] script, int charaId)
	{
		return null;
	}
}
