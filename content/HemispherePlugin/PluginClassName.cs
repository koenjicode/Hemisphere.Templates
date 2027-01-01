// The plugin's name, description and version are in MyHemispherePlugin.csproj.

namespace PluginNamespaceName;

/// <summary>The plugin. Hemisphere creates it and calls <see cref="OnLoad"/>.
/// The services (MainMenu, Modal, Log) come with <see cref="HemispherePlugin"/>.</summary>
// You can delay when your plugin loads with attributes, such as [LoadWhen(GameState.MainMenuReached)].
public sealed class PluginClassName : HemispherePlugin
{
    // Type "override" in this class to see the other methods, such as OnUpdate.
    // Runs when the plugin starts or is enabled.
    protected override void OnLoad()
    {
        Log.Info($"{Plugin.Name} loaded.");

        MainMenu.AddEntry(MainMenuTabId.Offline, "MyHemispherePlugin", ShowHello);
    }

    // Runs when the plugin is disabled.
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
