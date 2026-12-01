// Varianta B – bara de viață și scutul (tema laboratorului 07).
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class HealthShieldScene : Scene
{
    private const string Hit = "viață: lovitură";
    private const string Heal = "viață: vindecare";
    private const string Shield = "scut: pornire / oprire";
    private Material _bar = null!, _shieldMaterial = null!;
    private Tween _healthTween = null!, _shieldTween = null!;
    private float _health = 1.0f, _healthTarget = 1.0f;
    private float _trail = 1.0f, _flash, _shieldFlash;
    private bool _shieldOn = true;

    public override string Name => "Tema B - Viață și scut procedural";
    public override string Status => $"HP: {_health * 100:0}% | scut: {(_shieldOn ? "ON" : "OFF")}";
    public override IEnumerable<string> ActionNames => new[] { Hit, Heal, Shield };

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(0, 2.0f, 9.5f);
        CameraTarget = new Vector3(0, 1.1f, 0);
        input.Bind(Hit, Keys.X);
        input.Bind(Heal, Keys.Z);
        input.Bind(Shield, Keys.Space);

        Mesh quad = AddMesh(Shapes.Quad(2.0f, 2.0f));
        Mesh cube = AddMesh(Shapes.ShadedCube());
        Mesh sphere = AddMesh(Shapes.ShadedSphere(1.0f, 48, 32));

        SceneObject player = AddObject("personaj", cube);
        player.Transform.Position = new Vector3(0, 0.8f, 0);
        player.Transform.Scale = new Vector3(0.9f, 1.6f, 0.9f);
        player.Tint = new Color4(0.23f, 0.45f, 0.80f, 1);
        player.Spin = new Vector3(0, 12, 0);

        // Bara desenată pe un Quad; colțuri, umplere, segmente și urmă sunt calculate în fragment shader.
        _bar = AddMaterial("bară de viață", "procedural.vert", "health.frag")
            .Param("uSegments", 3, 24, 10)
            .Param("uCorner", 0.01f, 0.20f, 0.09f)
            .Param("uPulseSpeed", 1.0f, 12.0f, 6.0f);
        _bar.Transparent = true;
        _bar.Uniforms.Set("uHealth", 1.0f);
        _bar.Uniforms.Set("uTrail", 1.0f);
        _bar.Uniforms.Set("uFlash", 0.0f);
        _bar.Uniforms.Set("uAccent", new Vector3(0.25f, 0.90f, 0.72f));
        SceneObject bar = AddObject("indicator viață", quad, _bar);
        bar.Transform.Position = new Vector3(0, 2.65f, 0);
        bar.Transform.Scale = new Vector3(2.5f, 0.29f, 1.0f);

        _shieldMaterial = AddMaterial("scut energetic", "procedural.vert", "shield.frag")
            .Param("uBandCount", 2.0f, 24.0f, 9.0f)
            .Param("uWaveSpeed", 0.0f, 8.0f, 2.0f);
        _shieldMaterial.Transparent = true;
        _shieldMaterial.Uniforms.Set("uStrength", 1.0f);
        _shieldMaterial.Uniforms.Set("uFlash", 0.0f);
        _shieldMaterial.Uniforms.Set("uShieldColor", new Vector3(0.08f, 0.65f, 1.0f));
        SceneObject shieldSphere = AddObject("scut", sphere, _shieldMaterial);
        shieldSphere.Transform.Position = new Vector3(0, 0.95f, 0);
        shieldSphere.Transform.Scale = new Vector3(1.55f, 1.70f, 1.35f);

        _healthTween = Tween.Float(1, 1, 0.3f, Easing.EaseOut);
        _shieldTween = Tween.Float(1, 1, 0.45f, Easing.EaseInOut);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);
        if (input.WasPressed(Hit))
        {
            float damage = _shieldOn ? 0.08f : 0.23f;
            _healthTarget = MathF.Max(0, _healthTarget - damage);
            _healthTween.GoTo(_healthTarget, 0.38f);
            _flash = 1.0f;
            if (_shieldOn) _shieldFlash = 1.0f;
        }
        if (input.WasPressed(Heal))
        {
            _healthTarget = MathF.Min(1, _healthTarget + 0.18f);
            _healthTween.GoTo(_healthTarget, 0.40f);
        }
        if (input.WasPressed(Shield))
        {
            _shieldOn = !_shieldOn;
            _shieldTween.GoTo(_shieldOn ? 1 : 0, 0.45f);
        }
        _healthTween.Update(dt);
        _shieldTween.Update(dt);
        _health = _healthTween.Scalar;
        // Urma urmărește valoarea actuală cu întârziere, dar la vindecare urcă imediat.
        if (_trail < _health) _trail = _health;
        else _trail += (_health - _trail) * (1.0f - MathF.Exp(-1.55f * dt));
        _flash *= MathF.Exp(-8.0f * dt);
        _shieldFlash *= MathF.Exp(-6.5f * dt);
        _bar.Uniforms.Set("uHealth", _health);
        _bar.Uniforms.Set("uTrail", _trail);
        _bar.Uniforms.Set("uFlash", _flash);
        _shieldMaterial.Uniforms.Set("uStrength", _shieldTween.Scalar);
        _shieldMaterial.Uniforms.Set("uFlash", _shieldFlash);
    }

    public override IEnumerable<string> Describe()
    {
        foreach (string line in base.Describe()) yield return line;
        yield return $"Viață curentă: {_health * 100:0.0}% / destinație: {_healthTarget * 100:0.0}%";
        yield return $"Urmă: {_trail * 100:0.0}%   Flash: {_flash:0.000}";
        yield return $"Scut: {(_shieldOn ? "pornit" : "oprit")}   Intensitate: {_shieldTween.Scalar:0.00}";
        yield return "X: lovitură, Z: vindecare, Space: scut; săgeți: parametri";
    }
}
