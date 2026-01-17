using System.Linq;
using NCMS.Utils;
using UnityEngine;

namespace ModernMod.Code {
  public static class Powers {
    internal static void Init() {
      CreateGodPowers();
      CreateBuildingUpgradeButton();
      CreateBuildingDowngradeButton();
    }

    private static void CreateBuildingUpgradeButton() {
      Sprite spriteUpgrade = Sprites.LoadSprite($"{Mod.Info.Path}/EmbededResources/images/icon/UpgradeBuilding.png");


      PowerButton buttonUpgradeBuilding = PowerButtons.CreateButton("Button_UpgradeBuilding_Keymasterer",
        spriteUpgrade,
        "Upgrade Button",
        "This is the example button",
        Vector2.zero,
        ButtonType.GodPower
        );
      buttonUpgradeBuilding.godPower = AssetManager.powers.get("upgradeBuilding");

      PowerButtons.AddButtonToTab(buttonUpgradeBuilding, PowerTab.Drawing, new Vector2(512f, -18));
    }

    private static void CreateBuildingDowngradeButton() {
      Sprite spriteDowngrade = Sprites.LoadSprite($"{Mod.Info.Path}/EmbededResources/images/icon/DowngradeBuilding.png");

      PowerButton buttonDowngradeBuilding = PowerButtons.CreateButton("Button_DowngradeBuilding_Keymasterer",
        spriteDowngrade,
        "Downgrade Button",
        "This is the example",
        Vector2.zero,
        ButtonType.GodPower
        );
      buttonDowngradeBuilding.godPower = AssetManager.powers.get("downgradeBuilding");

      PowerButtons.AddButtonToTab(buttonDowngradeBuilding, PowerTab.Drawing, new Vector2(512f, 18));
    }


    private static void CreateGodPowers() {
      GodPower upgradeBuildingPower = AssetManager.powers.clone("upgradeBuilding", "_drops");
      upgradeBuildingPower.holdAction = true;
      upgradeBuildingPower.showToolSizes = true;
      upgradeBuildingPower.unselectWhenWindow = true;
      upgradeBuildingPower.name = "Upgrade Building";
      upgradeBuildingPower.dropID = "upgradeBuilding";
      upgradeBuildingPower.fallingChance = 0.01f;
      upgradeBuildingPower.click_power_action = (pTile, pPower) =>  AssetManager.powers.spawnDrops(pTile, pPower);
      upgradeBuildingPower.click_power_brush_action = (pTile, pPower) => AssetManager.powers.loopWithCurrentBrushPower(pTile, pPower);


      DropAsset upgradeBuildingDrop = new DropAsset {
        id = "upgradeBuilding",
        path_texture = "drops/drop_snow",
        animated = true,
        animation_speed = 0.03f,
        default_scale = 0.1f,
        action_landed = UpgradeBuilding
      };
      AssetManager.drops.add(upgradeBuildingDrop);


      GodPower downgradeBuildingPower = AssetManager.powers.clone("downgradeBuilding", "_drops");
      downgradeBuildingPower.holdAction = true;
      downgradeBuildingPower.showToolSizes = true;
      downgradeBuildingPower.unselectWhenWindow = true;
      downgradeBuildingPower.name = "Downgrade Building";
      downgradeBuildingPower.dropID = "downgradeBuilding";
      downgradeBuildingPower.fallingChance = 0.01f;
      downgradeBuildingPower.click_power_action = (pTile, pPower) =>  AssetManager.powers.spawnDrops(pTile, pPower);
      downgradeBuildingPower.click_power_brush_action = (pTile, pPower) => AssetManager.powers.loopWithCurrentBrushPower(pTile, pPower);


      DropAsset downgradeBuildingDrop = new DropAsset {
        id = "downgradeBuilding",
        path_texture = "drops/drop_snow",
        animated = true,
        animation_speed = 0.03f,
        default_scale = 0.1f,
        action_landed = DowngradeBuilding
      };
      AssetManager.drops.add(downgradeBuildingDrop);
    }

    private static void UpgradeBuilding(WorldTile pTile = null, string pDropID = null) {
      if (pTile?.building != null && !string.IsNullOrWhiteSpace(pTile.building.asset.upgradeTo)) {
        Debug.LogWarning("Upgrading building " + pTile.building.asset.id + " to " + pTile.building.asset.upgradeTo + ".");
        BuildingAsset pTemplate = AssetManager.buildings.get(pTile.building.asset.upgradeTo);
        pTile.building.city?.setBuildingDictID(pTile.building, false);
        pTile.building.setTemplate(pTemplate);
        pTile.building.city?.setBuildingDictID(pTile.building, true);
        pTile.building.initAnimationData();
        pTile.building.updateStats();
        pTile.building.data.health = pTile.building.getMaxHealth();
        pTile.building.fillTiles();
      } else if (pTile != null && pTile.building != null) Debug.LogWarning("Failed to upgrade building " + pTile.building.asset.id + " because it has no upgradeTo value.");
    }
    
    private static void DowngradeBuilding(WorldTile pTile = null, string pDropID = null) {
      if (pTile?.building != null) {
        BuildingAsset pTemplate = AssetManager.buildings.list.FirstOrDefault(asset => asset.upgradeTo == pTile.building.asset.id);
        if (pTemplate == null) {
          Debug.LogWarning("Failed to downgrade building " + pTile.building.asset.id + " because it has no predecessor building.");
          return;
        }
        pTile.building.city?.setBuildingDictID(pTile.building, false);
        pTile.building.setTemplate(pTemplate);
        pTile.building.city?.setBuildingDictID(pTile.building, true);
        pTile.building.initAnimationData();
        pTile.building.updateStats();
        pTile.building.data.health = pTile.building.getMaxHealth();
        pTile.building.fillTiles();
        Debug.LogWarning("Downgraded building " + pTemplate.upgradeTo + " to " + pTemplate.id + ".");
      }
    }
  }
}