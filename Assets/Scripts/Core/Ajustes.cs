using UnityEngine;

namespace Justiceiro
{
    /// <summary>
    /// Ajustes do jogador que sobrevivem ao fechar o jogo: sensibilidade do mouse e volume geral.
    /// O menu desenha o painel, o <see cref="PlayerController"/> le a sensibilidade e o
    /// <see cref="Sfx"/> multiplica todo som pelo volume.
    /// </summary>
    public static class Ajustes
    {
        public const float SensMin = 0.5f;
        public const float SensMax = 8f;
        public const float SensPasso = 0.1f;
        public const float VolMin = 0f;
        public const float VolMax = 1f;
        public const float VolPasso = 0.1f;
        public const float SensPadrao = 2.4f;
        public const float VolPadrao = 1f;

        public const string ChaveSensibilidade = "justiceiro.sensibilidade";
        public const string ChaveVolume = "justiceiro.volume";

        static float _sensibilidade = SensPadrao;
        static float _volume = VolPadrao;
        static bool _lido;

        public static float Sensibilidade
        {
            get { Ler(); return _sensibilidade; }
        }

        public static float Volume
        {
            get { Ler(); return _volume; }
        }

        public static void DefinirSensibilidade(float valor)
        {
            Ler();
            _sensibilidade = Mathf.Clamp(Mathf.Round(valor / SensPasso) * SensPasso, SensMin, SensMax);
            Gravar();
        }

        public static void DefinirVolume(float valor)
        {
            Ler();
            _volume = Mathf.Clamp(Mathf.Round(valor / VolPasso) * VolPasso, VolMin, VolMax);
            Gravar();
        }

        /// <summary>Um passo de sensibilidade; negativa para baixo (mesma chamada da tecla e do autoteste).</summary>
        public static void PassoSensibilidade(int sentido)
        {
            DefinirSensibilidade(Sensibilidade + SensPasso * Mathf.Sign(sentido));
        }

        public static void PassoVolume(int sentido)
        {
            DefinirVolume(Volume + VolPasso * Mathf.Sign(sentido));
        }

        public static string EtiquetaSensibilidade => $"SENSIBILIDADE DO MOUSE: {Sensibilidade:0.0}";
        public static string EtiquetaVolume => $"VOLUME GERAL: {Mathf.RoundToInt(Volume * 100f)}%";

        /// <summary>Esquece o valor em memoria para reler do PlayerPrefs (usado pelo autoteste).</summary>
        public static void Esquecer() => _lido = false;

        static void Ler()
        {
            if (_lido) return;
            _lido = true;
            _sensibilidade = Mathf.Clamp(PlayerPrefs.GetFloat(ChaveSensibilidade, SensPadrao), SensMin, SensMax);
            _volume = Mathf.Clamp(PlayerPrefs.GetFloat(ChaveVolume, VolPadrao), VolMin, VolMax);
        }

        static void Gravar()
        {
            PlayerPrefs.SetFloat(ChaveSensibilidade, _sensibilidade);
            PlayerPrefs.SetFloat(ChaveVolume, _volume);
            PlayerPrefs.Save();
        }
    }
}
