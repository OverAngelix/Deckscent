using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Ambiance de nuit du camp (docs/sons.md), synthétisée en temps réel, sans musique (choix de
    /// l'utilisateur : « un truc plus nature ») : le vent dans les arbres, qui enfle et retombe ;
    /// des grillons en trilles irrégulières ; une chouette de temps en temps ; rarement, un hurlement
    /// au loin. Le feu de camp reste muet (crépitement synthétisé essayé puis refusé).
    ///
    /// Générée dans <see cref="OnAudioFilterRead"/> (fil audio) sur une AudioSource sans clip, en
    /// stéréo. Sort sur la piste Musique du mixer : au camp, elle tient lieu de musique.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class CampAmbience : MonoBehaviour
    {
        [Header("Mélange")]
        [Tooltip("Volume du vent.")]
        [SerializeField, Range(0f, 1f)] float windLevel = 0.14f;
        [Tooltip("Volume des grillons.")]
        [SerializeField, Range(0f, 1f)] float cricketLevel = 0.035f;
        [Tooltip("Volume de la chouette.")]
        [SerializeField, Range(0f, 1f)] float owlLevel = 0.12f;
        [Tooltip("Volume du hurlement lointain.")]
        [SerializeField, Range(0f, 1f)] float howlLevel = 0.05f;

        [Header("Rythme")]
        [Tooltip("Secondes entre deux appels de la chouette (au hasard entre ces deux valeurs).")]
        [SerializeField] Vector2 owlInterval = new Vector2(14f, 32f);
        [Tooltip("Secondes entre deux hurlements lointains (au hasard entre ces deux valeurs).")]
        [SerializeField] Vector2 howlInterval = new Vector2(45f, 100f);
        [Tooltip("Durée du fondu d'entrée (secondes).")]
        [SerializeField, Min(0f)] float fadeIn = 3f;
        [Tooltip("Graine du hasard (-1 = différent à chaque lancement).")]
        [SerializeField] int seed = -1;

        const float Tau = Mathf.PI * 2f;
        const int Crickets = 3;
        const float EchoTime = 0.37f, EchoFeedback = 0.35f;

        /// <summary>Un grillon : sa note, sa place, son rythme ; il chante par trilles puis se tait.</summary>
        struct Cricket
        {
            public float Freq, Pan, ChirpPeriod, Phase, ChirpClock, Singing, Rest;
        }

        /// <summary>Un cri (chouette ou hurlement) en cours : sa forme, son âge, sa place.</summary>
        struct Call
        {
            public bool Alive, Howl;
            public float Age, Duration, Phase, Pan, Amp;
        }

        // Tout ce qui suit est lu et écrit sur le fil audio.
        readonly Cricket[] _crickets = new Cricket[Crickets];
        Call _owl, _howl;
        float[] _echoL, _echoR;
        int _echoPos;
        System.Random _rng;
        double _t;
        float _gain, _sampleRate = 48000f;
        float _windL, _windL2, _windR, _windR2, _gust, _gustTarget, _gustClock;
        float _nextOwl, _nextHowl;
        float _gainSpeed = 1f;

        /// <summary>Volume du fondu d'entrée, de 0 à 1 (tests).</summary>
        public float Gain => _gain;

        void Awake()
        {
            _sampleRate = AudioSettings.outputSampleRate;
            _rng = seed >= 0 ? new System.Random(seed) : new System.Random();
            _echoL = new float[Mathf.Max(1, (int)(EchoTime * _sampleRate))];
            _echoR = new float[_echoL.Length];
            _gainSpeed = 1f / Mathf.Max(fadeIn, 0.01f);
            for (var i = 0; i < Crickets; i++)
                _crickets[i] = new Cricket
                {
                    Freq = Range(4100f, 4900f),
                    Pan = Range(0.15f, 0.85f),
                    ChirpPeriod = Range(0.38f, 0.62f),
                    Singing = Range(0f, 6f),
                    Rest = 0f,
                };
            _nextOwl = Range(4f, owlInterval.y);
            _nextHowl = Range(howlInterval.x * 0.5f, howlInterval.y);
            var source = GetComponent<AudioSource>();
            source.clip = null;
            source.loop = true;
            source.spatialBlend = 0f;
            if (!source.isPlaying)
                source.Play();
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            if (_echoL == null || _rng == null)
                return;
            var dt = 1f / _sampleRate;
            for (var i = 0; i < data.Length; i += channels)
            {
                Sample(dt, out var l, out var r);
                if (channels == 1)
                    data[i] = (l + r) * 0.5f;
                else
                {
                    data[i] = l;
                    data[i + 1] = r;
                    for (var c = 2; c < channels; c++)
                        data[i + c] = 0f;
                }
            }
        }

        void Sample(float dt, out float left, out float right)
        {
            _t += dt;
            _gain = Mathf.MoveTowards(_gain, 1f, _gainSpeed * dt);

            // Vent : deux bruits blancs (gauche, droite) passés deux fois en passe-bas, une rafale
            // qui dérive lentement vers une cible tirée au hasard toutes les quelques secondes.
            _gustClock -= dt;
            if (_gustClock <= 0f)
            {
                _gustTarget = Range(0.25f, 1f);
                _gustClock = Range(2.5f, 6f);
            }
            _gust += (_gustTarget - _gust) * dt * 0.4f;
            var k1 = 0.012f * 22050f / _sampleRate * (0.6f + _gust);
            var k2 = 0.04f * 22050f / _sampleRate;
            _windL += (Noise() - _windL) * k1;
            _windL2 += (_windL - _windL2) * k2;
            _windR += (Noise() - _windR) * k1;
            _windR2 += (_windR - _windR2) * k2;
            var wind = 7f * windLevel * (0.35f + _gust);
            var l = _windL2 * wind;
            var r = _windR2 * wind;

            // Grillons : une note aiguë hachée en impulsions (~30 par seconde), par paquets de
            // quatre, répétés pendant une trille de quelques secondes, puis un silence.
            for (var i = 0; i < Crickets; i++)
            {
                ref var c = ref _crickets[i];
                if (c.Rest > 0f)
                {
                    c.Rest -= dt;
                    if (c.Rest <= 0f)
                        c.Singing = Range(2.5f, 7f);
                    continue;
                }
                c.Singing -= dt;
                if (c.Singing <= 0f)
                {
                    c.Rest = Range(1.5f, 6f);
                    continue;
                }
                c.ChirpClock += dt;
                if (c.ChirpClock >= c.ChirpPeriod)
                    c.ChirpClock -= c.ChirpPeriod;
                c.Phase = Frac(c.Phase + c.Freq * dt);
                var pulse = c.ChirpClock < 0.13f ? Mathf.Max(0f, Mathf.Sin(c.ChirpClock * Tau * 30f)) : 0f;
                var v = Mathf.Sin(Tau * c.Phase) * pulse * pulse * cricketLevel;
                l += v * (1f - c.Pan);
                r += v * c.Pan;
            }

            // Chouette (« hou… hou-hou ») et hurlement lointain, avec un écho : ils sont loin.
            _nextOwl -= dt;
            if (_nextOwl <= 0f && !_owl.Alive)
            {
                _owl = new Call { Alive = true, Duration = 1.6f, Pan = Range(0.1f, 0.9f), Amp = owlLevel };
                _nextOwl = Range(owlInterval.x, owlInterval.y);
            }
            _nextHowl -= dt;
            if (_nextHowl <= 0f && !_howl.Alive)
            {
                _howl = new Call { Alive = true, Howl = true, Duration = 3.4f, Pan = Range(0.2f, 0.8f), Amp = howlLevel };
                _nextHowl = Range(howlInterval.x, howlInterval.y);
            }
            float callL = 0f, callR = 0f;
            CallSample(ref _owl, dt, ref callL, ref callR);
            CallSample(ref _howl, dt, ref callL, ref callR);
            var el = _echoL[_echoPos];
            var er = _echoR[_echoPos];
            _echoL[_echoPos] = callL + er * EchoFeedback;
            _echoR[_echoPos] = callR + el * EchoFeedback;
            _echoPos = (_echoPos + 1) % _echoL.Length;
            l += callL + el * 0.5f;
            r += callR + er * 0.5f;

            var g = _gain * _gain;
            left = Mathf.Clamp(l, -1f, 1f) * g;
            right = Mathf.Clamp(r, -1f, 1f) * g;
        }

        /// <summary>
        /// Un cri. Chouette : trois « hou » (un long, une pause, deux brefs), note grave qui glisse
        /// un peu vers le bas. Hurlement : une note qui monte, tient en vibrant, puis retombe.
        /// </summary>
        void CallSample(ref Call c, float dt, ref float l, ref float r)
        {
            if (!c.Alive)
                return;
            c.Age += dt;
            if (c.Age >= c.Duration)
            {
                c.Alive = false;
                return;
            }
            float f, env;
            if (c.Howl)
            {
                var u = c.Age / c.Duration;
                f = Mathf.Lerp(330f, 560f, Mathf.SmoothStep(0f, 1f, u * 2.5f)) - 140f * Mathf.Max(0f, u - 0.7f) / 0.3f;
                f *= 1f + 0.012f * Mathf.Sin(c.Age * Tau * 5.5f);
                env = Mathf.SmoothStep(0f, 1f, u * 5f) * Mathf.SmoothStep(0f, 1f, (1f - u) * 3f);
            }
            else
            {
                // Hou (0 à 0,45 s), silence, hou (0,7 à 1,0), hou (1,1 à 1,5).
                var a = Hoot(c.Age, 0f, 0.45f);
                var b = Hoot(c.Age, 0.7f, 1.0f);
                var d = Hoot(c.Age, 1.1f, 1.5f);
                env = Mathf.Max(a, Mathf.Max(b, d));
                f = 390f - 40f * Mathf.Repeat(c.Age, 0.4f);
            }
            c.Phase = Frac(c.Phase + f * dt);
            var v = (Mathf.Sin(Tau * c.Phase) + 0.18f * Mathf.Sin(Tau * c.Phase * 2f) + 0.06f * Noise()) * env * c.Amp;
            l += v * (1f - c.Pan);
            r += v * c.Pan;
        }

        /// <summary>Enveloppe douce d'un « hou » entre `start` et `end` (secondes).</summary>
        static float Hoot(float t, float start, float end)
        {
            if (t < start || t > end)
                return 0f;
            var u = (t - start) / (end - start);
            return Mathf.Sin(u * Mathf.PI) * Mathf.Min(1f, u * 6f);
        }

        float Noise() => (float)_rng.NextDouble() * 2f - 1f;
        float Range(float a, float b) => a + (float)_rng.NextDouble() * (b - a);
        static float Frac(float x) => x - Mathf.Floor(x);
    }
}
