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
    public class RobotBlade : BaseCustomSwing
    {
        public override string Texture => ModContent.GetInstance<Items.Weapons.PekkaSword>().Texture;

        public override float SwordLength => 85f;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 60;
        }

        public override void AI()
        {
            Projectile.spriteDirection = Projectile.direction;
            if (Timer == MaxTime / 2)
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.5f }, Projectile.position);
            }

            Timer++;
            if (Timer < MaxTime)
            {
                Projectile.Center = Player.RotatedRelativePoint(Player.Center);
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver4 + MathHelper.SmoothStep(-2f * SwingDirection * Player.direction, 2f * SwingDirection * Player.direction, UniverseUtils.Easings.EaseInBack(Timer * 0.06f) * 0.5f);
                Projectile.scale = 1.25f - MathHelper.SmoothStep(0f, 1.25f, Timer * 0.0125f);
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
            Player.SetDummyItemTime(20);
            Player.heldProj = Projectile.whoAmI;
            Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, Projectile.rotation - MathHelper.PiOver2 - MathHelper.PiOver4);
        }


        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            if (UniverseUtils.IsAValidTarget(target))
            {
                target.AddBuff(BuffID.Slow, 360);
                if (Main.rand.NextBool(40))
                {
                    target.AddBuff(BuffID.Venom, 60);
                }
            }
        }
    }
}
