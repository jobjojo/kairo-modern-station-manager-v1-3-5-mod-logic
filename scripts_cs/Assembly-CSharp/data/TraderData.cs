using ext.util;

namespace data;

public class TraderData : BaseData
{
	public static readonly string[] TYPE_NAMES;

	public string name_;

	public int rank_;

	public int type_;

	public int chara_;

	public int[] params_;

	public int townLevel_;

	public int chipQuality_;

	public string explain_;

	public override void Load(StringArrayStream sa)
	{
	}
}
