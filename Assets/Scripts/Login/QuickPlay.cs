using UnityEngine;

// Rules for going straight from launch to gameplay, with no sign-in page or menus.
public static class QuickPlay
{
    private const string LoggedOutKey = "mirror.loggedOut";

    // Set by Log Out, so the next launch shows the Login screen instead of starting a guest.
    public static bool LoggedOut
    {
        get => PlayerPrefs.GetInt(LoggedOutKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(LoggedOutKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    // A guest is only created for someone with no cached session who has not logged out.
    public static bool ShouldStartGuest(bool enabled, bool hasSessionToken, bool loggedOut)
    {
        return enabled && !hasSessionToken && !loggedOut;
    }
}
