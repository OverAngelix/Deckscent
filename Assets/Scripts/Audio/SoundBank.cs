using System;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Effets sonores synthétisés (aucun fichier audio), fabriqués une fois à la première demande
    /// et gardés : bruits de pas, attaque du joueur, attaque du slime, pics, coup reçu. Joués par
    /// <see cref="SoundEmitter"/>, sur la piste Effets du mixer.
    ///
    /// Comme la musique du menu, c'est provisoire : pour un vrai son, remplacer le clip renvoyé ici
    /// par un AudioClip importé.
    /// </summary>
    public static class SoundBank
    {
        const int Rate = 44100;
        const float Tau = Mathf.PI * 2f;

        static AudioClip[] _steps;
        static AudioClip _attack, _slurp, _spikes, _hit, _howl, _growl, _stairs, _shatter, _drink, _golemRoar, _golemSlam, _rockThrow, _slayerCry, _bladeSwish, _clang;

        /// <summary>Quatre variantes de pas sur la pierre (tirer au hasard pour ne pas répéter le même son).</summary>
        public static AudioClip[] Steps => _steps != null && _steps[0] != null ? _steps : _steps = new[] { Step(1), Step(2), Step(3), Step(4) };

        /// <summary>Un pas au hasard.</summary>
        public static AudioClip RandomStep() => Steps[UnityEngine.Random.Range(0, Steps.Length)];

        /// <summary>L'attaque du joueur : un « whoosh » d'arme qui fend l'air.</summary>
        public static AudioClip Attack => Keep(ref _attack, MakeAttack);

        /// <summary>L'attaque du slime : un « slurp » mouillé.</summary>
        public static AudioClip Slurp => Keep(ref _slurp, MakeSlurp);

        /// <summary>Les pics d'une dalle qui sortent : raclement et tintement métalliques.</summary>
        public static AudioClip Spikes => Keep(ref _spikes, MakeSpikes);

        /// <summary>Le joueur prend un coup (monstre ou piège) : un impact sourd.</summary>
        public static AudioClip Hit => Keep(ref _hit, MakeHit);

        /// <summary>Le hurlement du loup-garou (réveil, appel des louveteaux) : une plainte qui monte puis retombe.</summary>
        public static AudioClip Howl => Keep(ref _howl, MakeHowl);

        /// <summary>Le grognement du loup-garou qui arme un coup ou se ramasse pour charger.</summary>
        public static AudioClip Growl => Keep(ref _growl, MakeGrowl);

        /// <summary>L'escalier s'ouvre : un raclement de pierre grave.</summary>
        public static AudioClip Stairs => Keep(ref _stairs, MakeStairs);

        /// <summary>Un vase ou une caisse qui se brise : un craquement sec puis des éclats qui tintent.</summary>
        public static AudioClip Shatter => Keep(ref _shatter, MakeShatter);

        /// <summary>Le joueur boit à une fontaine : quelques gorgées d'eau (bulles qui montent).</summary>
        public static AudioClip Drink => Keep(ref _drink, MakeDrink);

        /// <summary>Le rugissement du golem (réveil, fusion) : une voix de pierre très grave, noyée dans un broyage de roche.</summary>
        public static AudioClip GolemRoar => Keep(ref _golemRoar, MakeGolemRoar);

        /// <summary>L'onde de choc du golem (et la réception du bond du Slayer) : un coup sourd énorme, puis des cailloux.</summary>
        public static AudioClip GolemSlam => Keep(ref _golemSlam, MakeGolemSlam);

        /// <summary>Un poing ou un rocher qui fend l'air : un souffle grave qui passe.</summary>
        public static AudioClip RockThrow => Keep(ref _rockThrow, MakeRockThrow);

        /// <summary>Le cri de guerre du Slayer (réveil, frénésie, antre) : un grognement d'homme, grave et râpeux.</summary>
        public static AudioClip SlayerCry => Keep(ref _slayerCry, MakeSlayerCry);

        /// <summary>La lame du Slayer qui fend l'air : un sifflement aigu et rapide.</summary>
        public static AudioClip BladeSwish => Keep(ref _bladeSwish, MakeBladeSwish);

        /// <summary>Parade : le choc de deux lames, métal qui sonne.</summary>
        public static AudioClip Clang => Keep(ref _clang, MakeClang);

        /// <summary>
        /// Le clip gardé, ou un neuf s'il n'existe pas ou a été détruit (un clip fait en Play mode
        /// disparaît à la sortie du Play mode ; `??=` ne voit pas qu'un objet Unity est détruit).
        /// </summary>
        static AudioClip Keep(ref AudioClip clip, Func<AudioClip> make) => clip != null ? clip : clip = make();

        // --- Synthèse ---------------------------------------------------------------------

        /// <summary>
        /// Hurlement : une voix nasale (dent de scie filtrée par deux formants « ou » puis « a »)
        /// dont la hauteur monte d'une quinte, tient avec un vibrato, puis retombe. Un souffle par-dessus.
        /// </summary>
        static AudioClip MakeHowl()
        {
            var rng = new System.Random(11);
            const float duration = 2.2f;
            var data = new float[(int)(duration * Rate)];
            float phase = 0f, l1 = 0f, b1 = 0f, l2 = 0f, b2 = 0f, nl = 0f, nb = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var u = t / duration;
                // Hauteur : 220 Hz → 330 Hz en 0,5 s, tenue, puis chute vers 180 Hz.
                var pitch = u < 0.23f ? Mathf.Lerp(220f, 330f, Smooth01(u / 0.23f))
                    : u < 0.7f ? 330f : Mathf.Lerp(330f, 180f, Smooth01((u - 0.7f) / 0.3f));
                pitch *= 1f + 0.012f * Mathf.Sin(Tau * 5.5f * t) * Mathf.Clamp01((t - 0.4f) * 3f);
                phase += pitch / Rate;
                phase -= Mathf.Floor(phase);
                var saw = phase * 2f - 1f;
                // Formants : la gueule s'ouvre (« ou » → « a ») puis se referme.
                var open = Mathf.Sin(Mathf.PI * u);
                Filter(saw, Mathf.Lerp(400f, 800f, open), 0.25f, ref l1, ref b1);
                Filter(saw, Mathf.Lerp(900f, 1300f, open), 0.3f, ref l2, ref b2);
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 1500f, 0.6f, ref nl, ref nb);
                var env = Mathf.Clamp01(t / 0.15f) * Mathf.Clamp01((duration - t) / 0.5f);
                data[i] = (b1 + b2 * 0.6f + nb * 0.08f) * env;
            }
            return Make("Hurlement", data);
        }

        /// <summary>Grognement : un grondement grave et rugueux (bruit modulé très bas), 0,7 s.</summary>
        static AudioClip MakeGrowl()
        {
            var rng = new System.Random(5);
            const float duration = 0.7f;
            var data = new float[(int)(duration * Rate)];
            float low = 0f, band = 0f, phase = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                phase += 70f / Rate;
                var rattle = 0.5f + 0.5f * Mathf.Sin(Tau * 28f * t); // la gorge qui vibre
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 220f, 0.4f, ref low, ref band);
                var tone = Mathf.Sin(Tau * phase) * 0.4f;
                var env = Mathf.Clamp01(t / 0.08f) * Mathf.Clamp01((duration - t) / 0.25f);
                data[i] = (float)Math.Tanh((band * 3f + tone) * rattle * 2f) * env;
            }
            return Make("Grognement", data);
        }

        /// <summary>Escalier : une dalle de pierre qui glisse (bruit grave filtré, avec des à-coups), 1,2 s.</summary>
        static AudioClip MakeStairs()
        {
            var rng = new System.Random(23);
            const float duration = 1.2f;
            var data = new float[(int)(duration * Rate)];
            float low = 0f, band = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 160f + 60f * Mathf.Sin(Tau * 3f * t), 0.5f, ref low, ref band);
                var judder = 0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Tau * 7f * t));
                var env = Mathf.Clamp01(t / 0.1f) * Mathf.Clamp01((duration - t) / 0.4f);
                data[i] = band * judder * env;
            }
            return Make("Escalier", data);
        }

        /// <summary>Casse : un claquement de bruit large, puis des tintements aigus épars (éclats), 0,6 s.</summary>
        static AudioClip MakeShatter()
        {
            var rng = new System.Random(31);
            const float duration = 0.6f;
            var data = new float[(int)(duration * Rate)];
            float low = 0f, band = 0f;
            var chips = new (float at, float freq)[9];
            for (var k = 0; k < chips.Length; k++)
                chips[k] = (0.02f + (float)rng.NextDouble() * 0.4f, 2200f + (float)rng.NextDouble() * 2800f);
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 900f, 0.7f, ref low, ref band);
                var crack = band * Contact(t, 0.05f) * 2.5f;
                var tinkle = 0f;
                foreach (var (at, freq) in chips)
                    if (t > at)
                        tinkle += Mathf.Sin(Tau * freq * (t - at)) * Mathf.Exp(-(t - at) / 0.04f) * 0.35f;
                data[i] = crack + tinkle;
            }
            return Make("Casse", data);
        }

        /// <summary>Gorgées : trois « glouc » (sinus qui montent vite), 0,7 s.</summary>
        static AudioClip MakeDrink()
        {
            const float duration = 0.7f;
            var data = new float[(int)(duration * Rate)];
            var phase = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var k = Mathf.Floor(t / 0.22f);
                var local = t - k * 0.22f;
                var freq = 260f + 900f * local + 40f * k;
                phase += freq / Rate;
                data[i] = Mathf.Sin(Tau * phase) * Contact(local, 0.06f);
            }
            return Make("Gorgées", data);
        }

        /// <summary>
        /// Rugissement du golem, **rocailleux** (demande de l'utilisateur) : une voix de pierre très grave
        /// (impulsions de glotte à 40-55 Hz, irrégulières, à travers des formants « o » → « a » qui
        /// s'ouvrent), noyée dans un **broyage de roche** : des centaines de petits chocs de pierre
        /// (grains brefs, hauteurs au hasard) dont la densité suit la voix, et des cailloux qui
        /// tombent à la fin, 1,8 s.
        /// </summary>
        static AudioClip MakeGolemRoar()
        {
            var rng = new System.Random(41);
            const float duration = 1.8f;
            var data = new float[(int)(duration * Rate)];
            float phase = 0f, prevGlottis = 0f, l1 = 0f, b1 = 0f, l2 = 0f, b2 = 0f, gl = 0f, gb = 0f;
            var period = 1f / 45f;
            // Grains de roche : chocs brefs (sinus amortis), jusqu'à 48 à la fois.
            var grains = new (float start, float freq, float amp, float decay)[48];
            var next = 0;
            for (var k = 0; k < grains.Length; k++)
                grains[k] = (-1f, 0f, 0f, 1f);
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var u = t / duration;
                var open = Mathf.Sin(Mathf.PI * Mathf.Min(1f, u * 1.3f));
                var env = Mathf.Clamp01(t / 0.25f) * Mathf.Clamp01((duration - t) / 0.55f);

                // Voix : une glotte de pierre, lente et irrégulière (chaque période tirée à ±15 %).
                phase += 1f / (period * Rate);
                if (phase >= 1f)
                {
                    phase -= 1f;
                    period = 1f / (Mathf.Lerp(40f, 55f, open) * (0.85f + 0.3f * (float)rng.NextDouble()));
                }
                var glottis = phase < 0.5f ? Mathf.Sin(Mathf.PI * phase / 0.5f) : 0f;
                glottis *= glottis;
                var pulse = (glottis - prevGlottis) * 20f; // la fermeture brusque donne le grain
                prevGlottis = glottis;
                Filter(pulse, Mathf.Lerp(250f, 450f, open), 0.25f, ref l1, ref b1);
                Filter(pulse, Mathf.Lerp(600f, 950f, open), 0.3f, ref l2, ref b2);
                var voice = (b1 + b2 * 0.6f + l1 * 0.4f) * open;

                // Broyage : des chocs de pierre d'autant plus serrés que la voix est forte.
                var density = 0.004f + 0.02f * open * env;
                if (rng.NextDouble() < density)
                {
                    var big = rng.NextDouble() < 0.15;
                    grains[next] = (t, big ? 120f + (float)rng.NextDouble() * 200f : 300f + (float)rng.NextDouble() * 1500f,
                        big ? 1.2f : 0.25f + (float)rng.NextDouble() * 0.5f, big ? 0.03f : 0.004f + (float)rng.NextDouble() * 0.01f);
                    next = (next + 1) % grains.Length;
                }
                var grind = 0f;
                foreach (var (start, freq, amp, decay) in grains)
                {
                    if (start < 0f || t < start)
                        continue;
                    var age = t - start;
                    if (age < decay * 6f)
                        grind += Mathf.Sin(Tau * freq * age) * Mathf.Exp(-age / decay) * amp;
                }
                // Un frottement grave sous les chocs (pierre contre pierre).
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 140f + 60f * open, 0.5f, ref gl, ref gb);
                var scrape = gb * (0.6f + 0.4f * Mathf.Abs(Mathf.Sin(Tau * 9f * t)));

                data[i] = (float)Math.Tanh((voice * 1.5f + scrape * 1.5f) * env * 2f) * 0.8f + grind * 0.35f;
            }
            return Make("Rugissement du golem", data);
        }

        /// <summary>Onde de choc : un coup sourd (sinus qui plonge de 90 à 35 Hz), un claquement, puis des cailloux qui retombent, 1,3 s.</summary>
        static AudioClip MakeGolemSlam()
        {
            var rng = new System.Random(43);
            const float duration = 1.3f;
            var data = new float[(int)(duration * Rate)];
            float phase = 0f, low = 0f, band = 0f, cl = 0f, cb = 0f;
            var pebbles = new (float at, float freq)[14];
            for (var k = 0; k < pebbles.Length; k++)
                pebbles[k] = (0.15f + (float)rng.NextDouble() * 0.8f, 600f + (float)rng.NextDouble() * 1400f);
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                phase += Mathf.Lerp(35f, 90f, Mathf.Exp(-t / 0.12f)) / Rate;
                var boom = Mathf.Sin(Tau * phase) * Contact(t, 0.35f);
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 300f, 0.6f, ref low, ref band);
                var crack = band * Contact(t, 0.08f) * 1.5f;
                Filter(noise, 1400f, 0.8f, ref cl, ref cb);
                var rubble = 0f;
                foreach (var (at, freq) in pebbles)
                    if (t > at)
                        rubble += Mathf.Sin(Tau * freq * (t - at)) * Contact(t - at, 0.02f) * 0.12f;
                data[i] = (float)Math.Tanh(boom * 1.6f + crack) + rubble + cb * Contact(t - 0.15f, 0.3f) * 0.2f;
            }
            return Make("Onde de choc", data);
        }

        /// <summary>Souffle : bruit dans un filtre qui monte puis redescend, en cloche, 0,45 s.</summary>
        static AudioClip MakeRockThrow()
        {
            var rng = new System.Random(47);
            const float duration = 0.45f;
            var data = new float[(int)(duration * Rate)];
            float low = 0f, band = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var u = t / duration;
                var bell = Mathf.Sin(Mathf.PI * u);
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 180f + 520f * bell, 0.4f, ref low, ref band);
                data[i] = (band + low * 0.3f) * bell * bell;
            }
            return Make("Souffle", data);
        }

        /// <summary>
        /// Cri de guerre du Slayer : un **grognement d'homme** (retour de l'utilisateur : le cri « HAAA »
        /// ne convenait pas). Voix grave (95 → 115 → 80 Hz) qui sort de la gorge serrée : impulsions
        /// de glotte une sur deux plus faible (voix « doublée », râpeuse), raclement de gorge à 30 Hz,
        /// voyelle sombre « rrr-oah » (formants bas), saturée, 1,1 s.
        /// </summary>
        static AudioClip MakeSlayerCry()
        {
            var rng = new System.Random(53);
            const float duration = 1.1f;
            var data = new float[(int)(duration * Rate)];
            float phase = 0f, prevGlottis = 0f, jitter = 0f, shimmer = 1f;
            float l1 = 0f, b1 = 0f, l2 = 0f, b2 = 0f, l3 = 0f, b3 = 0f, hl = 0f, hb = 0f;
            var odd = false;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var u = t / duration;
                // Gorge serrée : la voix gonfle (95 → 115 Hz) puis retombe en raclant (80 Hz).
                var pitch = u < 0.3f ? Mathf.Lerp(95f, 115f, Smooth01(u / 0.3f))
                    : Mathf.Lerp(115f, 80f, Smooth01((u - 0.3f) / 0.7f));
                pitch *= 1f + jitter;
                phase += pitch / Rate;
                if (phase >= 1f)
                {
                    phase -= 1f;
                    odd = !odd;
                    jitter = ((float)rng.NextDouble() * 2f - 1f) * 0.04f;
                    // Une impulsion sur deux plus faible : la voix se dédouble, c'est le grain du grognement.
                    shimmer = (odd ? 0.45f : 1f) * (0.8f + 0.2f * (float)rng.NextDouble());
                }
                var glottis = phase < 0.55f ? 0.5f - 0.5f * Mathf.Cos(Mathf.PI * phase / 0.55f)
                    : phase < 0.7f ? Mathf.Cos(Mathf.PI * 0.5f * (phase - 0.55f) / 0.15f) : 0f;
                var pulse = (glottis - prevGlottis) * 8f * shimmer;
                prevGlottis = glottis;
                // Voyelle sombre, bouche mi-close : « o » qui s'ouvre un peu vers « a ».
                var open = Mathf.Sin(Mathf.PI * Mathf.Min(1f, u * 1.6f));
                Filter(pulse, Mathf.Lerp(420f, 600f, open), 0.15f, ref l1, ref b1);
                Filter(pulse, Mathf.Lerp(850f, 1050f, open), 0.12f, ref l2, ref b2);
                Filter(pulse, 2400f, 0.1f, ref l3, ref b3);
                var voice = b1 + b2 * 0.6f + b3 * 0.15f + l1 * 0.3f;
                // La gorge qui racle (30 Hz) et le souffle rauque.
                var rattle = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Tau * 15f * t + 2f * Mathf.Sin(Tau * 3f * t)));
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 700f, 0.5f, ref hl, ref hb);
                var env = Mathf.Clamp01(t / 0.06f) * Mathf.Clamp01((duration - t) / 0.35f);
                data[i] = (float)Math.Tanh((voice * 2.2f + hb * 0.35f) * rattle * 1.8f) * env;
            }
            return Make("Cri de guerre", data);
        }

        /// <summary>Lame : bruit dans un filtre résonant qui balaie vite de l'aigu au médium, 0,25 s.</summary>
        static AudioClip MakeBladeSwish()
        {
            var rng = new System.Random(59);
            const float duration = 0.25f;
            var data = new float[(int)(duration * Rate)];
            float low = 0f, band = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var u = t / duration;
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, Mathf.Lerp(4200f, 1400f, u), 0.18f, ref low, ref band);
                var env = Mathf.Sin(Mathf.PI * Mathf.Pow(u, 0.6f));
                data[i] = band * env * env;
            }
            return Make("Lame", data);
        }

        /// <summary>Parade : des partiels inharmoniques de métal (cloche), attaque sèche, longue queue, 0,8 s.</summary>
        static AudioClip MakeClang()
        {
            var rng = new System.Random(61);
            const float duration = 0.8f;
            var data = new float[(int)(duration * Rate)];
            var partials = new[] { (840f, 1f, 0.3f), (1310f, 0.7f, 0.22f), (2270f, 0.5f, 0.15f), (3150f, 0.35f, 0.1f), (4420f, 0.25f, 0.06f) };
            float low = 0f, band = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var ring = 0f;
                foreach (var (freq, level, decay) in partials)
                    ring += Mathf.Sin(Tau * freq * t) * level * Contact(t, decay);
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, 3000f, 0.5f, ref low, ref band);
                data[i] = ring * 0.6f + band * Contact(t, 0.015f) * 1.2f;
            }
            return Make("Parade", data);
        }

        static float Smooth01(float t) => t * t * (3f - 2f * t);

        /// <summary>
        /// Pas : deux contacts étouffés, le talon puis la pointe (plus faible), faits de bruit filtré
        /// très grave (une semelle sur la pierre) et d'un soupçon de gravier. Pas de note pure (un
        /// sinus sonnait comme une boîte à rythmes) ; chaque contact monte en quelques millisecondes
        /// pour ne pas claquer.
        /// </summary>
        static AudioClip Step(int seed)
        {
            var rng = new System.Random(seed);
            var data = new float[(int)(0.2f * Rate)];
            var toeAt = 0.035f + (float)rng.NextDouble() * 0.02f;       // écart talon → pointe
            var toeLevel = 0.4f + (float)rng.NextDouble() * 0.2f;       // la pointe, plus faible
            var thud = OnePole(150f + (float)rng.NextDouble() * 80f);   // grave de la semelle
            var gritLevel = 0.06f + (float)rng.NextDouble() * 0.04f;
            float low = 0f, low2 = 0f, gLow = 0f, gBand = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var env = Contact(t, 0.045f) + toeLevel * Contact(t - toeAt, 0.03f);
                var noise = (float)rng.NextDouble() * 2f - 1f;
                low += (noise - low) * thud;
                low2 += (low - low2) * thud;
                Filter(noise, 1800f, 0.8f, ref gLow, ref gBand);
                data[i] = (low2 * 6f + gBand * gritLevel) * env;
            }
            return Make("Pas " + seed, data);
        }

        /// <summary>Enveloppe d'un contact : montée douce de 5 ms, puis extinction (constante `decay`, s).</summary>
        static float Contact(float t, float decay)
        {
            if (t < 0f)
                return 0f;
            var rise = Mathf.Min(1f, t / 0.005f);
            return rise * rise * Mathf.Exp(-t / decay);
        }

        /// <summary>Coefficient d'un filtre passe-bas à un pôle de fréquence de coupure `cutoff` (Hz).</summary>
        static float OnePole(float cutoff) => 1f - Mathf.Exp(-Tau * cutoff / Rate);

        /// <summary>Attaque : bruit dans un filtre résonant qui balaie de l'aigu au grave, enveloppe en cloche.</summary>
        static AudioClip MakeAttack()
        {
            var rng = new System.Random(11);
            var length = 0.3f;
            var data = new float[(int)(length * Rate)];
            float low = 0f, band = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var k = t / length;
                var cutoff = Mathf.Lerp(3200f, 500f, Mathf.Sqrt(k));
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, cutoff, 0.5f, ref low, ref band);
                // Monte vite, retombe lentement.
                var env = Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(k, 0.6f)), 2f);
                data[i] = band * env;
            }
            return Make("Attaque", data);
        }

        /// <summary>
        /// Slurp : une note qui glisse vers l'aigu en gargouillant (vibrato rapide, aspiration),
        /// des bulles, et un bruit mouillé.
        /// </summary>
        static AudioClip MakeSlurp()
        {
            var rng = new System.Random(23);
            var length = 0.45f;
            var data = new float[(int)(length * Rate)];
            float phase = 0f, low = 0f, band = 0f;
            var bubbleAt = 0.05f;
            var bubbleFreq = 0f;
            var bubbleStart = -1f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var k = t / length;
                // Glissé 180 → 520 Hz, avec un gargouillis à 28 Hz.
                var f = Mathf.Lerp(180f, 520f, k * k) + Mathf.Sin(Tau * 28f * t) * 60f;
                phase += f / Rate;
                var env = Mathf.Min(1f, t / 0.03f) * Mathf.Pow(1f - k, 1.5f);
                var tone = (Mathf.Sin(Tau * phase) + 0.3f * Mathf.Sin(Tau * phase * 2f)) * env;
                // Aspiration mouillée : bruit filtré qui suit la note.
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, f * 2f, 0.3f, ref low, ref band);
                var wet = band * 0.6f * env;
                // Bulles : petits « plop » qui montent, au hasard.
                if (t >= bubbleAt)
                {
                    bubbleStart = t;
                    bubbleFreq = 600f + (float)rng.NextDouble() * 700f;
                    bubbleAt = t + 0.04f + (float)rng.NextDouble() * 0.07f;
                }
                var bubble = 0f;
                if (bubbleStart >= 0f)
                {
                    var bt = t - bubbleStart;
                    bubble = Mathf.Sin(Tau * bubbleFreq * bt * (1f + bt * 30f)) * Mathf.Exp(-bt / 0.012f) * 0.35f;
                }
                data[i] = tone * 0.7f + wet + bubble * (1f - k);
            }
            return Make("Slurp", data);
        }

        /// <summary>
        /// Pics qui sortent : un raclement métallique bref (bruit aigu qui monte) puis un tintement
        /// de métal (partiels inharmoniques qui s'éteignent vite).
        /// </summary>
        static AudioClip MakeSpikes()
        {
            var rng = new System.Random(31);
            var length = 0.4f;
            var data = new float[(int)(length * Rate)];
            float low = 0f, band = 0f;
            var partials = new[] { 1870f, 2730f, 4120f, 5910f };
            var decays = new[] { 0.16f, 0.11f, 0.08f, 0.05f };
            const float ringAt = 0.035f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                // Raclement : 50 ms, filtre qui monte de 2,5 à 6 kHz.
                var noise = (float)rng.NextDouble() * 2f - 1f;
                Filter(noise, Mathf.Lerp(2500f, 6000f, Mathf.Clamp01(t / 0.05f)), 0.6f, ref low, ref band);
                var scrape = band * Mathf.Min(1f, t / 0.004f) * Mathf.Exp(-t / 0.025f);
                // Tintement : quand les pics arrivent en haut.
                var ring = 0f;
                var rt = t - ringAt;
                if (rt >= 0f)
                    for (var p = 0; p < partials.Length; p++)
                        ring += Mathf.Sin(Tau * partials[p] * rt) * Mathf.Exp(-rt / decays[p]) / (p + 1f);
                data[i] = scrape * 1.2f + ring * 0.5f * Mathf.Min(1f, rt / 0.002f + 1f);
            }
            return Make("Pics", data);
        }

        /// <summary>
        /// Coup reçu : un impact sourd sur le corps (bruit grave qui chute, un peu écrasé) et un
        /// claquement mat très bref.
        /// </summary>
        static AudioClip MakeHit()
        {
            var rng = new System.Random(41);
            var length = 0.25f;
            var data = new float[(int)(length * Rate)];
            float low = 0f, low2 = 0f, mLow = 0f, mBand = 0f;
            for (var i = 0; i < data.Length; i++)
            {
                var t = (float)i / Rate;
                var noise = (float)rng.NextDouble() * 2f - 1f;
                // Le grave se referme : le coup « s'enfonce ».
                var a = OnePole(Mathf.Lerp(420f, 120f, Mathf.Clamp01(t / 0.08f)));
                low += (noise - low) * a;
                low2 += (low - low2) * a;
                var body = low2 * 7f * Mathf.Min(1f, t / 0.002f) * Mathf.Exp(-t / 0.06f);
                Filter(noise, 1100f, 0.7f, ref mLow, ref mBand);
                var slap = mBand * Mathf.Exp(-t / 0.012f);
                // Écrasé : saturation douce.
                data[i] = (float)Math.Tanh((body + slap * 0.8f) * 2.2f);
            }
            return Make("Coup reçu", data);
        }

        /// <summary>Filtre à variable d'état (passe-bande résonant), un échantillon.</summary>
        static void Filter(float input, float cutoff, float damping, ref float low, ref float band)
        {
            var f = 2f * Mathf.Sin(Mathf.PI * Mathf.Min(cutoff, Rate / 6f) / Rate);
            low += f * band;
            var high = input - low - damping * band;
            band += f * high;
        }

        /// <summary>Normalise (pic à 0,9) et crée le clip mono.</summary>
        static AudioClip Make(string name, float[] data)
        {
            var peak = 0f;
            foreach (var v in data)
                peak = Mathf.Max(peak, Mathf.Abs(v));
            if (peak > 0f)
                for (var i = 0; i < data.Length; i++)
                    data[i] *= 0.9f / peak;
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Pic d'un clip (tests : un son n'est ni muet ni saturé).</summary>
        public static float Peak(AudioClip clip)
        {
            var data = new float[clip.samples * clip.channels];
            clip.GetData(data, 0);
            var peak = 0f;
            foreach (var v in data)
                peak = Math.Max(peak, Math.Abs(v));
            return peak;
        }
    }
}
