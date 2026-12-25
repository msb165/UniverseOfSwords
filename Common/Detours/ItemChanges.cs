using Mono.Cecil.Cil;
using MonoMod.Cil;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Content.Items.Weapons;
using static Terraria.ModLoader.ModContent;
namespace UniverseOfSwords.Common.Detours
{

    public partial class DetourChanges
    {
        private void IL_Player_ItemCheck_ManageRightClickFeatures_ShieldRaise(ILContext il)
        {
            var cursor = new ILCursor(il);
            if (!cursor.TryGotoNext(MoveType.After, i => i.MatchLdcI4(ItemID.BouncingShield)))
            {
                return;
            }
            cursor.Index += 4;
            cursor.EmitLdarg0();
            cursor.EmitDelegate((Player p) =>
            {
                int[] array = [ItemID.DD2SquireDemonSword, ItemID.BouncingShield, 
                    ItemID.TrueExcalibur, ItemID.TheHorsemansBlade,
                    ItemType<CrystalExcalibur>(), ItemType<RestoredHeroSword>(),
                    ItemType<SwordOfTheEmperor>(), ItemType<TrueTerrablade>()];
                return array.Contains(p.inventory[p.selectedItem].type);
            });
            cursor.EmitStloc2();

        }  
    }
}
