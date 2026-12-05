using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Configura os sprites do Dungeon Sprites Pack (CC0) e troca a arte dos prefabs e das cenas.
// Uso em lote: -batchmode -nographics -quit -executeMethod SpriteSwap.Run
public static class SpriteSwap
{
    const string PackRoot = "Assets/_Project/Art/DungeonSprites";
    const string PrefabRoot = "Assets/_Project/Prefabs";
    const int Cell = 256;

    // nome do objeto -> (arquivo do pack, coluna, linha; linha 0 = topo da folha)
    static readonly Dictionary<string, (string file, int col, int row)> Map = new Dictionary<string, (string, int, int)>
    {
        { "Player",   ("Characters/characters.png", 0, 0) },
        { "Monstro",  ("Characters/enemies_1.png",  0, 4) },
        { "Orbe",     ("Props/props.png",           1, 0) },
        { "Parede",   ("Walls/walls_gray.png",      4, 3) },
        { "Projetil", ("Characters/weapons.png",    0, 0) },
    };

    static readonly string[] Scenes =
    {
        "Assets/_Project/Scenes/Fase1.unity",
        "Assets/_Project/Scenes/Fase2.unity",
    };

    public static void Run()
    {
        try
        {
            ConfigureImports();
            SwapPrefabs();
            SwapScenes();
            AssetDatabase.SaveAssets();
            Debug.Log("[SpriteSwap] Concluído.");
        }
        catch (Exception e)
        {
            Debug.LogError("[SpriteSwap] Falhou: " + e);
            throw;
        }
    }

    static void ConfigureImports()
    {
        string[] pngs = Directory.GetFiles(PackRoot, "*.png", SearchOption.AllDirectories);
        foreach (string fullPath in pngs)
        {
            string assetPath = fullPath.Replace('\\', '/');
            var (w, h) = ReadPngSize(fullPath);

            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = Cell;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            importer.alphaIsTransparency = true;

            string baseName = Path.GetFileNameWithoutExtension(assetPath);
            var rects = new List<SpriteMetaData>();
            for (int row = 0; row < h / Cell; row++)
            {
                for (int col = 0; col < w / Cell; col++)
                {
                    rects.Add(new SpriteMetaData
                    {
                        name = $"{baseName}_r{row}_c{col}",
                        rect = new Rect(col * Cell, h - (row + 1) * Cell, Cell, Cell),
                        alignment = (int)SpriteAlignment.Center,
                        pivot = new Vector2(0.5f, 0.5f),
                    });
                }
            }
            importer.spritesheet = rects.ToArray();
            importer.SaveAndReimport();
        }
        Debug.Log("[SpriteSwap] Imports configurados: " + pngs.Length + " arquivos.");
    }

    static Sprite FindSprite(string file, int col, int row)
    {
        string assetPath = PackRoot + "/" + file;
        string baseName = Path.GetFileNameWithoutExtension(file);
        string wanted = $"{baseName}_r{row}_c{col}";
        Sprite sprite = AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<Sprite>().FirstOrDefault(s => s.name == wanted);
        if (sprite == null) throw new Exception("Sprite não encontrado: " + wanted + " em " + assetPath);
        return sprite;
    }

    static void SwapPrefabs()
    {
        foreach (var entry in Map)
        {
            string prefabPath = $"{PrefabRoot}/{entry.Key}.prefab";
            Sprite target = FindSprite(entry.Value.file, entry.Value.col, entry.Value.row);

            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                SpriteRenderer[] renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
                if (renderers.Length == 0) throw new Exception("Sem SpriteRenderer em " + prefabPath);
                foreach (var sr in renderers) sr.sprite = target;
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
            Debug.Log("[SpriteSwap] Prefab " + entry.Key + " -> " + target.name);
        }
    }

    static void SwapScenes()
    {
        foreach (string scenePath in Scenes)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            int changed = 0;
            foreach (GameObject go in scene.GetRootGameObjects())
            {
                foreach (SpriteRenderer sr in go.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    string key = KeyFor(sr.gameObject);
                    if (key == null || !Map.ContainsKey(key)) continue;

                    Sprite target = FindSprite(Map[key].file, Map[key].col, Map[key].row);
                    if (sr.sprite != target)
                    {
                        sr.sprite = target;
                        changed++;
                    }
                }
            }
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[SpriteSwap] Cena " + scenePath + ": " + changed + " sprites trocados.");
        }
    }

    // Nome do prefab de origem (se for instância) ou do próprio objeto, sem sufixo " (n)".
    static string KeyFor(GameObject go)
    {
        GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(go);
        string name = source != null ? source.name : go.name;
        int paren = name.IndexOf(" (", StringComparison.Ordinal);
        if (paren > 0) name = name.Substring(0, paren);
        return name;
    }

    // Lê largura e altura do cabeçalho PNG (IHDR), sem depender do importador.
    static (int w, int h) ReadPngSize(string path)
    {
        using (var fs = File.OpenRead(path))
        using (var br = new BinaryReader(fs))
        {
            br.ReadBytes(16);
            int w = ReadBigEndian(br);
            int h = ReadBigEndian(br);
            return (w, h);
        }
    }

    static int ReadBigEndian(BinaryReader br)
    {
        byte[] b = br.ReadBytes(4);
        return (b[0] << 24) | (b[1] << 16) | (b[2] << 8) | b[3];
    }
}
