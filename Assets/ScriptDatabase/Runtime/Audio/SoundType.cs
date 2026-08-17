namespace Game.Audio
{
    /// <summary>
    /// Identifies a sound in <see cref="AudioConfig"/>. The members below are a starting point —
    /// replace them with the ones a given game needs. Values are spaced by category so that
    /// inserting a sound never renumbers the others, which would silently rebind existing assets.
    /// </summary>
    public enum SoundType
    {
        None = 0,

        // Gameplay
        Pickup = 100,
        Hit,
        Explosion,

        // UI
        ButtonClick = 200,
        ButtonBack,
        TabSwitch,
        ScreenOpen,

        // Music
        MainTheme = 300,
        Ambient,
    }

    /// <summary>
    /// Mixing group a sound belongs to. Each channel has its own volume slider on top of the
    /// master one, which is what players expect from an audio settings screen.
    /// </summary>
    public enum SoundChannel
    {
        Sfx,
        Ui,
        Music,
    }
}
