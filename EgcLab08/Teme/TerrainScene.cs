// Varianta B - teren procedural cu ciclu zi-noapte (Laboratorul EGC 08).
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Egc;

public sealed class TerrainScene : Scene
{
    private const string ChangeHour = "terrain.hour";
    private const string Regenerate = "terrain.regenerate";
    private const float DayDuration = 45.0f;
    private const int Cells = 100;
    private const float TerrainSize = 32.0f;

    private Mesh _terrainMesh = null!;
    private SceneObject _terrain = null!;
    private Material _groundMaterial = null!;
    private float _gameTime;
    private float _hourOffset;
    private Tween? _hourTween;
    private float _hourTarget;
    private int _seed = 2026;
    private float _sunHeight;

    public override string Name => "Tema B - Teren zi / noapte";
    public override string Status => $"ora {CurrentHour:00.0}:00 | zi {(_sunHeight > 0 ? "DA" : "NU")} | seed {_seed}";
    public override IEnumerable<string> ActionNames => new[] { ChangeHour, Regenerate };
    private float CurrentHour => (((_gameTime / DayDuration) * 24.0f + _hourOffset) % 24.0f + 24.0f) % 24.0f;

    protected override void Load(Input input)
    {
        CameraPosition = new Vector3(12, 14, 23);
        CameraTarget = Vector3.Zero;
        input.Bind(ChangeHour, Keys.C);
        input.Bind(Regenerate, Keys.T);

        _groundMaterial = AddMaterial("Teren procedural", "phong.vert", "terrain.frag")
            .Param("uWaterLevel", -2.0f, 2.0f, -0.5f)
            .Param("uSnowLevel", 0.0f, 6.0f, 2.5f)
            .Param("uRockSlope", 0.1f, 0.98f, 0.73f);
        _terrainMesh = AddMesh(Shapes.HeightField(TerrainSize, Cells, Height));
        _terrain = AddObject("Teren - 100 x 100", _terrainMesh, _groundMaterial);
        _terrain.ShowNormals = true;
        _terrain.Transform.Scale = new Vector3(1.0f, 1.0f, 1.12f); // scalare neuniforma
        NormalLength = 0.13f;
    }

    private static float Fract(float v) => v - MathF.Floor(v);
    private static float Smooth(float v) => v * v * (3.0f - 2.0f * v);
    private float Hash(float x, float z) => Fract(MathF.Sin(x * 127.1f + z * 311.7f + _seed * 0.017f) * 43758.5453f);

    private float Noise(float x, float z)
    {
        float ix = MathF.Floor(x), iz = MathF.Floor(z);
        float fx = Smooth(Fract(x)), fz = Smooth(Fract(z));
        float a = Easing.Lerp(Hash(ix, iz), Hash(ix + 1, iz), fx);
        float b = Easing.Lerp(Hash(ix, iz + 1), Hash(ix + 1, iz + 1), fx);
        return Easing.Lerp(a, b, fz) * 2.0f - 1.0f;
    }

    private float Fbm(float x, float z)
    {
        float result = 0, amp = 1, freq = 1, sum = 0;
        for (int i = 0; i < 5; i++)
        {
            result += amp * Noise(x * freq, z * freq);
            sum += amp;
            freq *= 2.0f;
            amp *= 0.5f;
        }
        return result / sum;
    }

    private float Height(float x, float z)
    {
        float n = Fbm(x * 0.15f, z * 0.15f);
        float detail = Fbm(x * 0.36f + 18, z * 0.36f - 8);
        return 2.9f * n + 0.65f * detail + 0.55f * MathF.Sin(x * 0.24f) * MathF.Cos(z * 0.19f);
    }

    public override void Update(float dt, Input input)
    {
        base.Update(dt, input);
        _gameTime += dt;
        if (input.WasPressed(ChangeHour))
        {
            _hourTarget += 6.0f;
            _hourTween = Tween.Float(_hourOffset, _hourTarget, 1.4f, Easing.EaseInOut);
        }
        if (_hourTween != null)
        {
            _hourTween.Update(dt);
            _hourOffset = _hourTween.Scalar;
            if (_hourTween.IsFinished) _hourTween = null;
        }
        if (input.WasPressed(Regenerate))
        {
            _seed += 59;
            _terrainMesh = ReplaceMesh(_terrainMesh, Shapes.HeightField(TerrainSize, Cells, Height));
        }
    }

    public override void SetFrameUniforms(UniformSet frame)
    {
        base.SetFrameUniforms(frame);
        float phase = (CurrentHour - 6.0f) * MathF.PI / 12.0f;
        _sunHeight = MathF.Sin(phase);
        Vector3 sunDir = Vector3.Normalize(new Vector3(0.45f * MathF.Cos(phase), _sunHeight, 0.72f * MathF.Cos(phase)));
        float daylight = Math.Clamp((_sunHeight + 0.08f) * 3.5f, 0.0f, 1.0f);
        float sunset = 1.0f - Math.Clamp(MathF.Abs(_sunHeight) * 4.5f, 0.0f, 1.0f);
        Vector3 warm = new(1.0f, 0.51f, 0.25f);
        Vector3 white = new(1.0f, 0.97f, 0.83f);
        frame.Set("uSunDir", sunDir);
        frame.Set("uSunColor", Vector3.Lerp(white, warm, sunset) * daylight);
        frame.Set("uSkyColor", Vector3.Lerp(new Vector3(0.045f, 0.055f, 0.12f), new Vector3(0.43f, 0.52f, 0.64f), daylight));
    }

    public override IEnumerable<string> Describe()
    {
        yield return "Tema B: HeightField 100x100, FBM (5 octave), normale calculate din triunghiuri.";
        yield return $"Ora simulata: {CurrentHour:0.0} / 24; un ciclu complet = {DayDuration:0} secunde de joc.";
        yield return "C = trecere lina +6 ore (Tween); T = teren nou; sageti = nivel apa / zapada / panta.";
        yield return "V = normale; P = pauza; [ / ] = scara timpului; Home = camera initiala.";
    }
}
