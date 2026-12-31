using ProperVersion;
using StatusHud;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;

namespace StatusHudAddonExample;

public class StatusHudAddonExampleSystem : ModSystem
{
    public const string Domain = "statushudaddonexample";

    // Required. You'll need this to send some data over to Status HUD. Keep it unique.
    private const string EventId = $"{Domain}-example";

    private readonly string[]
        ElementOptionArray =
            ["0base", "1base"]; // Optional. You only need this if you want to set options for your element.

    private readonly TreeAttribute tree = new(); // Required. You'll need this to send some data over to Status HUD.

    private ICoreClientAPI capi = null!;

    private bool isBase0 = true;
    private long slowListenerId;
    public override bool ShouldLoad(EnumAppSide side)
    {
        return side == EnumAppSide.Client;
    }

    // Status HUD only works on client side
    public override void StartClientSide(ICoreClientAPI api)
    {
        api.Logger.Notification("Starting Status HUD Addon Example");
        capi = api;

        // This is the entry point to talk to Status HUD. If Status HUD doesn't exist, the rest of the code will safely skip over this.
        // Make sure whatever code you place in here is sent to Status HUD *before* the player joins the world (before or during the IsPlayerReady Event).
        if (api.ModLoader.IsModEnabled("statushudcont"))
        {
            // If the player has a version of Status HUD older than 5.0.0, the game will crash.
            SemVer statusHudVer = SemVer.Parse(api.ModLoader.GetMod("statushudcont").Info.Version);
            SemVer minVer = new(5, 0, 0, "rc.1");

            if (statusHudVer >= minVer)
            {
                api.Logger.Notification("Found Compatible Status HUD Version!");
                SetupStatusHudElement(api);
            }
            else
            {
                api.Logger.Warning($"Got Status HUD Version {statusHudVer}, expected at least {minVer}");
            }
        }

        api.Logger.Notification("Started Status HUD Addon Example");
    }

    private void SetupStatusHudElement(ICoreClientAPI capi)
    {
        StatusHudSystem system = capi.ModLoader.GetModSystem<StatusHudSystem>();

        const string elementName = "example"; // Required. Used internally for translating the text.

        // Required. "icon" is what you'll use to change the icon of the element.
        // The string "slot_select" is the name of the png file in the mods assets/ directory.
        // This can also be changed when the element is already loaded.
        tree["icon"] = new StringAttribute("slot_select");

        // Optional. Used to hide the element's icon for whatever reason. Defaults to "true" is not specified.
        // Note that if you set it to false, you'll also need to hide the text as well (set text to "").
        tree["active"] = new BoolAttribute(true);

        // Optional. Used to specify the colour of the text. Can be changed when the element is already loaded.
        Vec4f color = new(0.85f, 0.44f, 0.15f, 1);
        tree["color"] = new FloatArrayAttribute([color.R, color.G, color.B, color.A]);

        // Required. This is the function that actually adds your element to Status HUD. It required the following arguments:
        // - modDomain: Your mod's domain. Used to help keep your elements unique from other mods.
        // - elementName: The internal name of your element. Don't add '.' to the name else things will break.
        // - eventName: This is the ID of the event you've set up to send data to your element once it has been created.
        // Optionally, you can also specify the following:
        // - optionArray: Specify the selection options for the element. Make sure there is 2 or more items in the array.
        // - optionIndex: What index should be specified by default in the array. Defaults as index 0.
        system.AddElement(Domain, elementName, EventId, ElementOptionArray);

        // Optional. If you are wanting different options in your element, this is what you'll need to get the selected value.
        capi.Event.RegisterEventBusListener(HandleListener,
            filterByEventName: $"shud_{Domain}.{elementName}_callback");

        capi.Logger.VerboseDebug($"[{Domain}] Listening for event \"shud_{Domain}.{elementName}_callback\".");
        slowListenerId = capi.Event.RegisterGameTickListener(EverySecond, 1000);
    }

    // Instead of Status HUD using its own Tick() function, you'll have to calculations within your mod, and send it to Status HUD.
    // Status HUD runs its Tick() function every second (100 milliseconds for some elements), which is seen below.
    // However, you can do your push event anywhere in your code, even if Status HUD isn't loaded.
    private void EverySecond(float dt)
    {
        int slotNum = capi.World.Player.InventoryManager.ActiveHotbarSlotNumber;

        if (!isBase0) slotNum++;

        // Required. This is what you'll need to update your text on your element.
        tree["text"] = new StringAttribute(slotNum.ToString());
        capi.Event.PushEvent(EventId, tree);
    }

    // This is used to handle any data Status HUD sends back to you.
    private void HandleListener(string eventName, ref EnumHandling handling, IAttribute data)
    {
        capi.Logger.VerboseDebug($"[{Domain}] got event from {eventName}");
        int optionIndex = (int)data.GetValue();

        isBase0 = ElementOptionArray[optionIndex] == ElementOptionArray[0];
    }

    public override void Dispose()
    {
        base.Dispose();

        capi.Event.UnregisterGameTickListener(slowListenerId);
        capi.Event.UnregisterEventBusListener(HandleListener);
    }
}