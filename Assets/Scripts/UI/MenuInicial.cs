using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Justiceiro
{
    /// <summary>Menu inicial do jogo — IMGUI puro, sem prefabs.</summary>
    public class MenuInicial : MonoBehaviour
    {
        public string cenaJogo = "Favela";
        Texture2D _px;
        bool _painelAjustes;
        bool _autoteste;

        void Start()
        {
            GameManager.TravarCursor(false);
            Time.timeScale = 1f;
            _px = new Texture2D(1, 1);
            _px.SetPixel(0, 0, Color.white);
            _px.Apply();

            foreach (var arg in System.Environment.GetCommandLineArgs())
            {
                if (arg == "-justiceiroajustes") _autoteste = true;
            }

            if (_autoteste) StartCoroutine(AutotestarAjustes());
        }

        void Update()
        {
            if (_autoteste) return;

            if (_painelAjustes)
            {
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.A))
                {
                    _painelAjustes = false;
                    return;
                }

                if (Input.GetKeyDown(KeyCode.LeftBracket)) Ajustes.PassoSensibilidade(-1);
                if (Input.GetKeyDown(KeyCode.RightBracket)) Ajustes.PassoSensibilidade(1);
                if (Input.GetKeyDown(KeyCode.Minus)) Ajustes.PassoVolume(-1);
                if (Input.GetKeyDown(KeyCode.Equals)) Ajustes.PassoVolume(1);
                return;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                _painelAjustes = true;
                Sfx.Tocar("arma_troca", 0.4f, 1.2f);
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Application.Quit();
                return;
            }

            bool comecar = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)
                           || Input.GetMouseButtonDown(0);

            if (comecar)
            {
                Sfx.Tocar("arma_troca", 0.5f, 1.4f);
                SceneManager.LoadScene(cenaJogo);
            }
        }

        /// <summary>
        /// Prova da tela de ajustes: grava os valores, aperta o mesmo caminho das teclas,
        /// confere o que ficou no PlayerPrefs, tira o print e devolve os valores originais.
        /// </summary>
        IEnumerator AutotestarAjustes()
        {
            const string png = "D:/Build/evidence/justiceiro-ajustes-2026-11-23.png";
            float sensAntes = Ajustes.Sensibilidade;
            float volAntes = Ajustes.Volume;
            _painelAjustes = true;

            Debug.Log($"[AJUSTES] inicio sens={sensAntes:0.0} vol={volAntes:0.00}");
            yield return null;

            Ajustes.PassoSensibilidade(1);
            Ajustes.PassoSensibilidade(1);
            Ajustes.PassoVolume(-1);
            Ajustes.Esquecer();

            float sensPrefs = PlayerPrefs.GetFloat(Ajustes.ChaveSensibilidade, -1f);
            float volPrefs = PlayerPrefs.GetFloat(Ajustes.ChaveVolume, -1f);
            Debug.Log($"[AJUSTES] depois painel={_painelAjustes} linha_sens='{Ajustes.EtiquetaSensibilidade}' " +
                      $"linha_vol='{Ajustes.EtiquetaVolume}' prefs_sens={sensPrefs:0.0} prefs_vol={volPrefs:0.00} " +
                      $"passo={Ajustes.SensPasso:0.0}");

            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(png);
            yield return new WaitForSecondsRealtime(1.2f);
            Debug.Log($"[AJUSTES] print={png} existe={System.IO.File.Exists(png)}");

            Ajustes.DefinirSensibilidade(sensAntes);
            Ajustes.DefinirVolume(volAntes);
            Ajustes.Esquecer();
            Debug.Log($"[AJUSTES] restaurado sens={Ajustes.Sensibilidade:0.0} vol={Ajustes.Volume:0.00}");

            yield return new WaitForSecondsRealtime(0.3f);
            Application.Quit();
        }

        void OnGUI()
        {
            float W = Screen.width, H = Screen.height;
            if (_px == null)
            {
                _px = new Texture2D(1, 1);
                _px.SetPixel(0, 0, Color.white);
                _px.Apply();
            }

            void Caixa(Rect r, Color c)
            {
                var old = GUI.color;
                GUI.color = c;
                GUI.DrawTexture(r, _px);
                GUI.color = old;
            }

            Color vermelho = new Color(0.85f, 0.16f, 0.12f);
            Color fundo = new Color(0.02f, 0.025f, 0.045f, 0.82f);

            Caixa(new Rect(0, 0, W, H), new Color(0.03f, 0.035f, 0.05f, 0.985f));

            // faixa superior do brasão
            Caixa(new Rect(0, 0, W, 10f), vermelho);
            Caixa(new Rect(0, H - 10f, W, 10f), vermelho);

            var titulo = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(H * 0.085f), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            var sub = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(H * 0.028f), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            var corpo = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(H * 0.022f), alignment = TextAnchor.MiddleCenter };
            var dica = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(H * 0.026f), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };

            var old = GUI.color;
            float tituloY = H * 0.22f;
            float tituloAltura = titulo.fontSize * 1.2f;
            GUI.color = vermelho;
            GUI.Label(new Rect(0, tituloY, W, tituloAltura), "JUSTICEIRO", titulo);
            GUI.color = Color.white;
            GUI.Label(new Rect(0, tituloY + tituloAltura + H * 0.02f, W, H * 0.04f), "O P A Ç Ã O   M O R R O   D A   M A N G U E I R A", sub);
            GUI.color = new Color(1f, 0.85f, 0.45f);
            GUI.Label(new Rect(0, H * 0.40f, W, dica.fontSize + 6), "—  CORPO MILITAR DO ESTADO DO RIO DE JANEIRO (BOPE)  —", corpo);
            GUI.color = old;

            float by = H * 0.52f;
            Caixa(new Rect(W * 0.5f - 300f, by - 16f, 600f, H * 0.22f), fundo);
            Caixa(new Rect(W * 0.5f - 300f, by - 16f, 600f, 6f), vermelho);

            GUI.color = new Color(1f, 1f, 1f, 0.95f);
            GUI.Label(new Rect(0, by, W, H * 0.05f), "O MORRO ESTÁ NAS MÃOS DA MILÍCIA. LIMPA A CASA GRUPO POR GRUPO.", corpo);
            GUI.Label(new Rect(0, by + H * 0.06f, W, H * 0.04f), "A T I V I D A D E   P E N A L:   CÁRCERE PRIVADO   /   TRÁFICO DE ARMAS", corpo);

            GUI.color = new Color(0.55f, 0.85f, 1f, 0.85f);
            GUI.Label(new Rect(0, by + H * 0.115f, W, H * 0.04f),
                "WASD move  •  SHIFT corre  •  ESPAÇO pulo duplo  •  CTRL ESQ dash  •  TAB roda de armas  •  E execução", corpo);
            GUI.color = old;

            if (!_painelAjustes)
            {
                float pulso = 0.55f + Mathf.PingPong(Time.time * 1.8f, 0.45f);
                GUI.color = new Color(1f, 0.9f, 0.45f, pulso);
                GUI.Label(new Rect(0, H * 0.80f, W, dica.fontSize + 8), "ESPAÇO  —  ENTRAR EM OPERAÇÃO", dica);

                GUI.color = new Color(1f, 1f, 1f, 0.55f);
                GUI.Label(new Rect(0, H * 0.86f, W, H * 0.03f), "CLIQUE PARA COMEÇAR  •  A PARA AJUSTES  •  ESC PARA SAIR", corpo);
                GUI.color = old;
                return;
            }

            // tela de ajustes: sensibilidade do mouse e volume geral
            Caixa(new Rect(0, 0, W, H), new Color(0.015f, 0.02f, 0.035f, 0.94f));
            Caixa(new Rect(W * 0.5f - 330f, H * 0.26f, 660f, H * 0.44f), fundo);
            Caixa(new Rect(W * 0.5f - 330f, H * 0.26f, 660f, 6f), vermelho);

            var tituloAjustes = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(H * 0.052f),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };

            GUI.color = vermelho;
            GUI.Label(new Rect(0, H * 0.30f, W, H * 0.08f), "AJUSTES", tituloAjustes);

            GUI.color = new Color(1f, 0.9f, 0.45f);
            GUI.Label(new Rect(0, H * 0.42f, W, H * 0.05f), Ajustes.EtiquetaSensibilidade, dica);
            GUI.color = new Color(0.55f, 0.85f, 1f, 0.85f);
            GUI.Label(new Rect(0, H * 0.47f, W, H * 0.04f), "[   ]  —  MENOS / MAIS", corpo);

            GUI.color = new Color(1f, 0.9f, 0.45f);
            GUI.Label(new Rect(0, H * 0.55f, W, H * 0.05f), Ajustes.EtiquetaVolume, dica);
            GUI.color = new Color(0.55f, 0.85f, 1f, 0.85f);
            GUI.Label(new Rect(0, H * 0.60f, W, H * 0.04f), "-   =  —  MENOS / MAIS", corpo);

            GUI.color = new Color(1f, 1f, 1f, 0.6f);
            GUI.Label(new Rect(0, H * 0.655f, W, H * 0.03f), "OS VALORES FICAM SALVOS PARA A PRÓXIMA OPERAÇÃO", corpo);
            GUI.Label(new Rect(0, H * 0.75f, W, dica.fontSize + 8), "ESC  —  VOLTAR AO MENU", dica);

            GUI.color = old;
        }
    }
}