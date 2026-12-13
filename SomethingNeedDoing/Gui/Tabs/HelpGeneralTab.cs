using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using ECommons.ImGuiMethods;
using SomethingNeedDoing.Managers;

namespace SomethingNeedDoing.Gui.Tabs;

public static class HelpGeneralTab
{
    public static void DrawTab()
    {
        using var child = ImRaii.Child(nameof(HelpGeneralTab));
        ImGuiUtils.Section(P.Name, () =>
        {
            ImGui.TextWrapped(TcLoc.T($"{P.Name} is an expansion of the native macro system, with smart helpers, additional commands and modifiers, and unlimited macros."));
            ImGui.TextWrapped(TcLoc.T("It also supports scripting with Lua, so you can write macros that are more complex than the native system can handle."));
        });

        ImGuiUtils.Section(TcLoc.T("Status Monitoring"), () =>
        {
            ImGui.TextWrapped(TcLoc.T("That status window shows all currently running macros and their current state"));
            ImGui.Spacing();

            ImGuiEx.Text(ImGuiColors.DalamudOrange, TcLoc.T("Macro States"));
            ImGui.BulletText(TcLoc.T("Ready: Macro has been loaded but hasn't started running"));
            ImGui.BulletText(TcLoc.T("Running: Macro is currently executing"));
            ImGui.BulletText(TcLoc.T("Paused: Macro execution has been temporarily stopped"));
            ImGui.BulletText(TcLoc.T("Completed: Macro has finished execution"));
            ImGui.BulletText(TcLoc.T("Failed: Macro encountered an error during execution"));
        });

        ImGuiUtils.Section(TcLoc.T("Trigger Events"), () =>
        {
            ImGui.TextWrapped(TcLoc.T("Macros can be configured to trigger automatically based on specific game events:"));
            Enum.GetNames<TriggerEvent>().Each(name => ImGui.BulletText(name));

            ImGui.TextWrapped(TcLoc.T("Lua macros can also be configured to have individual functions trigger automatically (provided the script was already running)."));
            ImGui.TextWrapped(TcLoc.T($"Any function that begins with the name of a TriggerEvent will be registered in the {nameof(TriggerEventManager)} when the script is started."));
            ImGui.TextWrapped(TcLoc.T($"For {TriggerEvent.OnAddonEvent} specifically, the event name must be followed by the addon name and event type, such as"));
            ImGui.SameLine();
            ImGuiEx.Text(ImGuiColors.DalamudOrange, TcLoc.T("OnAddonEvent_SelectYesno_PostSetup"));
        });

        ImGuiUtils.Section(TcLoc.T("Macro Metadata"), () =>
        {
            ImGuiEx.Text(ImGuiColors.DalamudOrange, TcLoc.T("General"));
            ImGui.TextWrapped(TcLoc.T("Macros can be configured with metadata to provide specific configurations to the framework regarding macro execution."));
            ImGui.TextWrapped(TcLoc.T("The metadata can be edited in the Macros Settings section when a macro is selected in the library."));
            ImGui.TextWrapped(TcLoc.T("The metadata can be written to the file using the button provided in the above section. This is crucial for macros stored remotely (i.e. github) for the framework to know what settings to use when they're imported"));

            ImGuiEx.Text(ImGuiColors.DalamudOrange, TcLoc.T("Dependencies and conflicts"));
            ImGui.TextWrapped(TcLoc.T("Macros can also be configured to require other plugins to run, and a message will be printed if the requirement is not met."));
            ImGui.TextWrapped(TcLoc.T("Similiarly, macros can be configured to disable other plugins while running, though this requires plugins to be pre-defined in the framework to support this."));
            ImGui.TextWrapped(TcLoc.T("Like plugin dependencies, macros can support relying on other macros, whether they're local (already loaded into snd) or remote (i.e. github)"));
        });

        ImGuiUtils.Section(TcLoc.T("Git Integration"), () =>
        {
            ImGui.TextWrapped(TcLoc.T("Macros can now be connected to a github url and auto converted into a \"Git Macro\""));
            ImGui.TextWrapped(TcLoc.T("Git macros support auto updating when a new version is released (checked on startup), and going between versions via the version history modal (found in the Macro Settings section)"));
            ImGui.TextWrapped(TcLoc.T("A macro is automatically identified as a git macro when it has a repository url in its metadata. To convert a git macro back into a local macro, simply wipe the url or click the Reset Git Data button in the settings"));
        });
    }
}
