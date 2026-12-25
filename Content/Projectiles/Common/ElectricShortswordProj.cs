using Terraria;
using Terraria.ModLoader;
using UniverseOfSwords.Buffs;
using UniverseOfSwords.Content.Items.Weapons;
using UniverseOfSwords.Content.Projectiles.Base;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Content.Projectiles.Common
{
    public class ElectricShortswordProj : BaseShortSword
    {
        public override string Texture => ModContent.GetInstance<ElectricShortsword>().Texture;
        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 17;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (UniverseUtils.IsAValidTarget(target) && Projectile.CanHitWithMeleeWeapon(target) && !target.HasBuff(ModContent.BuffType<Stunned>()) && Main.rand.NextBool(3))
            {
                target.AddBuff(ModContent.BuffType<Stunned>(), 12);
            }
        }
    }
}
