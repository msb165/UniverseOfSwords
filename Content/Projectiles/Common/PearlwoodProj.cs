using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace UniverseOfSwords.Content.Projectiles.Common
{
    public class PearlwoodProj : ModProjectile
    {
        public override string Texture => $"Terraria/Images/Item_{ItemID.Pearlwood}";
        public override void SetDefaults()
        {
            Projectile.Size = new(24);
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = -1;
        }

        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.ToRotation() * 0.2f;
            Projectile.velocity.Y = MathHelper.Clamp(Projectile.velocity.Y + 0.2f, -8f, 8f);
        }

        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            for (int i = 0; i < 10; i++)
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Pearlwood);
                dust.noGravity = true;
            }
        }
    }
}
