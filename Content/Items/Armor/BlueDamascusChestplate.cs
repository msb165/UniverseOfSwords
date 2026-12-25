using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using UniverseOfSwords.Content.Items.Placeable;

namespace UniverseOfSwords.Content.Items.Armor
{
	[AutoloadEquip(EquipType.Body)]
	public class BlueDamascusChestplate : ModItem
	{
		public override void SetStaticDefaults()
		{
			base.SetStaticDefaults();
			// DisplayName.SetDefault("Blue Damascus Chestplate");
			/* Tooltip.SetDefault("'Armor for durable warriors'"
			    + "\n7% increased melee damage"
				+ "\n10% increased movement speed"); */
		}

		public override void SetDefaults()
		{
			Item.width = 26;
			Item.height = 20;
			Item.value = Item.buyPrice(gold: 7);
			Item.rare = ItemRarityID.Cyan;
			Item.defense = 20;
		}

        public override bool IsArmorSet(Item head, Item body, Item legs) => head.type == ModContent.ItemType<BlueDamascusHelmet>() && legs.type == ModContent.ItemType<BlueDamascusLeggings>();

        public override void UpdateArmorSet(Player player)
		{
			player.setBonus = (string)Language.GetOrRegister("Mods.UniverseOfSwords.BlueDamascusArmor.SetBonus");
			player.endurance += 0.14f;
			player.GetCritChance(DamageClass.Melee) += 7;
			player.statLifeMax2 += 60;
		}

		public override void UpdateEquip(Player player)
		{
			player.GetDamage(DamageClass.Melee) += 0.07f;
			player.moveSpeed += 0.10f;
		}

		public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ModContent.ItemType<DamascusBar>(), 15);
			recipe.AddIngredient(null, "DamascusBreastplate");
			recipe.AddIngredient(ItemID.SoulofMight, 15);
			recipe.AddIngredient(ItemID.SoulofSight, 15);
			recipe.AddIngredient(ItemID.SoulofFright, 15);
			recipe.AddIngredient(ItemID.IronskinPotion, 15);
			recipe.AddIngredient(ItemID.HallowedPlateMail);
            recipe.AddIngredient(ModContent.ItemType<BlackBar>(), 8);
            recipe.AddTile(TileID.MythrilAnvil);			
			recipe.Register();
		}
	}
}