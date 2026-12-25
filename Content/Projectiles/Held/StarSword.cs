using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Common.GlobalItems;
using UniverseOfSwords.Content.Projectiles.Base;
using UniverseOfSwords.Content.Projectiles.Common;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Content.Projectiles.Held
{
    internal class StarSword : BaseCustomSwing
    {
        public override string Texture => ModContent.GetInstance<Items.Weapons.StarSword>().Texture;

        public override float SwordLength => 85f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.extraUpdates = 1;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction;
            if (Timer <= 0f)
            {
                SoundEngine.PlaySound(SoundID.Item1, Projectile.position);
            }

            Timer++;
            if (Timer < MaxTime)
            {
                Projectile.Center = Player.RotatedRelativePoint(Player.Center);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4 + MathHelper.Lerp(-2f * SwingDirection * Player.direction, 2f * SwingDirection * Player.direction, UniverseUtils.Easings.EaseInBack(Timer * 0.031f) * 1.3f);
                Projectile.scale = 1.5f * Player.GetAdjustedItemScale(Player.HeldItem) - MathHelper.SmoothStep(0f, 1.25f, Timer * 0.0125f);

                var heldItem = Player.HeldItem.ModItem as Items.Weapons.StarSword;
                if (Main.myPlayer == Projectile.owner && heldItem.shootCount > 2 && Timer % 16f == 0f)
                {
                    heldItem.shootCount = 0;
                    Vector2 newVel = Vector2.Normalize(Main.MouseWorld - Player.Center).RotatedByRandom(MathHelper.ToRadians(10f)) * 3f;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Player.Center + newVel, newVel, ModContent.ProjectileType<StarProj>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai1: Main.rand.Next(0, 5), ai2: Main.rand.NextFloat() % 1f);
                }
            }

            if (!Player.channel && Player.noItems && Player.CCed || Timer > MaxTime || Timer >= MaxTime && !Player.channel)
            {
                Projectile.Kill();
                Player.reuseDelay = 2;
            }

            SetPlayerValues();

            if (Main.myPlayer == Projectile.owner)
            {
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.whoAmI != Projectile.whoAmI && Projectile.Colliding(Projectile.Hitbox, proj.Hitbox) && !proj.reflected && proj.hostile && Main.rand.Next(1, 100) <= Player.HeldItem.GetGlobalItem<ReflectionChance>().reflectChance)
                    {
                        SoundEngine.PlaySound(SoundID.Item150, Projectile.Center);
                        proj.velocity = -proj.oldVelocity;
                        proj.friendly = true;
                        proj.hostile = false;
                        proj.reflected = true;
                    }
                }
            }
        }

        public override void SetPlayerValues()
        {
            Player.SetDummyItemTime(2);
            Player.heldProj = Projectile.whoAmI;
            Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2 - MathHelper.PiOver4);
        }

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float _ = 0f;
            float rotation = Projectile.rotation - MathHelper.PiOver4;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center, Projectile.Center + rotation.ToRotationVector2() * Player.GetAdjustedItemScale(Player.HeldItem) * SwordLength * Projectile.scale, 4f, ref _);
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (UniverseUtils.IsAValidTarget(target))
            {
                UniverseUtils.Spawn.SummonGenericSlash(target.Center, Color.MediumPurple, Projectile.owner, damageDone, 100);
            }
        }
    }
}
