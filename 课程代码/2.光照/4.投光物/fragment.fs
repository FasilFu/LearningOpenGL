
#version 330 core
out vec4 FragColor;

struct Material{
    sampler2D diffuse;
    sampler2D specular;
    float shininess;
};
uniform Material material;

struct Light{
    vec3 position;
    vec3 direction;
    float cutOff;
    float outerCutOff;

    vec3 ambient;
    vec3 diffuse;
    vec3 specular;

    float constant;
    float linear;
    float quadratic;
};
uniform Light light;

uniform vec3 objectColor;
uniform vec3 lightColor;
uniform vec3 viewPos;

in vec3 Normal;
in vec3 FragPos;
in vec2 TexCoords;

void main()
{
    //环境光
    vec3 ambient = light.ambient *  vec3(texture(material.diffuse, TexCoords));
    vec3 lightDir = normalize(light.position - FragPos);
    vec3 result = vec3(1.0f);

    float theta = dot(lightDir, normalize(-light.direction));
    float epsilon = light.cutOff - light.outerCutOff;
    float idensity = clamp((theta - light.outerCutOff)/epsilon, 0.0, 1.0);
    
    //漫反射
    vec3 norm = normalize(Normal);
    float diff = max(dot(norm, lightDir),0.0);
    vec3 diffuse = light.diffuse * diff * vec3(texture(material.diffuse, TexCoords));

    //镜面光
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(0.0,dot(viewDir, reflectDir)),material.shininess);
    vec3 specular = light.specular * spec * vec3(texture(material.specular, TexCoords));

    //衰减
    float distance = length(light.position - FragPos);
    float attenuation = 1.0 / (light.constant + light.linear * distance + light.quadratic * (distance * distance));

    result = (ambient + (diffuse + specular)* idensity ) * attenuation  ;
    
    
    FragColor = vec4(result, 1.0);
}