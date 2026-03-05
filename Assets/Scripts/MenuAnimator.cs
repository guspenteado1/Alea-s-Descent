using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class MenuAnimator : MonoBehaviour
{
    public Sprite titleSprite; 

    public UIDocument uiDocument;

    [Header("Configurações da Animação")]
    public float scaleFactor = 1.05f;
    public float animationDuration = 2f; 
    
    public AnimationCurve animationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private VisualElement titleImageElement;

    private void Awake()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
            if (uiDocument == null)
            {
                Debug.LogError("MenuAnimator: UIDocument não encontrado no GameObject ou não atribuído.");
                enabled = false;
                return;
            }
        }

        var root = uiDocument.rootVisualElement;
        
        titleImageElement = root.Q<VisualElement>("TitleImage");

        if (titleImageElement == null)
        {
            Debug.LogError("MenuAnimator: VisualElement 'TitleImage' não encontrado no UXML. Certifique-se de que o nome está correto.");
            enabled = false;
            return;
        }

        if (titleSprite != null)
        {
            titleImageElement.style.backgroundImage = new StyleBackground(titleSprite);
            titleImageElement.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        }
        else
        {
            Debug.LogWarning("MenuAnimator: Sprite de título não atribuído. A imagem não será exibida.");
        }
    }

    private void OnEnable()
    {
        if (titleImageElement != null)
        {
            titleImageElement.style.scale = new Scale(Vector2.one);
            StartCoroutine(PulseAnimation());
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (titleImageElement != null)
        {
            titleImageElement.style.scale = new Scale(Vector2.one);
        }
    }

    private IEnumerator PulseAnimation()
    {
        float timer = 0f;
        float speed = (2f * Mathf.PI) / animationDuration;

        while (true) 
        {
            timer += Time.deltaTime;
            float cosValue = Mathf.Cos(timer * speed);
            float pulseValue = (-cosValue + 1f) / 2f;
            float easedValue = animationCurve.Evaluate(pulseValue);
            float currentScale = Mathf.Lerp(1.0f, scaleFactor, easedValue);
            
            titleImageElement.style.scale = new Scale(new Vector2(currentScale, currentScale));

            yield return null;
        }
    }
}