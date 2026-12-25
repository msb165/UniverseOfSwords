using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace UniverseOfSwords.Content.Items.Accessories
{
    public class SkullOfFury : ModItem
    {
        public override void SetDefaults()
        {
            Item.Size = new(16);
            Item.accessory = true;
            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.sellPrice(silver: 45);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (player.statLife < player.statLifeMax2 * 0.3)
            {
                player.GetDamage(DamageClass.Melee) += 0.15f;
                player.GetAttackSpeed(DamageClass.Melee) += 0.1f;
            }
        }

        public override void PostUpdate()
        {
            Lighting.AddLight(Item.position, Color.White.ToVector3() * 0.5f);
            if (Item.timeSinceItemSpawned % 12 == 0)
            {
                Dust dust = Dust.NewDustPerfect(Item.Center + new Vector2(0f, Item.height * -0.1f) + Main.rand.NextVector2CircularEdge(Item.width * 0.6f, Item.height * 0.6f) * (0.3f + Main.rand.NextFloat() * 0.5f), DustID.SilverFlame, new Vector2(0f, (0f - Main.rand.NextFloat()) * 0.3f - 1.5f), 127);
                dust.scale = 0.5f;
                dust.fadeIn = 1.1f;
                dust.noGravity = true;
                dust.noLight = true;
                dust.alpha = 0;
            }
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            return base.PreDrawInInventory(spriteBatch, position, frame, drawColor, itemColor, origin, scale);
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Main.instance.LoadProjectile(ProjectileID.Flamelash);
            Main.GetItemDrawFrame(Type, out Texture2D texture, out Rectangle itemFrame);
            Vector2 drawOrigin = itemFrame.Size() / 2;
            Vector2 drawPos = Item.Bottom - Main.screenPosition - new Vector2(0f, drawOrigin.Y); 
            float timer = (Main.GlobalTimeWrappedHourly % 4f) / 2f;

            if (timer >= 1f)
            {
                timer = 2f - timer;
            }
            timer = timer * 0.5f + 0.5f;
            for (int j = 0; j < 8; j++)
            {
                spriteBatch.Draw(texture, drawPos + Vector2.UnitY.RotatedBy(MathHelper.PiOver4 * j) * (4f + 1f * timer), itemFrame, new Color(180, 120, 255, 40) * 0.25f, rotation, drawOrigin, scale, SpriteEffects.None, 0f);
            }

            spriteBatch.Draw(texture, drawPos, itemFrame, Color.White, rotation, drawOrigin, scale, SpriteEffects.None, 0f);

            for (int i = 0; i < 8; i++)
            {
                spriteBatch.Draw(texture, drawPos + Vector2.UnitY.RotatedBy(MathHelper.PiOver4 * i) * (8f + 2f * timer), itemFrame, new Color(180, 120, 255, 0) * 0.1f, rotation, drawOrigin, scale, SpriteEffects.None, 0f);
            }
            return false;
        }
    }
}
