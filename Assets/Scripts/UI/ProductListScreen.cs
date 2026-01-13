using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProductListScreen : MonoBehaviour
{
    [SerializeField] private ProductApiClient apiClient;
    [SerializeField] private ProductFormController formController;
    [SerializeField] private Transform contentRoot;
    [SerializeField] private ProductListItemView itemPrefab;
    [SerializeField] private GameObject loadingIndicator;

    private readonly List<GameObject> _spawnedItems = new List<GameObject>();

    private void Start()
    {
        ReloadList();
    }

    public void ReloadList()
    {
        StartCoroutine(LoadAndRenderProducts());
    }

    public void OnNewButtonClicked()
    {
        formController?.OpenForNew();
    }

    private IEnumerator LoadAndRenderProducts()
    {
        SetLoading(true);

        List<Product> products = null;
        string error = null;

        yield return apiClient.GetProducts(
            result => products = result,
            err => error = err
        );

        SetLoading(false);

        if (!string.IsNullOrEmpty(error))
        {
            Debug.LogError($"Failed to load products: {error}");
            yield break;
        }

        ClearItems();

        foreach (var product in products)
        {
            var itemGO = Instantiate(itemPrefab.gameObject, contentRoot);
            var view = itemGO.GetComponent<ProductListItemView>();
            view.Bind(product);
            view.Clicked += OnItemClicked;
            _spawnedItems.Add(itemGO);
        }
    }

    private void OnItemClicked(Product product)
    {
        formController?.OpenForEdit(product);
    }

    private void ClearItems()
    {
        foreach (var go in _spawnedItems)
            Destroy(go);

        _spawnedItems.Clear();
    }

    private void SetLoading(bool isLoading)
    {
        loadingIndicator?.SetActive(isLoading);
    }
}