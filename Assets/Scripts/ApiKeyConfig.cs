using UnityEngine;

[CreateAssetMenu(fileName = "ApiKeyConfig", menuName = "Config/API Key Configuration", order = 1)]
public class ApiKeyConfig : ScriptableObject
{
    [Header("Google API")]
    [SerializeField] private string googleApiKey = "";

    public string GoogleApiKey => googleApiKey;
}