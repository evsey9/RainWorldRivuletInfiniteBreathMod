using System;
using BepInEx.Logging;
using Menu.Remix.MixedUI;
using Menu.Remix.MixedUI.ValueTypes;
using UnityEngine;

namespace RivuletInfiniteBreath;

public class ModOptions : OptionInterface
{
	private readonly ManualLogSource Logger;

	public ModOptions(Plugin modInstance, ManualLogSource loggerSource)
	{
		Logger = loggerSource;
		//PlayerSpeed = this.config.Bind<float>("PlayerSpeed", 1f, new ConfigAcceptableRange<float>(0f, 100f));
		InfiniteDashing = this.config.Bind<Boolean>("InfiniteDashing", false);
		SwimBoostForce = this.config.Bind<float>("SwimBoostForce", 3f, new ConfigAcceptableRange<float>(0f, 100f));
		SwimBoostCooldown = this.config.Bind<Int32>("SwimBoostCooldown", 20, new ConfigAcceptableRange<Int32>(0, 100));
		SwimForceFactor = this.config.Bind<float>("SwimForceFactor", 1f, new ConfigAcceptableRange<float>(0f, 100f));
	}

	//public readonly Configurable<float> PlayerSpeed;
	public readonly Configurable<Boolean> InfiniteDashing;
	public readonly Configurable<float> SwimBoostForce;
	public readonly Configurable<Int32> SwimBoostCooldown;
	public readonly Configurable<float> SwimForceFactor;
	private UIelement[] UIArrPlayerOptions;
    
    
	public override void Initialize()
	{
		var opTab = new OpTab(this, "Options");
		this.Tabs = new[]
		{
			opTab
		};

		UIArrPlayerOptions = new UIelement[]
		{
			new OpLabel(10f, 550f, "Options", true),
			new OpLabel(10f, 520f, "Infinite underwater dashing?"),
			//new OpUpdown(PlayerSpeed, new Vector2(10f,490f), 100f, 1),
			new OpCheckBox(InfiniteDashing, 10f,490f),
			
			new OpLabel(10f, 460f, "Swim boost force"),
			new OpUpdown(SwimBoostForce, new Vector2(10f,430f), 100f, 1),
			
			new OpLabel(10f, 400f, "Swim boost cooldown"),
			new OpUpdown(SwimBoostCooldown, new Vector2(10f,370f), 100f),
			
			new OpLabel(10f, 340f, "Swim force factor"),
			new OpUpdown(SwimForceFactor, new Vector2(10f,310f), 100f, 1),
            
			//new OpLabel(10f, 460f, "Gotta breaaatthh foreverrr", false){ color = new Color(0.2f, 0.5f, 0.8f) }
		};
		opTab.AddItems(UIArrPlayerOptions);
	}

	public override void Update()
	{
		/*
		if (((OpUpdown)UIArrPlayerOptions[2]).GetValueFloat() > 10)
		{
			((OpLabel)UIArrPlayerOptions[3]).Show();
		}
		else
		{
			((OpLabel)UIArrPlayerOptions[3]).Hide();
		}
		*/
	}

}