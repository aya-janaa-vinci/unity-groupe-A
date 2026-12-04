#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// À placer dans Assets/#Project/Editor/
// Les modèles du dossier "Chambre" (zip) doivent être dans Assets/#Project/Models/Chambre/<Nom>/<Nom>.obj
// Menu Unity : Tools > Jeu > Chambre > Générer les prefabs de la chambre
// Crée les matériaux (URP/Lit) et les prefabs dans Assets/#Project/Prefabs/Chambre
// Tu peux le relancer sans risque : les prefabs sont réécrits au même endroit.
public static class ChambrePrefabBuilder
{
    const string ModelsRoot  = "Assets/#Project/Models/Chambre";
    const string MatFolder   = "Assets/#Project/Models/Chambre/Materials";
    const string PrefabsRoot = "Assets/#Project/Prefabs/Chambre";

    // couleur, lissage, métal, émissif, texture (chemin relatif à ModelsRoot)
    static readonly Dictionary<string, (Color c, float s, float m, bool emissive, string tex)> Palette = new()
    {
        {"WoodDark", (new Color(0.200f, 0.120f, 0.080f), 0.250f, 0.000f, false, "")},
        {"WoodMid", (new Color(0.340f, 0.210f, 0.120f), 0.300f, 0.000f, false, "")},
        {"WoodWorn", (new Color(0.460f, 0.320f, 0.200f), 0.200f, 0.000f, false, "")},
        {"IronBlack", (new Color(0.090f, 0.090f, 0.100f), 0.400f, 0.700f, false, "")},
        {"Brass", (new Color(0.720f, 0.570f, 0.240f), 0.600f, 0.800f, false, "")},
        {"Mattress", (new Color(0.800f, 0.770f, 0.660f), 0.050f, 0.000f, false, "")},
        {"Sheet", (new Color(0.740f, 0.720f, 0.640f), 0.050f, 0.000f, false, "")},
        {"Pillow", (new Color(0.840f, 0.820f, 0.740f), 0.050f, 0.000f, false, "")},
        {"Blanket", (new Color(0.850f, 0.850f, 0.800f), 0.050f, 0.000f, false, "Lit/Blanket.png")},
        {"Curtain", (new Color(0.950f, 0.950f, 0.950f), 0.100f, 0.000f, false, "RideauxFermes/Curtain.png")},
        {"PillowStain", (new Color(0.700f, 0.640f, 0.500f), 0.050f, 0.000f, false, "")},
        {"Cord", (new Color(0.580f, 0.460f, 0.240f), 0.300f, 0.100f, false, "")},
        {"Ceramic", (new Color(0.760f, 0.730f, 0.640f), 0.600f, 0.000f, false, "")},
        {"LampShade", (new Color(1.000f, 0.800f, 0.500f), 0.100f, 0.000f, true, "")},
        {"Bulb", (new Color(1.000f, 0.920f, 0.720f), 0.500f, 0.000f, true, "")},
        {"Glass", (new Color(0.600f, 0.700f, 0.720f), 0.900f, 0.000f, false, "")},
        {"Water", (new Color(0.620f, 0.780f, 0.740f), 0.850f, 0.000f, false, "")},
        {"Amber", (new Color(0.620f, 0.320f, 0.070f), 0.700f, 0.000f, false, "")},
        {"Cap", (new Color(0.900f, 0.900f, 0.860f), 0.400f, 0.000f, false, "")},
        {"Paper", (new Color(0.860f, 0.820f, 0.700f), 0.050f, 0.000f, false, "")},
        {"Stain", (new Color(0.400f, 0.300f, 0.200f), 0.300f, 0.000f, false, "")},
        {"Inside", (new Color(0.060f, 0.045f, 0.040f), 0.050f, 0.000f, false, "")},
        {"Portrait", (new Color(1.000f, 1.000f, 1.000f), 0.350f, 0.000f, false, "CadrePortrait/Portrait.png")},
        {"Diploma", (new Color(1.000f, 1.000f, 1.000f), 0.350f, 0.000f, false, "CadreDiplome/Diploma.png")},
        {"Mirror", (new Color(1.000f, 1.000f, 1.000f), 0.920f, 0.350f, false, "Miroir/Mirror.png")},
        {"Rug", (new Color(1.000f, 1.000f, 1.000f), 0.050f, 0.000f, false, "Tapis/Rug.png")},
        {"Matte", (new Color(0.800f, 0.760f, 0.640f), 0.050f, 0.000f, false, "")},
        {"Coat", (new Color(0.800f, 0.780f, 0.680f), 0.050f, 0.000f, false, "")},
        {"CoatDark", (new Color(0.660f, 0.640f, 0.550f), 0.050f, 0.000f, false, "")},
        {"Robe", (new Color(0.340f, 0.300f, 0.220f), 0.050f, 0.000f, false, "")},
        {"RobeLapel", (new Color(0.200f, 0.170f, 0.140f), 0.050f, 0.000f, false, "")},
        {"Suit", (new Color(0.140f, 0.150f, 0.170f), 0.050f, 0.000f, false, "")},
        {"Button", (new Color(0.200f, 0.160f, 0.120f), 0.400f, 0.000f, false, "")},
        {"Slipper", (new Color(0.420f, 0.140f, 0.130f), 0.020f, 0.000f, false, "")},
        {"Sole", (new Color(0.120f, 0.100f, 0.090f), 0.100f, 0.000f, false, "")},
        {"Leather", (new Color(0.240f, 0.140f, 0.090f), 0.300f, 0.000f, false, "")},
        {"Strap", (new Color(0.140f, 0.090f, 0.060f), 0.250f, 0.000f, false, "")},
        {"BookRed", (new Color(0.450f, 0.120f, 0.120f), 0.150f, 0.000f, false, "")},
        {"BookGreen", (new Color(0.160f, 0.300f, 0.220f), 0.150f, 0.000f, false, "")},
        {"BookBlue", (new Color(0.140f, 0.200f, 0.340f), 0.150f, 0.000f, false, "")},
        {"BookBrown", (new Color(0.350f, 0.220f, 0.120f), 0.150f, 0.000f, false, "")},
        {"Pages", (new Color(0.820f, 0.780f, 0.650f), 0.020f, 0.000f, false, "")},
        {"ClockFace", (new Color(1.000f, 1.000f, 1.000f), 0.400f, 0.000f, false, "Reveil/AlarmFace.png")},
        {"ClockMetal", (new Color(0.550f, 0.500f, 0.400f), 0.550f, 0.700f, false, "")},
        {"ClockRed", (new Color(0.600f, 0.120f, 0.100f), 0.500f, 0.200f, false, "")},
        {"BinMetal", (new Color(0.350f, 0.370f, 0.380f), 0.450f, 0.600f, false, "")},
        {"PaperBall", (new Color(0.840f, 0.820f, 0.740f), 0.020f, 0.000f, false, "")},
        {"Pill", (new Color(0.920f, 0.920f, 0.880f), 0.400f, 0.000f, false, "")},
    };

