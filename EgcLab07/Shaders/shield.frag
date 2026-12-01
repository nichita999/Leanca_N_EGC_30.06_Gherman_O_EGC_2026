#version 330 core
// Tema B: invelis translucid cu benzi de energie dependente de UV si timp.
in vec3 vColor;
in vec2 vUV;
uniform bool uShowUV;
uniform float uTime;
uniform float uStrength;
uniform float uFlash;
uniform float uBandCount;
uniform float uWaveSpeed;
uniform vec3 uShieldColor;
out vec4 FragColor;
void main() {
    if (uShowUV) { FragColor = vec4(vUV, 0.0, 1.0); return; }
    float stripes = 0.5 + 0.5 * sin(6.2831853 * (vUV.y * uBandCount + 0.16 * sin(vUV.x * 12.0) - uTime * uWaveSpeed * 0.14));
    float energy = smoothstep(0.64, 0.94, stripes);
    float rim = pow(abs(vUV.y - 0.5) * 2.0, 2.0);
    float alpha = clamp(uStrength, 0.0, 1.0) * (0.12 + 0.27 * energy + 0.14 * rim + 0.24 * uFlash);
    vec3 color = uShieldColor * (0.55 + 0.60 * energy) + vec3(0.55, 0.76, 0.95) * uFlash;
    FragColor = vec4(color * vColor, clamp(alpha, 0.0, 0.85));
}
