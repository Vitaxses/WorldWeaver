# WorldWeaver
Library for mods to easily help create custom rooms, items, tools and achievements.

## Usage (For Developers)
Add the following line to your .csproj:

`<PackageReference Include="WorldWeaver" Version="0.1.1" />`

The most up to date version number can be seen here: 
https://www.nuget.org/packages/WorldWeaver

WorldWeaver should be added as a BepInEx dependency by putting the following attribute onto your plugin class:

`[BepInDependency(WorldWeaverPlugin.Id)]`

### Custom Rooms (Scenes)
For instructions on creating a custom scene in Unity, see [CustomScene.md](https://github.com/Vitaxses/WorldWeaver/blob/unity/CustomScene.md)

### Custom Items
For instructions on creating custom items in Unity, see [CustomItems.md](https://github.com/Vitaxses/WorldWeaver/blob/unity/CustomItems.md)

Creating a custom item with code:
### Custom Achievements
For instructions on creating custom achievements in Unity, see [Achievements.md](https://github.com/vitaxses/worldweaver/blob/unity/Achievements.md)

Mod side:
### Data Management
If you have custom scenes/anything that needs mod data you can use [WeaverSceneDataHandler](Data/WeaverSceneDataHandler.cs),
which can be accessed with WorldWeaver monobehaviours and FSM actions.

Code example:
```c#
[Serializable]
public class SilksoulSaveData : WeaverSceneDataHandler
{
    public SceneData SceneData = new();

    public bool IsGroalTheGloomyDead
    { 
        get
        {
            var pd = PlayerData.instance;
            return pd.hasSuperJump && !defeatedPilby;
        }
    }

    public bool defeatedPilby = false;

    public override string ModIdentifier => "silksoul";

    public override SceneData? GetSceneData()
    {
        return SceneData;
    }
}
```