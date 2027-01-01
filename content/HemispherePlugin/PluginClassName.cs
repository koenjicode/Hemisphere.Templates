// The plugin's name, description and version are in the project file, MyHemispherePlugin.csproj. In Rider, select the project and
// press F4 to open it. In Visual Studio, double-click the project.

namespace PluginNamespaceName;

/// <summary>The plugin. Hemisphere creates it and calls <see cref="OnLoad"/>. The services (MainMenu, Modal, Log and the others)
/// come with <see cref="HemispherePlugin"/>.</summary>
// You can delay when this runs with attributes, such as [LoadWhen(GameState.MainMenuReached)].
public sealed class PluginClassName : HemispherePlugin
{
    // Type "override" in this class to see the other methods, such as OnUpdate.
    // Runs when the plugin starts.
    protected override void OnLoad()
    {
        Log.Info($"{Plugin.Name} loaded.");

        MainMenu.AddEntry(MainMenuTabId.Offline, "MyHemispherePlugin", ShowHello);
    }

    // Runs when the plugin is turned off or reloaded.
    protected override void OnUnload()
    {
    }

    // Runs when the player chooses the menu entry.
    private async Task ShowHello()
    {
        await Modal.ShowMessage("Hello from MyHemispherePlugin!");
        Log.Info("The message was closed.");
    }
}
