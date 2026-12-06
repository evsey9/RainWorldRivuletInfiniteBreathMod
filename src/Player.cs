using MoreSlugcats;
using UnityEngine;

namespace RivuletInfiniteBreath;

public partial class Plugin
{
	private void PlayerOnctor(On.Player.orig_ctor orig, Player self, AbstractCreature abstractcreature, World world)
	{
		orig(self, abstractcreature, world); //Always call original code, either before or after your code, depending on what you need to achieve
		if (self.SlugCatClass == MoreSlugcatsEnums.SlugcatStatsName.Rivulet)
		{
			self.slugcatStats.lungsFac = 0;
			if (Options.InfiniteDashing.Value)
			{
				self.slugcatStats.swimBoostCost = 0;
			}

			self.slugcatStats.swimBoostForce = Options.SwimBoostForce.Value;
			self.slugcatStats.swimBoostCooldown = Options.SwimBoostCooldown.Value;
			self.slugcatStats.swimForceFac = Options.SwimForceFactor.Value;
		}
		Debug.Log($"Player {self.playerState.playerNumber} can breathe forever for they are Rivulet!.");
	}
}