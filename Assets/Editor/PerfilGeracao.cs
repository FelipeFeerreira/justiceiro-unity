using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Justiceiro.EditorTools
{
    /// <summary>
    /// Mede a passada de geracao procedural da fase (LevelBuilder.Construir) e
    /// grava os numeros no log. Serve para o README/publicacao ter numero medido
    /// em vez de estimativa.
    /// Batch: Unity.exe -batchmode -quit -projectPath <pasta>
    ///        -executeMethod Justiceiro.EditorTools.PerfilGeracao.Perfil
    ///        -logFile D:/Build/logs/justiceiro-perfil-AAAA-MM-DD-HHmm.log
    /// </summary>
    public static class PerfilGeracao
    {
        [MenuItem("Justiceiro/Perfil da Geracao")]
        public static void Perfil()
        {
            // Duas passadas: a primeira inclui cache frio da ProcArt, a segunda e a
            // passada "quente" que o menu Reconstruir Fase faz no dia a dia.
            for (int passada = 1; passada <= 2; passada++)
            {
                var relogio = System.Diagnostics.Stopwatch.StartNew();
                LevelBuilder.Construir(false);
                relogio.Stop();

                var objetos = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Exclude);
                var malhas = Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude);
                var renderizadores = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude);
                var colliders = Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude);
                long tris = 0;
                foreach (var mf in malhas)
                    if (mf.sharedMesh != null) tris += mf.sharedMesh.triangles.Length / 3;

                Debug.Log($"[PERFIL] passada={passada} geracao_ms={relogio.ElapsedMilliseconds} " +
                          $"objetos={objetos.Length} malhas={malhas.Length} triangulos={tris} " +
                          $"renderizadores={renderizadores.Length} colliders={colliders.Length}");
            }

            EditorApplication.Exit(0);
        }
    }
}
