using System.Runtime.InteropServices;
using UnityCheatTemplate.Enums;

namespace UnityCheatTemplate.Modules;

internal sealed class CustomInput : IDisposable
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private readonly VKey _vKey;
    private bool _isDown;
    private bool _wasDown;
    private float _holdTime;
    private bool _holdFired;

    internal static Action<float>? UpdateAll;

    internal event Action? KeyDown;
    internal event Action? KeyUp;
    internal event Action? KeyHold;

    internal float HoldThreshold { get; set; } = 0.5f;

    internal CustomInput(VKey vKey)
    {
        _vKey = vKey;
        UpdateAll += Poll;
    }

    internal CustomInput(VKey vKey, float holdThreshold)
    {
        _vKey = vKey;
        HoldThreshold = holdThreshold;
        UpdateAll += Poll;
    }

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

    public void Dispose()
    {
        UpdateAll -= Poll;
    }

    internal bool IsKeyDown => _isDown;
    internal bool WasKeyPressed => _isDown && !_wasDown;
    internal bool WasKeyReleased => !_isDown && _wasDown;
    internal bool IsKeyHeld => _holdFired;
}