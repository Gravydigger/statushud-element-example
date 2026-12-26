using StatusHud;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;

namespace StatusHudAddonExample;

public class StatusHudAddonExampleSystem : ModSystem
{
    public const string Domain = "statushudexamplemod";

    private readonly string[] ElementOptionArray = ["0base", "1base"];
    private readonly TreeAttribute tree = new();
    private ICoreClientAPI capi = null!;
    private bool isBase0 = true;
    private long slowListenerId;
    public override bool ShouldLoad(EnumAppSide side)
    {
        return side == EnumAppSide.Client;
    }

    // Status Hud only works on client side
    public override void StartClientSide(ICoreClientAPI api)
    {
        api.Logger.Notification("Starting Status Hud Example Mod");
        capi = api;

        if (api.ModLoader.IsModEnabled("statushudcont"))
        {
            api.Logger.Notification("Found Status Hud!");
            SetupStatusHudElement(api);
        }
        else
        {
            api.Logger.Notification("Didn't find Status Hud");
        }
    }

    private void SetupStatusHudElement(ICoreClientAPI capi)
    {
        StatusHudSystem system = capi.ModLoader.GetModSystem<StatusHudSystem>();

        string element_name = "example";

        tree["icon"] = new StringAttribute("slot_select");

        // Make sure your element is sent to Status Hud *before* the player joins the world (before or during the IsPlayerReady Event).
        system.AddElement(Domain, element_name, "example_shud", ElementOptionArray);
        slowListenerId = capi.Event.RegisterGameTickListener(EverySecond, 1000);
        capi.Event.RegisterEventBusListener(HandleListener,
            filterByEventName: $"shud_{Domain}.{element_name}_callback");

        capi.Logger.VerboseDebug($"[{Domain}] Listening for event \"shud_{Domain}.{element_name}_callback\".");
    }

    private void EverySecond(float dt)
    {
        int slotNum = capi.World.Player.InventoryManager.ActiveHotbarSlotNumber;

        if (!isBase0) slotNum++;

        tree["text"] = new StringAttribute(slotNum.ToString());
        capi.Event.PushEvent("example_shud", tree);
    }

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