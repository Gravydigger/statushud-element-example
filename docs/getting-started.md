# Getting Starting
Before creating an element, there are a couple of things you need to consider prior to starting:

## Experience level & IDE
This guide assumes you already know the following:
- You have a basic understanding of C#
- You have an IDE already set up
- You have created a directory Dependants/ with the _Status HUD Continued_ `.dll` included
- You are able to compile and run this example mod without issues

If you are unable to do any of the following, please refer to the [Vintage Story Wiki](https://wiki.vintagestory.at/Special:MyLanguage/Modding:Getting_Started) for assistance.

## Licenses & Permission
As of writing, both this mod & _Status HUD Continued_ are licensed under CC-BY-4.0.
- If the element you are making refers to code from the base game, or a mod you are an author of, then you are in the clear. Just remember to provide credit!
- If you are referring to code from someone _else's_ mod, ensure you have checked the mods license AND/OR been given permission from the mod author.

## Dependency
By following this documentation, you'll be able to hook into _Status HUD Continued_ as a soft dependency to create your element. If _Status HUD Continued_ isn't loaded, then your mod should function as normal. 

---

If you are able to follow the above, then we can get into the fun stuff!

# Creating A Custom Element
At the end of this documentation, you should be able to get something like the following:
![example-element.png](./assets/example-element.png)

## The Element Code
See [system.cs](https://github.com/Gravydigger/statushud-element-example/blob/main/StatusHudAddonExample/system.cs).
This `.cs` file create the appropriate methods to hook into _Status HUD Continued_. You can make as many elements as you wish.

First, it adds a new element to _Status HUD Continued_ to be instantiated then the player calls it. It then creates the appropriate attributes to send to the element via events.

### Creating the Element
The interface is as follows:
```csharp
void AddElement(string modDomain, string elementName, string eventName, string[] optionArray = null, int optionIndex = 0)
```
Where:
- modDomain: Your mod's domain. Used to help keep your elements unique from other mods.
- elementName: The internal name of your element. Don't add `.` to the name else things will break.
- eventName: This is the ID of the event you've set up to send data to your element once it has been created.
Optionally, you can also specify the following:
- optionArray: Specify the selection options for the element. Make sure there is 2 or more items in the array.
- optionIndex: What index should be specified by default in the array. Defaults as index 0.

### Updating the Element

For sending stuff to _Status HUD Continued_, the following is currently supported at the time of writing. Note that these can be updated at any time:

|Name|Attribute Type|Purpose|
|-|-|-|
|`icon`|`StringAttribute`|Update the icon on the element.|
|`text`|`StringAttribute`| Update the text on the element.|
|`color`|`FloatArrayAttribute`|Specify the text colour. Can be RBG or RGBA.|
|`active`|`BoolAttribute`|Specify if the element is active or not. Note that you'll need to hide the text manually (text = "")|

You'll want to update the `icon` and `text` fairly quickly, as the default element used is a placeholder that will indicate to the player that something is probably broken.

### Getting Back Events

If you've specified a `string[] optionArray`, you'll also get data back from _Status HUD Continued_ specifying the index of what option has been selected as an `int`
You can then used this to update the text or icon accordingly.

## The Assets Folder
The following files and directories _**MUST**_ be included with your mod:
```
assets
└── statushudcont
    ├── lang
    │   ├── en.json
    │   └─ ...
    └── textures
        ├── <texture>.png
        └─ ...
```
_Status HUD Continued_ looks for files under the `statushudcont` domain and process them internally

### Language Files
_Status HUD Continued_ uses your mods specified mod domain and element separated by a `.` name to dynamically parse the language files, such as below:
```json
{
  "statushudexamplemod.example-name": "Example",
  "statushudexamplemod.example-desc": "An example element to show a proof of concept"
}
```
This is the minimum needed for a single element.

If you have multiple options for your element, you'll need to add the following as well:
```json
{
  "statushudexamplemod.example-opt-text": "Base",
  "statushudexamplemod.example-opt-tooltip": "Pick if the text should be zero based or one based.",
  "statushudexamplemod.example-opt-1": "Zero Based",
  "statushudexamplemod.example-opt-2": "One Based"
}
```
Note that `"example-opt-1"` starts at `1`, and can go up to `n` as needed.

See [en.json](https://github.com/Gravydigger/statushud-element-example/blob/main/StatusHudAddonExample/assets/statushudcont/lang/en.json) for a more up-to-date example.

### Texture Files & Text
To maintain visual consistency with _Status HUD Continued_, each file is 64x64, with each texture is limited to the 48x48 centre most pixels, with the remaining space used for a 'shadow'.
The shadow is achieved using [GIMP](https://www.gimp.org/downloads/) by creating a black version of the texture layer underneath, with a Gaussian blur filter applied with 3.0 strength.

Text colour and opacity can be dynamically changed, as see [here](#Updating-the-Element). It will used the default colour if none is specified

**NOTE:** The colour and opacity of the icon is baked into the file.

# Conclusion

And there you have it! A custom _Status HUD Continued_ element.

If you wish to improve this documentation, feel free to raise an issue or contact me on the Vintage Story Discord.