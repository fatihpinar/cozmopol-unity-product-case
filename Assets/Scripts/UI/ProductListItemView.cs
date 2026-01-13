using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class ProductListItemView : MonoBehaviour
{
    [SerializeField] private RawImage thumbnailImage;
    [SerializeField] private TextMeshProUGUI productNameText;
    [SerializeField] private TextMeshProUGUI companyNameText;
    [SerializeField] private Button clickButton;

    private Product _boundProduct;
    public event Action<Product> Clicked;

    private void Awake()
    {
        if (clickButton == null)
            clickButton = GetComponent<Button>();

        if (clickButton != null)
            clickButton.onClick.AddListener(() => Clicked?.Invoke(_boundProduct));
    }

    public void Bind(Product product)
    {
        _boundProduct = product;
        productNameText.text = product.name;
        companyNameText.text = product.companyName;

        StopAllCoroutines();
        if (!string.IsNullOrEmpty(product.imageUrl))
            StartCoroutine(LoadThumbnail(product.imageUrl));
    }

    private IEnumerator LoadThumbnail(string url)
    {
        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Image load failed: {url}");
                yield break;
            }

            thumbnailImage.texture = DownloadHandlerTexture.GetContent(request);
        }
    }
}