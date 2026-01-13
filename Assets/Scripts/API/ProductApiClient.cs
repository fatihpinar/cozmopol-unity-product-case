using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ProductApiClient : MonoBehaviour
{
    [SerializeField] private string baseUrl = "http://localhost:3001";

    public IEnumerator GetProducts(Action<List<Product>> onSuccess, Action<string> onError = null)
    {
        using (UnityWebRequest request = UnityWebRequest.Get($"{baseUrl}/products"))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke(request.error);
                yield break;
            }

            string wrapped = "{\"items\":" + request.downloadHandler.text + "}";
            ProductListWrapper data = JsonUtility.FromJson<ProductListWrapper>(wrapped);
            onSuccess?.Invoke(data.items);
        }
    }

    public IEnumerator CreateProduct(Product product, Action<Product> onSuccess, Action<string> onError = null)
    {
        string json = JsonUtility.ToJson(product);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest($"{baseUrl}/products", "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke(request.error);
                yield break;
            }

            Product created = JsonUtility.FromJson<Product>(request.downloadHandler.text);
            onSuccess?.Invoke(created);
        }
    }

    public IEnumerator UpdateProduct(Product product, Action<Product> onSuccess, Action<string> onError = null)
    {
        if (string.IsNullOrEmpty(product.id))
        {
            onError?.Invoke("Product ID is required");
            yield break;
        }

        string json = JsonUtility.ToJson(product);
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest($"{baseUrl}/products/{product.id}", "PUT"))
        {
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke(request.error);
                yield break;
            }

            Product updated = JsonUtility.FromJson<Product>(request.downloadHandler.text);
            onSuccess?.Invoke(updated);
        }
    }

    public IEnumerator DeleteProduct(string id, Action onSuccess, Action<string> onError = null)
    {
        if (string.IsNullOrEmpty(id))
        {
            onError?.Invoke("Product ID is required");
            yield break;
        }

        using (UnityWebRequest request = UnityWebRequest.Delete($"{baseUrl}/products/{id}"))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke(request.error);
                yield break;
            }

            onSuccess?.Invoke();
        }
    }
}