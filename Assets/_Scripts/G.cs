
public static class G
{
    public static SoundManager SoundManager;
    public static SaveManager SaveManager;
    public static GameLoader GameLoader;
    public static LocalizationManager LocalizationManager;
    public static Settings Settings;
    public static Inventory Inventory;
    public static CustomPlayerInput Input;
    public static GameManager Game;
    public static ControlManager Control;
    public static CurrencyManager Currency;

    public static PlayerStatManager PlayerStatManager;

    public static bool IsPaused;

    // End-of-run screens and in-game overlays both own player input.
    public static bool CanPlay => !IsPaused && Control && !Control.CursorActive;

    public static EffectsControllerTimedUI EffectsControllerTimedUI;

}
