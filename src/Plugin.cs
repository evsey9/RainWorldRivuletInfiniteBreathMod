using System;
using BepInEx;
using BepInEx.Logging;
using System.Security.Permissions;

// Allows access to private members
#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace RivuletInfiniteBreath;

[BepInPlugin("drWoof.RivuletInfiniteBreath", "Rivulet Infinite Breath", "1.0.0")]
partial class Plugin : BaseUnityPlugin
{
    public new static ManualLogSource Logger;
    private static bool IsInit;
    private ModOptions Options;
    
    public Plugin()
    {
        try
        {
            Options = new ModOptions(this, Logger);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex);
        }
    }

    public void OnEnable()
    {
        Logger = base.Logger;
        On.RainWorld.OnModsInit += OnModsInit;
    }

    private void OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);

        if (IsInit) return;
        IsInit = true;

        // Initialize assets, your mod config, and anything that uses RainWorld here
        On.Player.ctor += PlayerOnctor;
        MachineConnector.SetRegisteredOI("drWoof.RivuletInfiniteBreath", Options);
        //MachineConnector.SetRegisteredOI("drWoof.RivuletInfiniteBreath")
        
        Logger.LogDebug("Hello world! Rivulet Infinite Breath Time!");
    }
    
    
}
