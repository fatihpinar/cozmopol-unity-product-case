using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ProductFormController : MonoBehaviour
{
    [Header("Root")]
    [SerializeField] private GameObject rootPanel;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private TMP_InputField companyInput;
    [SerializeField] private TMP_InputField imageUrlInput;
    [SerializeField] private TMP_InputField priceInput;
    [SerializeField] private Toggle isActiveToggle;
    [SerializeField] private RawImage previewImage;
    [SerializeField] private Texture2D placeholderTexture;

    [Header("Buttons")]
    [SerializeField] private Button deleteButton;

    [Header("Delete Confirm")]
    [SerializeField] private GameObject deleteConfirmPanel;

    [Header("Dependencies")]
    [SerializeField] private ProductApiClient apiClient;
    [SerializeField] private ProductListScreen listScreen;

    private bool _isEditMode;
    private Product _currentProduct;

    private void Awake()
    {
        if (rootPanel != null)
            rootPanel.SetActive(false);

        if (deleteConfirmPanel != null)
            deleteConfirmPanel.SetActive(false);

        if (imageUrlInput != null)
            imageUrlInput.onEndEdit.AddListener(OnImageUrlChanged);
    }

    public void OpenForNew()
    {
        _isEditMode = false;
        _currentProduct = null;

        rootPanel.SetActive(true);

        titleText.text = "Yeni Ürün";
        nameInput.text = "";
        companyInput.text = "";
        imageUrlInput.text = "";
        priceInput.text = "";
        isActiveToggle.isOn = true;

        deleteButton.gameObject.SetActive(false);
        deleteConfirmPanel.SetActive(false);

        previewImage.texture = placeholderTexture;
    }

    public void OpenForEdit(Product product)
    {
        _isEditMode = true;
        _currentProduct = product;

        rootPanel.SetActive(true);

        titleText.text = "Ürünü Düzenle";
        nameInput.text = product.name;
        companyInput.text = product.companyName;
        imageUrlInput.text = product.imageUrl;
        priceInput.text = product.price.ToString("0.##");
        isActiveToggle.isOn = product.isActive;

        deleteButton.gameObject.SetActive(true);
        deleteConfirmPanel.SetActive(false);

        if (!string.IsNullOrEmpty(product.imageUrl))
            StartCoroutine(LoadPreview(product.imageUrl));
        else
            previewImage.texture = placeholderTexture;
    }

    public void Close()
    {
        deleteConfirmPanel.SetActive(false);
        rootPanel.SetActive(false);
    }

    public void OnSaveClicked()
    {
        if (!TryBuildProduct(out var product))
            return;

        if (_isEditMode && !string.IsNullOrEmpty(_currentProduct?.id))
        {
            product.id = _currentProduct.id;
            StartCoroutine(UpdateProduct(product));
        }
        else
        {
            StartCoroutine(CreateProduct(product));
        }
    }

    public void OnCancelClicked()
    {
        Close();
    }

    public void OnDeleteClicked()
    {
        if (string.IsNullOrEmpty(_currentProduct?.id))
            return;

        deleteConfirmPanel.SetActive(true);
    }

    public void OnConfirmDeleteClicked()
    {
        if (string.IsNullOrEmpty(_currentProduct?.id))
        {
            deleteConfirmPanel.SetActive(false);
            return;
        }

        StartCoroutine(DeleteProduct(_currentProduct.id));
    }

    public void OnCancelDeleteClicked()
    {
        deleteConfirmPanel.SetActive(false);
    }

    private void OnImageUrlChanged(string url)
    {
        if (rootPanel.activeSelf && !string.IsNullOrEmpty(url))
            StartCoroutine(LoadPreview(url));
    }

    private IEnumerator LoadPreview(string url)
    {
        if (string.IsNullOrEmpty(url))
        {
            previewImage.texture = placeholderTexture;
            yield break;
        }

        using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                previewImage.texture = placeholderTexture;
                yield break;
            }

            previewImage.texture = DownloadHandlerTexture.GetContent(request);
        }
    }

    private bool TryBuildProduct(out Product product)
    {
        product = new Product
        {
            name = nameInput.text.Trim(),
            companyName = companyInput.text.Trim(),
            imageUrl = imageUrlInput.text.Trim(),
            isActive = isActiveToggle.isOn
        };

        if (string.IsNullOrEmpty(product.name))
        {
            Debug.LogWarning("Name is required");
            return false;
        }

        if (!float.TryParse(priceInput.text.Replace(',', '.'), out float price))
        {
            Debug.LogWarning("Invalid price");
            return false;
        }

        product.price = price;
        return true;
    }

    private IEnumerator CreateProduct(Product product)
    {
        yield return apiClient.CreateProduct(product,
            created =>
            {
                Debug.Log($"Product created: {created.name}");
                Close();
                listScreen.ReloadList();
            },
            err => Debug.LogError($"Create failed: {err}")
        );
    }

    private IEnumerator UpdateProduct(Product product)
    {
        yield return apiClient.UpdateProduct(product,
            updated =>
            {
                Debug.Log($"Product updated: {updated.id}");
                Close();
                listScreen.ReloadList();
            },
            err => Debug.LogError($"Update failed: {err}")
        );
    }

    private IEnumerator DeleteProduct(string id)
    {
        yield return apiClient.DeleteProduct(id,
            () =>
            {
                Debug.Log($"Product deleted: {id}");
                deleteConfirmPanel.SetActive(false);
                Close();
                listScreen.ReloadList();
            },
            err =>
            {
                Debug.LogError($"Delete failed: {err}");
                deleteConfirmPanel.SetActive(false);
            }
        );
    }
}