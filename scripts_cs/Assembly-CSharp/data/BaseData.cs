using ext.util;
using java.io;
using main;

namespace data;

public class BaseData
{
	internal static AppData apdat_;

	public int id_;

	public int flag_;

	public bool share_;

	public bool new_;

	public bool deleteNew_;

	static BaseData()
	{
	}

	public bool Check(int bit)
	{
		return false;
	}

	public virtual void Load(StringArrayStream sas)
	{
	}

	public virtual void NewGame()
	{
	}

	public virtual void Share()
	{
	}

	public virtual void Serialize(OutputStream os)
	{
	}

	public virtual void Deserialize(InputStream var_is)
	{
	}

	public void Deserialized()
	{
	}

	public virtual void SerializeShare(OutputStream stream)
	{
	}

	public virtual void DeserializeShare(InputStream stream)
	{
	}
}
