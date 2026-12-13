using ECommons.ImGuiMethods;

namespace SomethingNeedDoing.Gui.Tabs;

[RegisterSingleton, AutoConstruct]
public partial class HelpTab
{
    private readonly HelpLuaTab _luaTab;
    private readonly HelpCliTab _cliTab;
    private readonly HelpCommandsTab _commandsTab;

    public void Draw()
    {
        ImGuiEx.EzTabBar("Tabs",
            (TcLoc.L("General"), HelpGeneralTab.DrawTab, null, false),
            (TcLoc.L("Commands"), _commandsTab.DrawTab, null, false),
            (TcLoc.L("Lua"), _luaTab.DrawTab, null, false),
            (TcLoc.L("Cli"), _cliTab.DrawTab, null, false),
            (TcLoc.L("Clicks"), HelpClicksTab.DrawTab, null, false),
            (TcLoc.L("Keys & Sends"), HelpKeysTab.DrawTab, null, false));
    }
}
