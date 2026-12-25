using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Common.GlobalNPCs;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Buffs
{
    public class Stunned : ModBuff
    {
        public override string Texture => $"{UniverseUtils.VanillaTexturesPath}Buff_{BuffID.Dazed}";

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }

        public override void Update(NPC npc, ref int buffIndex)
        {
            npc.GetGlobalNPC<GlobalNPCEffects>().stunned = true;
        }
    }
}
