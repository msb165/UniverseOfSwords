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
    internal class GreatswordOfTheCosmos : BaseCustomSwing
    {
        public override string Texture => ModContent.GetInstance<Items.Weapons.GreatswordOfTheCosmos>().Texture;

        public override float SwordLength => 125f;

        public override void SetDefaults()
        {
            Projectile.Size = new(16);
            Projectile.ownerHitCheck = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.extraUpdates = 1;
            Projectile.noEnchantmentVisuals = true;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction;
            if (Timer <= 0f)
            {
                SoundEngine.PlaySound(SoundID.DD2_GhastlyGlaivePierce, Projectile.position);
            }

            Timer++;
            if (Timer < MaxTime)
            {
                Projectile.Center = Player.RotatedRelativePoint(Player.Center);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4 + MathHelper.SmoothStep(-2f * SwingDirection * Player.direction, 2f * SwingDirection * Player.direction, Timer * 0.03f);
                Projectile.scale = 1.5f - MathHelper.SmoothStep(0f, 1.25f, Timer * 0.0125f);
            }

            if (!Player.channel && Player.noItems && Player.CCed || Timer > MaxTime || Timer >= MaxTime && !Player.channel)
            {
                Projectile.Kill();
                Player.reuseDelay = 2;
            }

            SetPlayerValues();
            for (int i = 0; i < 5; i++)
            {
                if (Main.rand.NextBool(2))
                {
                    Vector2 dustRot = (Projectile.rotation - MathHelper.PiOver4).ToRotationVector2() * SwordLength;
                    Vector2 dustVel = Vector2.Normalize(dustRot).RotatedBy(MathHelper.Pi + MathHelper.PiOver2 * -Player.direction * SwingDirection);
                    Dust dust = Dust.NewDustPerfect(Vector2.Lerp(Player.Center + dustRot * 0.5f, Player.Center + dustRot * Projectile.scale, 0.25f * i), Utils.SelectRandom(Main.rand, [DustID.IceTorch, DustID.OrangeTorch, DustID.CursedTorch]), dustVel, Scale: Main.rand.NextFloat(1f, 2f));
                    dust.noGravity = true;
                }
            }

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

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!UniverseUtils.IsAValidTarget(target))
            {
                return;
            }
            base.OnHitNPC(target, hit, damageDone);
            for (int i = 0; i < 6; i++)
            {
                Vector2 spawnPos = Player.Center + new Vector2(Main.rand.Next(-600, 601), -600f);
                spawnPos.Y -= 50 * i;
                Vector2 spawnVel = target.Center - spawnPos;
                if (spawnVel.Y < 0f)
                {
                    spawnVel.Y *= -1f;
                }
                if (spawnVel.Y < 20f)
                {
                    spawnVel.Y = 20f;
                }
                spawnVel = Vector2.Normalize(spawnVel) * 20f;
                Projectile.NewProjectile(target.GetSource_OnHit(target), spawnPos, spawnVel, ModContent.ProjectileType<Armageddon>(), Projectile.damage, Projectile.knockBack, Projectile.owner, 0f, Main.rand.NextFloat(1f, 2f));
            }
        }
    }
}
