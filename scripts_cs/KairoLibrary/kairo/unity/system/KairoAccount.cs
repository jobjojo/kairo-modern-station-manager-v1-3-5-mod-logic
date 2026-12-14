using System;
using System.Collections;

namespace kairo.unity.system;

public class KairoAccount
{
	private const string PREF_USROBJID = "USR_OBJ_ID";

	private const string PREF_KEY = "KEY";

	private static string userObjectId_;

	private static Exception error_;

	private const string ENC_KEY_0 = "0";

	private const string ENC_KEY_1 = "1";

	private const string ENC_KEY_2 = "2";

	private const string ENC_KEY_3 = "3";

	private const string ENC_KEY_4 = "4";

	private const string ENC_PID_ERR_01 = "E101";

	private const string ENC_PID_ERR_02 = "E102";

	private const string ENC_USRID_ERR_01 = "E111";

	private const string ENC_FRIID_ERR_01 = "E121";

	private const string ENC_FRIID_ERR_02 = "E122";

	internal static bool IsOpendLoginPage { get; private set; }

	private static string Key => null;

	public static string UserObjectId => null;

	public static bool IsLogined => false;

	private static void UpdateUserObjectId()
	{
	}

	private static IEnumerator UpdUsrObjIdFromSrv()
	{
		return null;
	}

	public static bool OpenLoginPage()
	{
		return false;
	}

	private static IEnumerator OpenLoginPageCoroutine()
	{
		return null;
	}

	internal static void Resume()
	{
	}
}
