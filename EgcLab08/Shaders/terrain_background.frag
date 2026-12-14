#version 330 core
uniform vec2 uResolution;
uniform vec3 uSunDir;
uniform vec3 uSunColor;
uniform vec3 uSkyColor;
out vec4 FragColor;

float starNoise(vec2 p)
{
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

void main()
{
    vec2 uv = clamp(gl_FragCoord.xy / max(uResolution, vec2(1.0)), 0.0, 1.0);
    float horizon = smoothstep(0.0, 0.8, uv.y);
    float day = smoothstep(-0.08, 0.22, uSunDir.y);
    vec3 nightLow = vec3(0.013, 0.019, 0.045);
    vec3 nightHigh = vec3(0.005, 0.008, 0.026);
    vec3 dayLow = vec3(0.46, 0.58, 0.72);
    vec3 dayHigh = vec3(0.14, 0.31, 0.57);
    vec3 night = mix(nightLow, nightHigh, horizon);
    vec3 daylight = mix(dayLow, dayHigh, horizon);
    vec3 color = mix(night, daylight, day);
    float twilight = (1.0 - smoothstep(0.02, 0.28, abs(uSunDir.y))) * (1.0 - smoothstep(0.10, 0.72, uv.y));
    color += twilight * vec3(0.32, 0.11, 0.035);
    vec2 cell = floor(uv * vec2(290.0, 160.0));
    float star = step(0.997, starNoise(cell)) * (0.25 + 0.75 * starNoise(cell + 17.0));
    color += star * (1.0 - day) * smoothstep(0.30, 0.62, uv.y) * vec3(0.73, 0.82, 1.0);
    color += uSunColor * twilight * 0.07;
    color = mix(color, color + uSkyColor * 0.16, 0.5);
    FragColor = vec4(color, 1.0);
}
