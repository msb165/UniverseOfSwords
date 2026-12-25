using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Content.Items.Accessories;
using UniverseOfSwords.Content.Items.Placeable.Banners;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Content.NPCs
{
    public class TrueEnchantedSword : ModNPC
    {
        public override string Texture => UniverseUtils.VanillaTexturesPath + $"Item_{ItemID.TrueExcalibur}";
        public enum AIState : int
        {
            Dashing = 0,
            SlowingDown = 1,
            Spinning = 2
        }

        public AIState CurrentState
        {
            get => (AIState)NPC.ai[0];
            set => NPC.ai[0] = (float)value;
        }

        public ref float Timer => ref NPC.ai[1];

        public override void SetStaticDefaults()
        {
            NPCID.Sets.TrailCacheLength[Type] = 3;
            NPCID.Sets.TrailingMode[Type] = 1;
        }

        public override void SetDefaults()
        {
            NPC.Size = new(48);
            NPC.damage = 82;
            NPC.lifeMax = 250;
            NPC.knockBackResist = 0.6f;
            NPC.aiStyle = -1;
            NPC.defense = 20;
            NPC.HitSound = SoundID.NPCHit4;
            NPC.DeathSound = SoundID.NPCDeath6;
            NPC.buffImmune[BuffID.Confused] = true;
            NPC.buffImmune[BuffID.Poisoned] = true;
            NPC.buffImmune[BuffID.OnFire] = true;
            NPC.buffImmune[BuffID.OnFire3] = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            Banner = Type;
            BannerItem = ModContent.ItemType<TrueEnchantedSwordBanner>();
        }

        Player Player => Main.player[NPC.target];
        public override void AI()
        {
            NPC.spriteDirection = NPC.direction;
            switch (CurrentState)
            {
                case AIState.Dashing:
                    Dash();
                    break;
                case AIState.SlowingDown:
                    SlowDown();
                    break;
                case AIState.Spinning:
                    Spin();
                    break;
            }
        }


        public void Dash()
        {
            NPC.TargetClosest();
            Vector2 newVelocity = Vector2.Normalize(Player.Center - NPC.Center) * 12f;
            NPC.velocity = newVelocity;
            NPC.netUpdate = true;
            CurrentState = AIState.SlowingDown;
        }

        public void SlowDown()
        {
            Timer++;
            if (Timer > 32f)
            {
                NPC.velocity *= 0.96f;
            }

            if (Timer > 64f)
            {
                Timer = 0f;
                NPC.netUpdate = true;
                CurrentState = AIState.Spinning;
            }
            NPC.rotation = NPC.velocity.ToRotation() + MathHelper.PiOver2 - MathHelper.PiOver4;
        }

        public void Spin()
        {
            Timer++;
            // Slowly increase rotation speed and then clamp it
            NPC.rotation += MathHelper.SmoothStep(0f, 0.5f, Timer * 0.02f);
            if (Timer > 64f)
            {
                Timer = 0f;
                NPC.netUpdate = true;
                CurrentState = AIState.Dashing;

                for (int i = 0; i < 3; i++)
                {

                }
            }
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
        {
            if (Main.rand.NextBool(3))
            {
                target.AddBuff(BuffID.Cursed, 260);
            }
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    Gore gore = Gore.NewGoreDirect(NPC.GetSource_Death(), new Vector2(NPC.position.X, NPC.Center.Y - 10f), new Vector2(Main.rand.Next(-2, 3), Main.rand.Next(-2, 3)), 61, NPC.scale);
                    gore.velocity *= 0.5f;
                }
            }
            if (NPC.life > 0)
            {
                for (int i = 0; i < hit.Damage / NPC.lifeMax * 50.0; i++)
                {
                    Dust dust = Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Smoke, Scale: 1.5f);
                    dust.noGravity = true;
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) => npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SkullOfFury>(), 10));

        public override float SpawnChance(NPCSpawnInfo spawnInfo) => (spawnInfo.Player.ZoneHallow && (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)) ? 0.1f : 0f;

        public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Texture2D texture = TextureAssets.Npc[Type].Value;

            Vector2 origin = texture.Size() / 2;
            Color npcColor = Color.White;
            SpriteEffects spriteEffects = NPC.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            float rotation = NPC.rotation + (NPC.spriteDirection == -1 ? MathHelper.PiOver2 : 0f);
            float timer = (float)Main.timeForVisualEffects / 120f;

            for (float j = 0f; j < 1f; j += 0.5f)
            {
                float scaleTimer = timer % 0.8f / 0.8f;
                scaleTimer = (scaleTimer + j) % 1f;
                float colorFadeTimer = scaleTimer * 2f;
                if (colorFadeTimer > 1f)
                {
                    colorFadeTimer = 2f - colorFadeTimer;
                }
                Main.spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, Color.Magenta with { A = 0 } * colorFadeTimer, rotation, origin, 0.6f + scaleTimer * 1f, spriteEffects, 0f);
            }

            Main.spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, npcColor, rotation, origin, NPC.scale, spriteEffects, 0f);
            Main.spriteBatch.Draw(texture, NPC.Center - screenPos, NPC.frame, Color.Blue with { A = 0 }, rotation, origin, NPC.scale * 1.25f, spriteEffects, 0f);

            return false;
        }
    }
}
