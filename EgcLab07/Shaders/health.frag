#version 330 core
// Tema B: bara de viata, umplere segmentata, urma si impuls la lovitura.
in vec3 vColor;
in vec2 vUV;
uniform bool uShowUV;
uniform float uTime;
uniform float uHealth;
uniform float uTrail;
uniform float uFlash;
uniform int uSegments;
uniform float uCorner;
uniform float uPulseSpeed;
uniform vec3 uAccent;
out vec4 FragColor;
float roundedBox(vec2 p, vec2 b, float r) {
    vec2 q = abs(p) - b + vec2(r);
    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r;
}
void main() {
    if (uShowUV) { FragColor = vec4(vUV, 0.0, 1.0); return; }
    vec2 p = vUV - vec2(0.5);
    float sd = roundedBox(p, vec2(0.48, 0.40), uCorner);
    float aa = max(fwidth(sd), 0.001);
    float shape = 1.0 - smoothstep(-aa, aa, sd);
    float frame = 1.0 - smoothstep(-0.018 - aa, -0.018 + aa, sd);
    float hx = clamp((vUV.x - 0.02) / 0.96, 0.0, 1.0);
    float fill = 1.0 - smoothstep(uHealth - 0.007, uHealth + 0.007, hx);
    float trail = (1.0 - smoothstep(uTrail - 0.007, uTrail + 0.007, hx)) * (1.0 - fill);
    vec3 low = vec3(0.93, 0.15, 0.18);
    vec3 mid = vec3(0.98, 0.72, 0.12);
    vec3 high = uAccent;
    vec3 hpColor = mix(low, mid, smoothstep(0.10, 0.50, uHealth));
    hpColor = mix(hpColor, high, smoothstep(0.42, 0.86, uHealth));
    float pulse = (uHealth < 0.25) ? 0.72 + 0.28 * sin(uTime * uPulseSpeed) : 1.0;
    hpColor *= pulse;
    vec3 bg = vec3(0.045, 0.07, 0.12);
    vec3 color = mix(bg, vec3(0.62, 0.73, 0.78), trail * 0.75);
    color = mix(color, hpColor, fill);
    float cell = fract(hx * float(uSegments));
    float separator = 1.0 - smoothstep(0.00, 0.018, min(cell, 1.0 - cell));
    color *= 1.0 - 0.42 * separator;
    color = mix(color, vec3(0.88, 0.94, 1.0), clamp(uFlash, 0.0, 1.0) * 0.70);
    color = mix(vec3(0.60, 0.71, 0.84), color, frame);
    FragColor = vec4(color * vColor, shape);
}
