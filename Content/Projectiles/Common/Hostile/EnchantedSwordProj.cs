using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Content.Projectiles.Common.Hostile
{
    public class EnchantedSwordProj : ModProjectile
    {
        public override string Texture => UniverseUtils.VanillaTexturesPath + $"Projectile_{ProjectileID.LightBeam}";
        public override void SetDefaults()
        {
            Projectile.Size = new(16);
            Projectile.aiStyle = ProjAIStyleID.Beam;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 2;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.hostile = true;
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}
