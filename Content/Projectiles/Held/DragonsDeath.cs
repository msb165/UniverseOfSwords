using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UniverseOfSwords.Content.Projectiles.Held
{
    public class DragonsDeath : ModProjectile
    {
        public override string Texture => ModContent.GetInstance<Items.Weapons.DragonsDeath>().Texture;
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 120;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

        public Player Player => Main.player[Projectile.owner];
        public ref float Timer => ref Projectile.ai[0];

        public override void SetDefaults()
        {
            Projectile.Center = Player.Center;
            Projectile.spriteDirection = Projectile.direction;


            SetPlayerValues();
        }

        public void SetPlayerValues()
        {
            if (Player.channel)
            {
                Projectile.timeLeft = 16;
            }
            Player.ChangeDir(Projectile.direction);
            Player.SetDummyItemTime(2);
            Player.heldProj = Projectile.whoAmI;
            float rotation = Projectile.rotation - MathHelper.Pi - MathHelper.PiOver4;
            if (Player.direction == -1)
            {
                rotation += MathHelper.PiOver4 * 2;
            }
            Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, rotation);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            return base.Colliding(projHitbox, targetHitbox);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            return base.PreDraw(ref lightColor);
        }
    }
}
