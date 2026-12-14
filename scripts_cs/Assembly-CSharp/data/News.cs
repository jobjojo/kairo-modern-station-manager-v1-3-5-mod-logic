using ext.util;

namespace data;

public class News : BaseData
{
	public int type_;

	public string title_;

	public string text_;

	public override void Load(StringArrayStream sa)
	{
	}
}
