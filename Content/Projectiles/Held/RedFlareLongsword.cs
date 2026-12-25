using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using UniverseOfSwords.Content.Projectiles.Base;
using UniverseOfSwords.Content.Projectiles.Common;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Content.Projectiles.Held
{
    internal class RedFlareLongsword : BaseCustomSwing
    {
        public override string Texture => ModContent.GetInstance<Items.Weapons.RedFlareLongsword>().Texture;

        public override float SwordLength => 90f;

        //public override ref float SwingDirection => ref Projectile.ai[1];

        public override float BaseScale => 1.5f;

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (UniverseUtils.IsAValidTarget(target) && Projectile.owner == Main.myPlayer)
            {
                Vector2 newVel = Vector2.Normalize(target.Center - Player.Center) * 12f;
                Projectile.NewProjectile(Projectile.GetSource_OnHit(target), Player.Center, newVel, ModContent.ProjectileType<ScarletFlareBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
        }
    }
}
