using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace UniverseOfSwords.Content.Items.Materials
{
    public class UpgradeMatter : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            // DisplayName.SetDefault("Upgrade Matter");
            // Tooltip.SetDefault("'Source for upgrading swords'");
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(5, 4));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
            ItemID.Sets.ItemIconPulse[Type] = true;
            ItemID.Sets.ItemNoGravity[Type] = true;
        }

        public override void SetDefaults()
        {
            Item.Size = new(32);
            Item.maxStack = Item.CommonMaxStack;
            Item.value = Item.sellPrice(silver: 20);
            Item.rare = ItemRarityID.LightRed;
        }

        public override Color? GetAlpha(Color lightColor) => lightColor with { A = 127 };

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            Main.GetItemDrawFrame(Type, out Texture2D itemTexture, out Rectangle itemFrame);
            Vector2 drawOrigin = itemFrame.Size() / 2;
            Vector2 drawPos = Item.Center - Main.screenPosition;
            spriteBatch.Draw(itemTexture, drawPos, itemFrame, Item.GetAlpha(lightColor), rotation, drawOrigin, scale, SpriteEffects.None, 0f);

            Main.instance.LoadProjectile(ProjectileID.StardustTowerMark);
            Texture2D textureGlow = TextureAssets.Projectile[ProjectileID.StardustTowerMark].Value;
            Vector2 drawOriginGlow = textureGlow.Frame().Size() / 2;
            Vector2 drawPos2 = Item.Center - Main.screenPosition;
            spriteBatch.Draw(textureGlow, drawPos2, textureGlow.Frame(), Color.Pink with { A = 0 } * 0.25f, rotation, drawOriginGlow, scale * 0.5f, SpriteEffects.None, 0f);
            return false;
        }
    }
}