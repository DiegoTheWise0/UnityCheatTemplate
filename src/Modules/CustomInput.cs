using System.Runtime.InteropServices;
using UnityCheatTemplate.Enums;

namespace UnityCheatTemplate.Modules;

/// <summary>
/// Represents a custom input handler that polls the state of a virtual key and raises
/// events for key down, key up, and key hold actions.
/// </summary>
internal sealed class CustomInput : IDisposable
{
    /// <summary>
    /// Retrieves the async state of the specified virtual key.
    /// </summary>
    /// <param name="vKey">The virtual-key code of the key to query.</param>
    /// <returns>
    /// A 16-bit value whose most significant bit is set if the key is currently down.
    /// </returns>
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private readonly VKey _vKey;
    private bool _isDown;
    private bool _wasDown;
    private float _holdTime;
    private bool _holdFired;

    /// <summary>
    /// A multicast delegate invoked each update tick with the elapsed delta time.
    /// All <see cref="CustomInput"/> instances subscribe their <see cref="Poll"/> method to this.
    /// </summary>
    internal static Action<float>? UpdateAll;

    /// <summary>
    /// Raised the frame the key transitions from up to down.
    /// </summary>
    internal event Action? KeyDown;

    /// <summary>
    /// Raised the frame the key transitions from down to up.
    /// </summary>
    internal event Action? KeyUp;

    /// <summary>
    /// Raised once when the key has been held continuously for at least <see cref="HoldThreshold"/> seconds.
    /// </summary>
    internal event Action? KeyHold;

    /// <summary>
    /// The duration, in seconds, the key must be held before <see cref="KeyHold"/> is raised.
    /// Defaults to 0.5 seconds.
    /// </summary>
    internal float HoldThreshold { get; set; } = 0.5f;

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomInput"/> class for the specified virtual key,
    /// using the default <see cref="HoldThreshold"/> of 0.5 seconds.
    /// </summary>
    /// <param name="vKey">The virtual key to monitor.</param>
    internal CustomInput(VKey vKey)
    {
        _vKey = vKey;
        UpdateAll += Poll;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomInput"/> class for the specified virtual key
    /// with a custom hold threshold.
    /// </summary>
    /// <param name="vKey">The virtual key to monitor.</param>
    /// <param name="holdThreshold">The duration, in seconds, the key must be held to trigger <see cref="KeyHold"/>.</param>
    internal CustomInput(VKey vKey, float holdThreshold)
    {
        _vKey = vKey;
        HoldThreshold = holdThreshold;
        UpdateAll += Poll;
    }

    /// <summary>
    /// Polls the current state of the monitored key and raises the appropriate events.
    /// This method is invoked once per frame via <see cref="UpdateAll"/>.
    /// </summary>
    /// <param name="deltaTime">The elapsed time, in seconds, since the previous poll.</param>
    private void Poll(float deltaTime)
    {
        _wasDown = _isDown;
        _isDown = (GetAsyncKeyState((int)_vKey) & 0x8000) != 0;

        if (_isDown && !_wasDown)
        {
            _holdTime = 0f;
            _holdFired = false;
            KeyDown?.Invoke();
        }
        else if (!_isDown && _wasDown)
        {
            _holdTime = 0f;
            _holdFired = false;
            KeyUp?.Invoke();
        }
        else if (_isDown)
        {
            _holdTime += deltaTime;
            if (!_holdFired && _holdTime >= HoldThreshold)
            {
                _holdFired = true;
                KeyHold?.Invoke();
            }
        }
    }

    /// <summary>
    /// Unsubscribes this instance from the static update loop, releasing all references
    /// so it can be garbage collected.
    /// </summary>
    public void Dispose()
    {
        UpdateAll -= Poll;
    }

    /// <summary>
    /// Gets a value indicating whether the key is currently held down.
    /// </summary>
    internal bool IsKeyDown => _isDown;

    /// <summary>
    /// Gets a value indicating whether the key was pressed during the current frame.
    /// </summary>
    internal bool WasKeyPressed => _isDown && !_wasDown;

    /// <summary>
    /// Gets a value indicating whether the key was released during the current frame.
    /// </summary>
    internal bool WasKeyReleased => !_isDown && _wasDown;

    /// <summary>
    /// Gets a value indicating whether the key has been held long enough to trigger <see cref="KeyHold"/>.
    /// </summary>
    internal bool IsKeyHeld => _holdFired;
}