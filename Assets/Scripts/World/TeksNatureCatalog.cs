using UnityEngine;

namespace TeksMaster.World
{
    public class TeksNatureCatalog : ScriptableObject
    {
        public const string ResourcesPath = "TeksNatureCatalog";
        public const string AssetPath = "Assets/Resources/TeksNatureCatalog.asset";
        public const string PackRootPath = "Assets/RPGPP_LT";

        public static readonly string[] GrassGroundPaths =
        {
            PackRootPath + "/Prefabs/Nature/Terrain/rpgpp_lt_terrain_grass_01.prefab",
            PackRootPath + "/Prefabs/Nature/Terrain/rpgpp_lt_terrain_grass_02.prefab"
        };

        public static readonly string[] HillPaths =
        {
            PackRootPath + "/Prefabs/Nature/Terrain/rpgpp_lt_hill_small_01.prefab",
            PackRootPath + "/Prefabs/Nature/Terrain/rpgpp_lt_hill_small_02.prefab"
        };

        public static readonly string[] TreePaths =
        {
            PackRootPath + "/Prefabs/Nature/Vegetation/Trees/rpgpp_lt_tree_01.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Trees/rpgpp_lt_tree_02.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Trees/rpgpp_lt_tree_pine_01.prefab"
        };

        public static readonly string[] BushPaths =
        {
            PackRootPath + "/Prefabs/Nature/Vegetation/Bushes/rpgpp_lt_bush_01.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Bushes/rpgpp_lt_bush_02.prefab"
        };

        public static readonly string[] RockPaths =
        {
            PackRootPath + "/Prefabs/Nature/Rocks/rpgpp_lt_rock_01.prefab",
            PackRootPath + "/Prefabs/Nature/Rocks/rpgpp_lt_rock_02.prefab",
            PackRootPath + "/Prefabs/Nature/Rocks/rpgpp_lt_rock_03.prefab",
            PackRootPath + "/Prefabs/Nature/Rocks/rpgpp_lt_rock_small_01.prefab",
            PackRootPath + "/Prefabs/Nature/Rocks/rpgpp_lt_rock_small_02.prefab",
            PackRootPath + "/Prefabs/Nature/Rocks/rpgpp_lt_rocks_tiny_01.prefab"
        };

        public static readonly string[] FloraPaths =
        {
            PackRootPath + "/Prefabs/Nature/Vegetation/Grass/rpgpp_lt_grass_small_01a.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Grass/rpgpp_lt_grass_small_01b.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Plants/rpgpp_lt_plant_01.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Plants/rpgpp_lt_plant_02.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Flowers/rpgpp_lt_flower_01.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Flowers/rpgpp_lt_flower_02.prefab",
            PackRootPath + "/Prefabs/Nature/Vegetation/Flowers/rpgpp_lt_flower_03.prefab"
        };

        public static readonly string[] CloudPaths =
        {
            PackRootPath + "/Prefabs/Nature/Sky/rpgpp_lt_cloud_01.prefab",
            PackRootPath + "/Prefabs/Nature/Sky/rpgpp_lt_cloud_02.prefab"
        };

        public const string NatureAtlasPath = PackRootPath + "/Textures/rpgpp_lt_tex_a.tga";

        public GameObject[] GrassGroundPrefabs = new GameObject[2];
        public GameObject[] HillPrefabs = new GameObject[2];
        public GameObject[] TreePrefabs = new GameObject[3];
        public GameObject[] BushPrefabs = new GameObject[2];
        public GameObject[] RockPrefabs = new GameObject[6];
        public GameObject[] FloraPrefabs = new GameObject[7];
        public GameObject[] CloudPrefabs = new GameObject[2];
        public Texture2D NatureAtlasTexture;

        private static TeksNatureCatalog _cachedCatalog;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticCache()
        {
            _cachedCatalog = null;
        }

        public static TeksNatureCatalog Load()
        {
            if (_cachedCatalog != null) return _cachedCatalog;

            _cachedCatalog = Resources.Load<TeksNatureCatalog>(ResourcesPath);
#if UNITY_EDITOR
            if (_cachedCatalog == null)
            {
                _cachedCatalog = UnityEditor.AssetDatabase.LoadAssetAtPath<TeksNatureCatalog>(AssetPath);
            }
#endif
            return _cachedCatalog;
        }

        public static Texture2D LoadNatureTexture()
        {
            var catalog = Load();
            if (catalog != null && catalog.NatureAtlasTexture != null)
            {
                return catalog.NatureAtlasTexture;
            }
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(NatureAtlasPath);
#else
            return null;
#endif
        }

        public static GameObject LoadFromArray(GameObject[] catalogArr, string[] fallbackPaths, int index)
        {
            if (catalogArr != null && catalogArr.Length > 0)
            {
                int idx = ((index % catalogArr.Length) + catalogArr.Length) % catalogArr.Length;
                if (catalogArr[idx] != null) return catalogArr[idx];
            }

#if UNITY_EDITOR
            if (fallbackPaths != null && fallbackPaths.Length > 0)
            {
                int idx = ((index % fallbackPaths.Length) + fallbackPaths.Length) % fallbackPaths.Length;
                return UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(fallbackPaths[idx]);
            }
#endif
            return null;
        }

        public static GameObject LoadGrassGround(int index) => LoadFromArray(Load()?.GrassGroundPrefabs, GrassGroundPaths, index);
        public static GameObject LoadHill(int index) => LoadFromArray(Load()?.HillPrefabs, HillPaths, index);
        public static GameObject LoadTree(int index) => LoadFromArray(Load()?.TreePrefabs, TreePaths, index);
        public static GameObject LoadBush(int index) => LoadFromArray(Load()?.BushPrefabs, BushPaths, index);
        public static GameObject LoadRock(int index) => LoadFromArray(Load()?.RockPrefabs, RockPaths, index);
        public static GameObject LoadFlora(int index) => LoadFromArray(Load()?.FloraPrefabs, FloraPaths, index);
        public static GameObject LoadCloud(int index) => LoadFromArray(Load()?.CloudPrefabs, CloudPaths, index);
    }
}
