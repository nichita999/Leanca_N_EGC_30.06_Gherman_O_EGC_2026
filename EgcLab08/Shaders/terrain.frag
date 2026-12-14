#version 330 core

// Tema, varianta B: terenul colorat dupa inaltime si panta, luminat de soare (lumina directionala).

in vec3 vWorldPos;
in vec3 vNormal;

uniform vec3 uViewPos;
uniform bool uBlinn;
uniform vec3 uAttenuation;
uniform vec3 uLightPos;
uniform vec3 uLightColor;
uniform vec3 uSunDir;      // directia SPRE soare
uniform vec3 uSunColor;
uniform vec3 uSkyColor;    // lumina ambientala (cerul)

uniform float uWaterLevel;
uniform float uSnowLevel;
uniform float uRockSlope;  // sub acest dot(N, sus) apare stanca

out vec4 FragColor;

void main()
{
    vec3 N = normalize(vNormal);
    float h = vWorldPos.y;
    float flatness = N.y;   // dot(N, (0, 1, 0)): 1 = plat, 0 = vertical

    vec3 grass = vec3(0.28, 0.5, 0.2);
    vec3 rock  = vec3(0.45, 0.42, 0.38);
    vec3 snow  = vec3(0.95, 0.96, 1.0);
    vec3 sand  = vec3(0.8, 0.72, 0.5);
    vec3 water = vec3(0.1, 0.3, 0.55);

    vec3 base = grass;
    base = mix(sand, base, smoothstep(uWaterLevel + 0.05, uWaterLevel + 0.3, h));
    base = mix(rock, base, smoothstep(uRockSlope - 0.05, uRockSlope + 0.05, flatness));
    base = mix(base, snow, smoothstep(uSnowLevel - 0.15, uSnowLevel + 0.15, h) * smoothstep(0.55, 0.75, flatness));

    float shininess = 8.0, ks = 0.05;
    if (h < uWaterLevel)
    {
        // Apa: suprafata plata, lucioasa.
        N = vec3(0.0, 1.0, 0.0);
        base = mix(water, water * 0.5, clamp((uWaterLevel - h) * 0.8, 0.0, 1.0));
        shininess = 64.0;
        ks = 0.8;
    }

    vec3 L = normalize(uSunDir);
    vec3 V = normalize(uViewPos - vWorldPos);
    float diffuse = max(dot(N, L), 0.0);
    float specular = 0.0;
    if (diffuse > 0.0)
    {
        if (uBlinn)
        {
            vec3 H = normalize(L + V);
            specular = pow(max(dot(N, H), 0.0), 4.0 * shininess);
        }
        else
        {
            vec3 R = reflect(-L, N);
            specular = pow(max(dot(R, V), 0.0), shininess);
        }
    }

    vec3 toPoint = uLightPos - vWorldPos;
    float d = length(toPoint);
    vec3 pointDir = normalize(toPoint);
    float pointDiffuse = max(dot(N, pointDir), 0.0);
    float pointSpecular = 0.0;
    if (pointDiffuse > 0.0)
    {
        if (uBlinn)
        {
            vec3 H = normalize(pointDir + V);
            pointSpecular = pow(max(dot(N, H), 0.0), 4.0 * shininess);
        }
        else
        {
            vec3 R = reflect(-pointDir, N);
            pointSpecular = pow(max(dot(R, V), 0.0), shininess);
        }
    }
    float attenuation = 1.0 / max(0.001, uAttenuation.x + uAttenuation.y * d + uAttenuation.z * d * d);

    vec3 color = uSkyColor * base * (0.6 + 0.4 * N.y)
               + (diffuse * base + ks * specular) * uSunColor
               + 0.75 * attenuation * (pointDiffuse * base + ks * pointSpecular) * uLightColor;
    FragColor = vec4(color, 1.0);
}
