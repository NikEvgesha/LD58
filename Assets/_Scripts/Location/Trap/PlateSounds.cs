using UnityEngine;
using UnityEngine.Audio;

internal sealed class PlateSounds
{
    enum Cue { Latch, Chain, Volley, Roll, Break, Count }
    static readonly AudioClip[] clips = new AudioClip[(int)Cue.Count];
    readonly AudioSource source;
    bool paused;

    internal PlateSounds(GameObject root, AudioMixerGroup output)
    {
        source = root.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.outputAudioMixerGroup = output;
        source.spatialBlend = 1;
        source.dopplerLevel = 0;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2;
        source.maxDistance = 10;

        // Synthesize once during floor construction, never on the frame of impact.
        for (int i = 0; i < clips.Length; i++)
            if (!clips[i]) clips[i] = Create((Cue)i);
    }

    internal void Click(bool boulder) => source.PlayOneShot(clips[(int)(boulder ? Cue.Chain : Cue.Latch)], .73f);
    internal void Shoot() => source.PlayOneShot(clips[(int)Cue.Volley], .65f);
    internal void Drop() => source.PlayOneShot(clips[(int)Cue.Roll], .76f);
    internal void Smash() => source.PlayOneShot(clips[(int)Cue.Break], .74f);

    internal void Pause(bool paused)
    {
        if (this.paused == paused) return;
        this.paused = paused;
        if (paused) source.Pause();
        else source.UnPause();
    }

    static AudioClip Create(Cue cue)
    {
        const int rate = 22050;
        float duration = cue == Cue.Roll ? 1.08f : cue == Cue.Break ? .55f : .32f;
        var samples = new float[Mathf.CeilToInt(duration * rate)];
        var random = new System.Random(5801 + (int)cue);
        float bass = 0, mid = 0, grit = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = i / (float)rate;
            float noise = 2 * (float)random.NextDouble() - 1;
            bass += .038f * (noise - bass);
            mid += .34f * (noise - mid);
            float sample;
            if (cue == Cue.Latch || cue == Cue.Chain)
            {
                // The heavier catch has more travel and a lower iron resonance.
                float gap = cue == Cue.Chain ? .115f : .067f;
                float u = t < gap ? t : t - gap;
                float speed = cue == Cue.Chain ? .68f : 1;
                sample = .48f * noise * Mathf.Exp(-122 * u)
                       + .31f * Mathf.Sin(2920 * speed * u) * Mathf.Exp(-42 * u)
                       + .17f * Mathf.Sin(8860 * speed * u) * Mathf.Exp(-20 * u);
                if (t < gap) sample *= .7f;
            }
            else if (cue == Cue.Volley)
            {
                float sweep = (t - .105f) * 15;
                sample = .42f * (noise - mid) * Mathf.Exp(-64 * t)
                       + (1.1f * mid - bass) / (1 + sweep * sweep);
            }
            else
            {
                bool roll = cue == Cue.Roll;
                // Pitch falls rapidly on contact. Filtered noise and scattered
                // stone chips continue after the initial impulse.
                grit = random.NextDouble() < (roll ? .0018 : .004) ? 1 : grit * .993f;
                float thud = .52f * Mathf.Sin(360 * t + 7 * (1 - Mathf.Exp(-68 * t))) * Mathf.Exp(-13 * t);
                float rubble = bass * 1.55f + mid * (.15f + grit * .63f);
                sample = thud + (roll ? rubble * (.63f + .21f * Mathf.Sin(t * 51))
                                     : rubble * Mathf.Exp(-7 * t) + .45f * noise * Mathf.Exp(-47 * t));
            }
            float fade = Mathf.Clamp01((duration - t) * 24);
            samples[i] = sample / Mathf.Sqrt(1 + sample * sample) * fade;
        }
        var clip = AudioClip.Create("Crypt plate " + cue, samples.Length, 1, rate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
