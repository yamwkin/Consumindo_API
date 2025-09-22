using UnityEngine;
using System.Net.Http;
using System.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class AulaPokemon : MonoBehaviour
{
    private readonly HttpClient httpClient = new HttpClient();
    private const string baseUrl = "https://pokeapi.co/api/v2/pokemon/";
    public Image wooperImg;
    public TextMeshProUGUI wooperText;


    async void Start()
    {

        Pokemon wooper = await GetDadosPokemon("wooper");

        if (wooper != null)
        {
            Debug.Log($"Nome: {wooper.name}");
            Debug.Log($"ID: {wooper.id}");
            Debug.Log($"Altura: {wooper.height}");
            Debug.Log($"Peso: {wooper.weight}");
            Debug.Log($"Experiência Base: {wooper.base_experience}");

            if (wooper.types != null && wooper.types.Length > 0)
            {
                Debug.Log($"Tipo Principal: {wooper.types[0].type.name}");
            }

            StartCoroutine(LoadPokemonSprite(wooper.sprites.front_default));

            // Pokémon: {wooper.name} ; Tipo: {wooper.types[0].type.name}
            wooperText.text = "Pokémon: " + wooper.name + " ; Tipo: " + wooper.types[0].type.name;
        }
    }

    public async Task<Pokemon> GetDadosPokemon(string nome)
    {

        string url = baseUrl + nome.ToLower();

        HttpResponseMessage response = await httpClient.GetAsync(url);
        string jsonResponse = await response.Content.ReadAsStringAsync();
        Pokemon pokemon = JsonUtility.FromJson<Pokemon>(jsonResponse);
        return pokemon;
    }
    IEnumerator LoadPokemonSprite(string spriteUrl)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(spriteUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
                wooperImg.sprite = sprite;
                Debug.Log("Imagem de Wooper carregada com sucesso!");
            }
            else
            {
                Debug.LogError($"Erro ao carregar imagem: {request.error}");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnDestroy()
    {
        httpClient?.Dispose();
    }
}