    static readonly string[] Names = { "Lit", "TableDeNuit", "LampeChevet", "Armoire", "Rideaux", "RideauxFermes", "CadrePortrait", "CadreDiplome", "Miroir", "Tapis", "PorteRobe", "Blouse", "Pantoufles", "Reveil", "Livres", "Valise", "Corbeille" };

    // collisions : nom, centre, taille
    static readonly (string name, Vector3 center, Vector3 size)[] Colliders =
    {
        ("Lit", new Vector3(0.000f, 0.310f, 0.000f), new Vector3(1.020f, 0.620f, 2.060f)),
        ("Lit", new Vector3(0.000f, 0.650f, -1.000f), new Vector3(1.020f, 1.300f, 0.070f)),
        ("TableDeNuit", new Vector3(0.000f, 0.320f, 0.030f), new Vector3(0.500f, 0.640f, 0.460f)),
        ("Armoire", new Vector3(0.000f, 1.040f, 0.000f), new Vector3(1.400f, 2.090f, 0.600f)),
        ("Valise", new Vector3(0.000f, 0.110f, 0.000f), new Vector3(0.600f, 0.220f, 0.400f)),
    };

    // lumières : nom, position, couleur, portée, intensité
    static readonly (string name, Vector3 pos, Color color, float range, float intensity)[] Lights =
    {
        ("LampeChevet", new Vector3(0.000f, 0.320f, 0.000f), new Color(1.000f, 0.720f, 0.400f), 4.500f, 2.000f),
    };

