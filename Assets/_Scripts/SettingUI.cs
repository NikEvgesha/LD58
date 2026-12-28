using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingUI : ManagedBehaviour
{
    [SerializeField] InputAction _menuAction;
    CryptUI ui;
    Slider music,sound;

    void Awake()
    {
        if (_menuAction == null || _menuAction.bindings.Count == 0)
            _menuAction = new InputAction("Menu",InputActionType.Button,"<Keyboard>/escape");
    }

    void OnEnable() => _menuAction.Enable();
    void OnDisable() => _menuAction.Disable();

    public void Build(CryptUI screen)
    {
        ui=screen;
        music=Volume("Settings/MusicVolume","note",111,G.Settings.MusicVolume);
        sound=Volume("Settings/SoundVolume","sound",1,G.Settings.SoundVolume);
        ui.Command(ui.Menu,"Resume",0,-151,568,true,ui.Close);
        ui.Command(ui.Menu,"QuitGame",0,-249,568,false,QuitGame);
        if(G.SoundManager.IsReady) SetValues();
        else G.SoundManager.Ready.AddListener(SetValues);
    }

    void OnDestroy()
    {
        if(G.SoundManager) G.SoundManager.Ready.RemoveListener(SetValues);
    }

    Slider Volume(string key,string icon,int y,UnityAction<float> change)
    {
        ui.Pic(ui.Menu,ui.Art.Symbol(icon),-262,y,38,38);
        ui.Caption(ui.Menu,key,-32,y,402,46,33,CryptUI.Ivory,TextAnchor.MiddleLeft);
        var number=ui.Label(ui.Menu,"",218,y,134,46,27,CryptUI.Gold,TextAnchor.MiddleRight,true);
        var root=ui.Node(ui.Menu,icon+" volume",0,y-49,578,52);
        var zone=root.gameObject.AddComponent<Image>();
        zone.color=Color.clear;
        ui.Pic(root,ui.Art.Frame(290,15,"key"),0,0,580,30);
        var rail=ui.Node(root,"Rail",0,0,552,10);
        var fill=ui.Pic(rail,null,0,0,0,0);
        fill.color=CryptArt.Tint(0xe4aa54);
        var handle=ui.Pic(rail,ui.Art.Symbol("jewel"),0,0,54,44);
        var slider=root.gameObject.AddComponent<Slider>();
        slider.targetGraphic=handle;
        slider.fillRect=fill.rectTransform;
        slider.handleRect=handle.rectTransform;
        slider.onValueChanged.AddListener(v=>number.text=Mathf.RoundToInt(100*v)+"%");
        slider.onValueChanged.AddListener(change);
        number.text="0%";
        return slider;
    }

    void SetValues()
    {
        music.value=G.SoundManager.MusicVolume;
        sound.value=G.SoundManager.SoundVolume;
    }

    protected override void PausableUpdate()
    {
        if(_menuAction.triggered) ToggleOpen();
    }
    public void ToggleOpen() => ui.ToggleMenu();

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
