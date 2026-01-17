using NCMS;
using UnityEngine;
using static Config;

namespace ModernMod.Code {
  [ModEntry]
  public class Main : MonoBehaviour {
    private bool _initialized;
    private byte _upgradeBuildingCheckCounter;

    public void Update() {
      if (gameLoaded) {
        if (!_initialized) {
          Buildings.Init();
          Powers.Init();
          BuildOrders.Init();
          _initialized = true;
        }
        if (++_upgradeBuildingCheckCounter == 0) {
          Buildings.SetBaseGameBuildingUpgrades();
        }
      }
    }
  }
}