    // textures d'images : on évite qu'elles bavent sur les bords
    static readonly string[] ClampTextures = { "Portrait.png", "Diploma.png", "Mirror.png", "AlarmFace.png" };

    static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + child))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    [MenuItem("Tools/Jeu/Chambre/Générer les prefabs de la chambre")]
    public static void BuildAll()
    {
        if (!AssetDatabase.IsValidFolder(ModelsRoot))
        {
            Debug.LogError("Dossier introuvable : " + ModelsRoot + " (glisse le dossier Chambre du zip dans Assets/#Project/Models)");
            return;
        }

        EnsureFolder("Assets/#Project", "Prefabs");
        EnsureFolder("Assets/#Project/Prefabs", "Chambre");
        EnsureFolder(ModelsRoot, "Materials");

        // textures : bords non répétés pour les images encadrées
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ModelsRoot }))
        {
            string tp = AssetDatabase.GUIDToAssetPath(guid);
            foreach (string clamp in ClampTextures)
            {
                if (tp.EndsWith("/" + clamp))
                {
                    TextureImporter ti = AssetImporter.GetAtPath(tp) as TextureImporter;
                    if (ti != null && ti.wrapMode != TextureWrapMode.Clamp)
                    {
                        ti.wrapMode = TextureWrapMode.Clamp;
                        ti.SaveAndReimport();
                    }
                }
            }
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Dictionary<string, Material> mats = new Dictionary<string, Material>();
        foreach (KeyValuePair<string, (Color c, float s, float m, bool emissive, string tex)> kv in Palette)
        {
            string p = MatFolder + "/Chambre_" + kv.Key + ".mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(p);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, p);
            }
            mat.shader = shader;

            Color baseColor = kv.Value.c;
            if (!string.IsNullOrEmpty(kv.Value.tex))
            {
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(ModelsRoot + "/" + kv.Value.tex);
                if (tex != null)
                {
                    if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
                    if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
                    baseColor = Color.white;
                }
                else
                {
                    Debug.LogWarning("Texture introuvable : " + ModelsRoot + "/" + kv.Value.tex);
                }
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", baseColor);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", kv.Value.s);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", kv.Value.m);
            if (kv.Value.emissive)
            {
                mat.EnableKeyword("_EMISSION");
                if (mat.HasProperty("_EmissionColor")) mat.SetColor("_EmissionColor", kv.Value.c * 1.8f);
            }
            EditorUtility.SetDirty(mat);
            mats[kv.Key] = mat;
        }

        foreach (string name in Names)
        {
            string modelPath = ModelsRoot + "/" + name + "/" + name + ".obj";
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (model == null)
            {
                Debug.LogWarning("Modèle introuvable : " + modelPath);
                continue;
            }

            GameObject go = Object.Instantiate(model);
            go.name = "Chambre_" + name;

            foreach (MeshRenderer r in go.GetComponentsInChildren<MeshRenderer>())
            {
                Material[] src = r.sharedMaterials;
                Material[] dst = new Material[src.Length];
                for (int i = 0; i < src.Length; i++)
                {
                    Material found;
                    dst[i] = (src[i] != null && mats.TryGetValue(src[i].name, out found)) ? found : src[i];
                }
                r.sharedMaterials = dst;
            }

            foreach ((string name, Vector3 center, Vector3 size) c in Colliders)
            {
                if (c.name != name) continue;
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.center = c.center;
                bc.size = c.size;
            }

            foreach ((string name, Vector3 pos, Color color, float range, float intensity) l in Lights)
            {
                if (l.name != name) continue;
                GameObject lightObj = new GameObject(name + "Light");
                lightObj.transform.SetParent(go.transform, false);
                lightObj.transform.localPosition = l.pos;
                Light light = lightObj.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = l.color;
                light.range = l.range;
                light.intensity = l.intensity;
            }

            string prefabPath = PrefabsRoot + "/Chambre_" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            Debug.Log("Prefab créé : " + prefabPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
}
#endif
