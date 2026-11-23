using UnityEditor;
using UnityEngine;

namespace Justiceiro.EditorTools
{
    /// <summary>
    /// Build de Windows em batch, para o pacote jogavel sair sempre do mesmo jeito:
    /// Unity.exe -batchmode -quit -projectPath <pasta> -executeMethod Justiceiro.EditorTools.BuildJanela.Build
    /// </summary>
    public static class BuildJanela
    {
        const string Saida = "D:/Build/justiceiro-ajustes-2026-11-23/Justiceiro.exe";

        static readonly string[] Cenas =
        {
            "Assets/Cenas/Menu.unity",
            "Assets/Cenas/Favela.unity",
        };

        public static void Build()
        {
            var relatorio = BuildPipeline.BuildPlayer(
                Cenas, Saida, BuildTarget.StandaloneWindows64, BuildOptions.None);

            var resumo = relatorio.summary;
            Debug.Log($"JUSTICEIRO BUILD resultado={resumo.result} erros={resumo.totalErrors} " +
                      $"bytes={resumo.totalSize} saida={Saida}");

            EditorApplication.Exit(resumo.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }
    }
}
