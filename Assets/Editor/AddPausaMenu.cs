using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Adiciona o objeto MenuPausa (com PausaMenu) nas fases. Uso em lote:
// -batchmode -nographics -quit -executeMethod AddPausaMenu.Run
public static class AddPausaMenu
{
    static readonly string[] Cenas =
    {
        "Assets/_Project/Scenes/Fase1.unity",
        "Assets/_Project/Scenes/Fase2.unity",
    };

    public static void Run()
    {
        foreach (string path in Cenas)
        {
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

            if (Object.FindFirstObjectByType<PausaMenu>() != null)
            {
                Debug.Log("[AddPausaMenu] Já existe em " + path);
                continue;
            }

            GameObject go = new GameObject("MenuPausa");
            go.AddComponent<PausaMenu>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AddPausaMenu] Adicionado em " + path);
        }
    }
}
