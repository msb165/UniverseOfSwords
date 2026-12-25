using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Content.Projectiles.Common;

namespace UniverseOfSwords.Content.Items.Weapons
{
    public class ElectricShortsword : ModItem
    {
        public override void SetDefaults()
        {
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item93 with { Volume = 0.4f };
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.useAnimation = 21;
            Item.useTime = 7;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.shoot = ModContent.ProjectileType<ElectricShortswordProj>();
            Item.shootSpeed = 3f;
            Item.knockBack = 2.5f;
            Item.damage = 60;
            Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(silver: 60));
        }

        public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) => velocity = velocity.RotatedByRandom(MathHelper.ToRadians(25f));
    }
}
