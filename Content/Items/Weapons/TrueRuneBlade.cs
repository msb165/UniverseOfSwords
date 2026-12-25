using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using UniverseOfSwords.Common;
using UniverseOfSwords.Content.Items.Materials;
using UniverseOfSwords.Utilities;

namespace UniverseOfSwords.Content.Items.Weapons
{
    public class TrueRuneBlade : ModItem
    {
        int swingDirection = 1;
        public override void SetStaticDefaults()
        {
            // DisplayName.SetDefault("True Rune Blade");
            // Tooltip.SetDefault("'Pulses with strong energy of all rune elements'");
        }

        public override void SetDefaults()
        {
            Item.Size = new(34);
            Item.scale = 1.25f;
            Item.rare = ItemRarityID.Yellow;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 15;
            Item.useAnimation = 15;
            Item.damage = 72;
            Item.knockBack = 7f;
            Item.shoot = ModContent.ProjectileType<Projectiles.Held.TrueRuneBlade>();
            Item.shootSpeed = 1f;
            Item.value = Item.sellPrice(gold: 6);
            Item.autoReuse = true;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.holdStyle = 0;
        }

        public override bool CanUseItem(Player player) => player.ownedProjectileCounts[Item.shoot] < 1;

        public override void HoldItem(Player player)
        {
            Item.noUseGraphic = player.ItemAnimationActive;
            Item.holdStyle = ModContent.GetInstance<UniverseConfig>().enableHoldStyle ? 999 : 0;
        }

        public override void HoldStyle(Player player, Rectangle heldItemFrame)
        {
            if (ModContent.GetInstance<UniverseConfig>().enableHoldStyle)
            {
                UniverseUtils.CustomHoldStyle(player, new Vector2(48f * player.direction, -64f), Vector2.UnitY);
            }
        }

        public override bool MeleePrefix() => true;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            swingDirection *= -1;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai1: swingDirection);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<FreezeFireClaw>())
                .AddIngredient(ItemID.CursedFlame, 30)
                .AddIngredient(ItemID.Ichor, 30)
                .AddIngredient(ItemID.ShadowFlameKnife)
                .AddIngredient(ItemID.DripplerBanner)
                .AddIngredient(ItemID.BloodZombieBanner)
                .AddIngredient(ModContent.ItemType<Orichalcon>())
                .AddIngredient(ModContent.ItemType<UpgradeMatter>(), 25)
                .AddIngredient(ItemID.BrokenHeroSword)
                .AddTile(TileID.CrystalBall)
                .Register();
        }
    }
}