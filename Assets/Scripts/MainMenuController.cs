using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class MainMenuController : MonoBehaviour
{
    public UIDocument UIDoc;
    
    [Header("Character Selection")]
    public string GameSceneName = "Main";
    public VisualTreeAsset CharacterItemTemplate;
    public List<CharacterData> AllCharacters;

    private VisualElement m_MenuContainer;
    private VisualElement m_CharacterSelectionPanel;
    private VisualElement m_CarouselContainer;
    private VisualElement m_CarouselWindow; 
    
    private List<VisualElement> m_CharacterInstances = new List<VisualElement>();
    private int m_CurrentIndex = 0;
    
    private const float ITEM_WIDTH = 260f; 
    
    private const float ITEM_MARGIN = 20f; 
    
    private const float WINDOW_WIDTH = 850f; 

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.DungeonTheme);
        }
        
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1.0f);
        AudioListener.volume = savedVolume;
    
        var root = UIDoc.rootVisualElement;

        m_MenuContainer = root.Q<VisualElement>("MenuContainer");
        m_CharacterSelectionPanel = root.Q<VisualElement>("CharacterSelectionPanel");
        m_CarouselContainer = root.Q<VisualElement>("CarouselContainer");
        m_CarouselWindow = root.Q<VisualElement>("CarouselWindow");

        if (m_CarouselWindow != null)
        {
            m_CarouselWindow.style.alignItems = Align.FlexStart;
            m_CarouselWindow.style.justifyContent = Justify.FlexStart;
            m_CarouselWindow.style.width = WINDOW_WIDTH;
            m_CarouselWindow.style.overflow = Overflow.Hidden; 
        }

        var selectBtn = root.Q<Button>("SelectStartButton");
        if (selectBtn != null) 
        {
            selectBtn.text = "SELECT"; 
            selectBtn.RegisterCallback<ClickEvent>(evt => ConfirmSelection());
        }

        root.Q<Button>("StartButton")?.RegisterCallback<ClickEvent>(evt => OnStartClick()); 
        root.Q<Button>("QuitGame")?.RegisterCallback<ClickEvent>(evt => Application.Quit());
        root.Q<Button>("ChangeCharacterButton")?.RegisterCallback<ClickEvent>(evt => OpenCharacterSelection());
        
        root.Q<Button>("CharacterSelectionBackButton")?.RegisterCallback<ClickEvent>(evt => CloseCharacterSelection());
        root.Q<Button>("BtnNext")?.RegisterCallback<ClickEvent>(evt => ChangeIndex(1));
        root.Q<Button>("BtnPrev")?.RegisterCallback<ClickEvent>(evt => ChangeIndex(-1));

        var volumeSlider = root.Q<Slider>("Volume");
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume * 100f;
            volumeSlider.RegisterValueChangedCallback(evt => AudioListener.volume = evt.newValue / 100f);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            Debug.Log("SAVE DATA RESET !");
        }
    }
    private void OnStartClick()
    {
        SceneManager.LoadScene(GameSceneName);
    }

    private void OpenCharacterSelection()
    {
        m_MenuContainer.style.display = DisplayStyle.None;
        m_CharacterSelectionPanel.style.display = DisplayStyle.Flex;
        
        PopulateCarousel();

        string savedName = CharacterSelectionManager.SelectedCharacterDataName;
        m_CurrentIndex = 0;

        for(int i = 0; i < m_CharacterInstances.Count; i++)
        {
            CharacterData data = m_CharacterInstances[i].userData as CharacterData;
            if (data != null && data.name == savedName)
            {
                m_CurrentIndex = i;
                break;
            }
        }

        Invoke(nameof(UpdateCarouselVisuals), 0.05f); 
    }

    private void CloseCharacterSelection()
    {
        m_CharacterSelectionPanel.style.display = DisplayStyle.None;
        m_MenuContainer.style.display = DisplayStyle.Flex;
    }

    private void ChangeIndex(int direction)
    {
        if (m_CharacterInstances.Count == 0) return;

        m_CurrentIndex += direction;

        if (m_CurrentIndex >= m_CharacterInstances.Count)
            m_CurrentIndex = 0;
        else if (m_CurrentIndex < 0)
            m_CurrentIndex = m_CharacterInstances.Count - 1;
        
        UpdateCarouselVisuals();
    }

    private void PopulateCarousel()
    {
        m_CarouselContainer.Clear();
        m_CharacterInstances.Clear();

        if (AllCharacters == null) return;

        foreach (var data in AllCharacters)
        {
            if (data == null) continue;

            VisualElement item = CharacterItemTemplate.Instantiate();
            item.userData = data; 

            item.style.width = ITEM_WIDTH;
            item.style.marginLeft = ITEM_MARGIN;
            item.style.marginRight = ITEM_MARGIN;
            item.style.flexShrink = 0; 
            item.style.flexGrow = 0;
            
            item.style.transitionProperty = new List<StylePropertyName> { 
                new StylePropertyName("scale"), 
                new StylePropertyName("opacity"),
                new StylePropertyName("unity-background-image-tint-color")
            };
            item.style.transitionDuration = new List<TimeValue> { new TimeValue(0.3f) };

            var nameLabel = item.Q<Label>("CharacterNameLabel");
            if (nameLabel != null) nameLabel.text = data.CharacterName;

            var descLabel = item.Q<Label>("CharacterDescriptionLabel");
            if (descLabel != null) 
            {
                descLabel.text = data.Description;
                descLabel.style.whiteSpace = WhiteSpace.Normal;
                descLabel.style.fontSize = 10;
                descLabel.style.color = new StyleColor(new Color(0.9f, 0.9f, 0.9f));
                descLabel.style.display = DisplayStyle.Flex; 
            }

            var spriteEl = item.Q<VisualElement>("CharacterSprite");
            if (spriteEl != null && data.DefaultSprite != null) 
            {
                spriteEl.style.backgroundImage = new StyleBackground(data.DefaultSprite);
            }

            var indicator = item.Q<VisualElement>("SelectionIndicator");
            if(indicator != null) indicator.style.display = DisplayStyle.None;

            m_CarouselContainer.Add(item);
            m_CharacterInstances.Add(item);
        }
    }

    private void UpdateCarouselVisuals()
    {
        if (m_CharacterInstances.Count == 0) return;

        float itemFullStride = ITEM_WIDTH + (ITEM_MARGIN * 2); 

        float startOffset = (WINDOW_WIDTH * 0.5f) - (ITEM_WIDTH * 0.5f + ITEM_MARGIN);
        
        float targetX = startOffset - (m_CurrentIndex * itemFullStride);
        
        m_CarouselContainer.style.translate = new Translate(targetX, 0, 0);

        for (int i = 0; i < m_CharacterInstances.Count; i++)
        {
            var item = m_CharacterInstances[i];
            var descLabel = item.Q<Label>("CharacterDescriptionLabel");

            if (i == m_CurrentIndex)
            {
                item.style.scale = new Scale(Vector2.one * 1.4f); 
                item.style.opacity = 1f; 
                item.style.unityBackgroundImageTintColor = Color.white; 
                
                if (descLabel != null) descLabel.style.visibility = Visibility.Visible;
            }
            else
            {
                item.style.scale = new Scale(Vector2.one * 0.7f); 
                item.style.opacity = 0.5f; 
                item.style.unityBackgroundImageTintColor = new Color(0.6f, 0.6f, 0.6f); 
                
                if (descLabel != null) descLabel.style.visibility = Visibility.Hidden;
            }
        }
    }

    private void ConfirmSelection()
    {
        if (m_CharacterInstances.Count > 0)
        {
            CharacterData selected = m_CharacterInstances[m_CurrentIndex].userData as CharacterData;
            
            if (selected != null)
            {
                CharacterSelectionManager.SelectedCharacterDataName = selected.name;
                Debug.Log($"Character Selected: {selected.CharacterName}");
                CloseCharacterSelection();
            }
        }
    }
}