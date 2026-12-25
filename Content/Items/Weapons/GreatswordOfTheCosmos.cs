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
    public class GreatswordOfTheCosmos : ModItem
    {
        int swingDirection = 1;

        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 50;
            Item.scale = 1.3f;
            Item.rare = ItemRarityID.Purple;
            Item.crit = 6;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.damage = 270;
            Item.knockBack = 9f;
            Item.value = Item.sellPrice(gold: 50);
            Item.autoReuse = true;
            Item.DamageType = DamageClass.Melee;
            Item.shoot = ModContent.ProjectileType<Projectiles.Held.GreatswordOfTheCosmos>();
            Item.shootSpeed = 1f;
            Item.holdStyle = 0;
            Item.noMelee = true;
            Item.noUseGraphic = true;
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
                UniverseUtils.CustomHoldStyle(player, new Vector2(48f * player.direction, -64f), Vector2.UnitY * 4f);
            }
        }

        public override void UseStyle(Player player, Rectangle heldItemFrame)
        {
            player.itemLocation.Y -= 1f * player.gravDir;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            swingDirection *= -1;
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, ai1: swingDirection);
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.StarWrath)
                .AddIngredient(ModContent.ItemType<Saphira>())
                .AddIngredient(ItemID.FragmentSolar, 30)
                .AddIngredient(ItemID.FragmentVortex, 30)
                .AddIngredient(ItemID.FragmentNebula, 30)
                .AddIngredient(ItemID.FragmentStardust, 30)
                .AddIngredient(ItemID.MeteorStaff)
                .AddIngredient(ItemID.MeteoriteBar, 100)
                .AddIngredient(ItemID.HellstoneBar, 100)
                .AddIngredient(null, "Orichalcon", 10)
                .AddIngredient(ItemID.LunarBar, 40)
                .AddIngredient(ModContent.ItemType<SwordMatter>(), 750)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}