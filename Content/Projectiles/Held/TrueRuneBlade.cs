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
    public class TrueRuneBlade : BaseCustomSwing
    {
        public override string Texture => ModContent.GetInstance<Items.Weapons.TrueRuneBlade>().Texture;

        public override float SwordLength => 90f;

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailCacheLength[Type] = 120;
            ProjectileID.Sets.TrailingMode[Type] = 2;
        }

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
                SoundEngine.PlaySound(SoundID.Item60, Projectile.position);
            }

            Timer++;
            if (Timer < 32f)
            {
                Projectile.Center = Player.RotatedRelativePoint(Player.Center);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4 + MathHelper.SmoothStep(-2f * SwingDirection * Player.direction, 2f * SwingDirection * Player.direction, Timer * 0.03f);
                Projectile.scale = 1.5f - MathHelper.SmoothStep(0f, 1.25f, Projectile.ai[0] * 0.0125f);

                if (Timer % 29f == 0f && Main.myPlayer == Projectile.owner)
                {
                    Vector2 newVel = Vector2.Normalize(Main.MouseWorld - Player.Center).RotatedByRandom(MathHelper.ToRadians(5f)) * 16f;
                    Projectile.NewProjectile(Projectile.GetSource_FromAI(), Player.Center + newVel, newVel, ModContent.ProjectileType<TrueRuneWave>(), Projectile.damage, Projectile.knockBack, Projectile.owner, ai1: Main.rand.Next(0, 5), ai2: Main.rand.NextFloat() % 1f);
                }
            }

            if (!Player.channel && Player.noItems && Player.CCed || Timer > 32f || Timer >= 32f && !Player.channel)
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
            target.AddBuff(BuffID.Ichor, 360);
            target.AddBuff(BuffID.Frostburn, 360);
            target.AddBuff(BuffID.OnFire, 360);
            target.AddBuff(BuffID.CursedInferno, 360);

            int healingAmt = hit.Damage / 15;
            Player.statLife += healingAmt;
            Player.Heal(healingAmt);
            NPCLoader.OnHitByItem(target, Player, Player.HeldItem, hit, damageDone);
        }
    }
}
