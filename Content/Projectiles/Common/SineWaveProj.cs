using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace UniverseOfSwords.Content.Projectiles.Common
{
    internal class SineWaveProj : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.Size = new(16);
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.timeLeft = 300;
        }

        public ref float Timer => ref Projectile.ai[0];
        Vector2 spawnPos, direction;
        float speed;

        public override void AI()
        {
            if (Timer == 0f)
            {
                spawnPos = Projectile.Center;
                direction = Projectile.velocity.SafeNormalize(Vector2.UnitX);
                speed = Projectile.velocity.Length();
            }
            Timer++;

        }
    }
}
