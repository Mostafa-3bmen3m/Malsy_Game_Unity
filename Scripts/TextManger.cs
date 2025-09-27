using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class TextSequence
{
    [TextArea(3, 5)]
    public string text;
    public float displayDuration = 3f;
    public Color textColor = Color.white;
    public bool useCustomColor = false;
}

public class TextManger : MonoBehaviour
{
    [Header("Text Display Settings")]
    public TextMeshProUGUI textDisplay;
    public bool autoStart = true;
    public float startDelay = 1f;
    public bool loopTexts = false;
    
    [Header("Scene Loading")]
    public string nextSceneName = "GameScene";
    public float sceneLoadDelay = 1f;
    
    [Header("Skip Settings")]
    public bool allowSkip = true;
    public KeyCode skipKey = KeyCode.Return;
    public GameObject skipButton; 
    public float skipButtonDelay = 3f;
    
    [Header("Text Sequences")]
    public List<TextSequence> textSequences = new List<TextSequence>();
    
    [Header("Animation Settings")]
    public float fadeInDuration = 0.5f;
    public float fadeOutDuration = 0.5f;
    public bool useFadeEffect = true;
    public float buttonFadeInDuration = 1f; // Duration for button fade in
    
    [Header("Story Settings")]
    public bool useStoryTexts = true;
    public float baseReadingTime = 2.5f;
    public float extraTimePerWord = 0.2f;
    
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioMixerGroup audioMixerGroup;
    public AudioClip backgroundMusic;
    public AudioClip textSoundEffect;
    public float musicVolume = 0.7f;
    public float soundEffectVolume = 0.8f;
    
    private int currentTextIndex = 0;
    private bool isDisplaying = false;
    private Coroutine textCoroutine;
    private bool skipButtonVisible = false;
    private CanvasGroup skipButtonCanvasGroup;
    
    void Start()
    {
        if (skipButton != null)
        {
            skipButton.SetActive(false);
            
            skipButtonCanvasGroup = skipButton.GetComponent<CanvasGroup>();
            if (skipButtonCanvasGroup == null)
            {
                skipButtonCanvasGroup = skipButton.AddComponent<CanvasGroup>();
            }
            
            skipButtonCanvasGroup.alpha = 0f;
        }
        
        SetupAudio();
        
        if (useStoryTexts)
        {
            SetupStoryTexts();
        }
        
        if (autoStart)
        {
            StartTextSequence();
        }
    }
    
    private void SetupAudio()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.volume = musicVolume;
        
        if (audioMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = audioMixerGroup;
        }
        
        if (backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.Play();
        }
    }
    
    private void SetupStoryTexts()
    {
        textSequences.Clear();
        
        AddTextSequence("Long Time Ago", CalculateReadingTime("Long Time Ago"), Color.white);
        AddTextSequence("A Group of Heros Sacrificed Everything to Save The World", CalculateReadingTime("A Group of Heros Sacrificed Everything to Save The World"), Color.white);
        AddTextSequence("Through Blood , Bravery and Sorrow", CalculateReadingTime("Through Blood , Bravery and Sorrow"), Color.white);
        AddTextSequence("They have Beaten the Darkness King", CalculateReadingTime("They have Beaten the Darkness King"), Color.white);
        AddTextSequence("And Brought Peace to the world", CalculateReadingTime("And Brought Peace to the world"), Color.white);
        AddTextSequence("But His Belivers Stayed in Darkness", CalculateReadingTime("But His Belivers Stayed in Darkness"), Color.white);
        AddTextSequence("2025 , at the Field of Hopes and Dreams", CalculateReadingTime("2025 , at the Field of Hopes and Dreams"), Color.white);
        AddTextSequence("a new Story with a new hero has Started", CalculateReadingTime("a new Story withe a new hero has Started"), Color.white);
    }
    
    private float CalculateReadingTime(string text)
    {
        string[] words = text.Split(' ');
        int wordCount = words.Length;
        
        float readingTime = baseReadingTime + (wordCount * extraTimePerWord);
        
        return Mathf.Max(readingTime, 2f);
    }
    
    public void StartTextSequence()
    {
        if (textSequences.Count == 0)
        {
            Debug.LogWarning("No text sequences found!");
            return;
        }
        
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
        }
        
        skipButtonVisible = false;
        
        textCoroutine = StartCoroutine(DisplayTextSequence());
        
        if (allowSkip)
        {
            StartCoroutine(ShowSkipButtonAfterDelay());
        }
    }
    
    public void StopTextSequence()
    {
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
            textCoroutine = null;
        }
        
        if (textDisplay != null)
        {
            textDisplay.text = "";
        }
        
        isDisplaying = false;
    }
    
    public void NextText()
    {
        if (isDisplaying)
        {
            currentTextIndex++;
            if (currentTextIndex >= textSequences.Count)
            {
                currentTextIndex = 0;
            }
        }
    }
    
    public void PreviousText()
    {
        if (isDisplaying)
        {
            currentTextIndex--;
            if (currentTextIndex < 0)
            {
                currentTextIndex = textSequences.Count - 1; 
            }
        }
    }
    
    private IEnumerator DisplayTextSequence()
    {
        isDisplaying = true;
        
        yield return new WaitForSeconds(startDelay);
        
        while (isDisplaying)
        {
            if (textSequences.Count == 0) break;
            
            TextSequence currentSequence = textSequences[currentTextIndex];
            
            if (textDisplay != null)
            {
                textDisplay.text = currentSequence.text;
                
                if (currentSequence.useCustomColor)
                {
                    textDisplay.color = currentSequence.textColor;
                }
                
                // Play text sound effect
                PlayTextSound();
                
                if (useFadeEffect)
                {
                    yield return StartCoroutine(FadeText(true));
                }
                
                yield return new WaitForSeconds(currentSequence.displayDuration);
                
                if (useFadeEffect)
                {
                    yield return StartCoroutine(FadeText(false));
                }
            }
            
            currentTextIndex++;
            if (currentTextIndex >= textSequences.Count)
            {
                isDisplaying = false;
                StartCoroutine(LoadNextScene());
                break;
            }
        }
    }
    
    private IEnumerator FadeText(bool fadeIn)
    {
        if (textDisplay == null) yield break;
        
        float duration = fadeIn ? fadeInDuration : fadeOutDuration;
        float startAlpha = fadeIn ? 0f : 1f;
        float endAlpha = fadeIn ? 1f : 0f;
        
        Color startColor = textDisplay.color;
        startColor.a = startAlpha;
        textDisplay.color = startColor;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            
            Color currentColor = textDisplay.color;
            currentColor.a = alpha;
            textDisplay.color = currentColor;
            
            yield return null;
        }
        
        Color finalColor = textDisplay.color;
        finalColor.a = endAlpha;
        textDisplay.color = finalColor;
    }
    
    public void SetTextDisplay(TextMeshProUGUI newTextDisplay)
    {
        textDisplay = newTextDisplay;
    }
    
    public void AddTextSequence(string text, float duration = 3f, Color color = default)
    {
        TextSequence newSequence = new TextSequence
        {
            text = text,
            displayDuration = duration,
            textColor = color == default ? Color.white : color,
            useCustomColor = color != default
        };
        
        textSequences.Add(newSequence);
    }
    
    public void ClearTextSequences()
    {
        textSequences.Clear();
    }

    void Update()
    {
        if (allowSkip && skipButtonVisible && Input.GetKeyDown(skipKey))
        {
            SkipToNextScene();
        }
    }
    
    private IEnumerator ShowSkipButtonAfterDelay()
    {
        yield return new WaitForSeconds(skipButtonDelay);
        
        if (skipButton != null)
        {
            skipButton.SetActive(true);
            skipButtonVisible = true;
            
            yield return StartCoroutine(FadeButton(true));
        }
    }
    
    private IEnumerator FadeButton(bool fadeIn)
    {
        if (skipButtonCanvasGroup == null) yield break;
        
        float startAlpha = fadeIn ? 0f : 1f;
        float endAlpha = fadeIn ? 1f : 0f;
        float duration = fadeIn ? buttonFadeInDuration : 0.3f;
        
        skipButtonCanvasGroup.alpha = startAlpha;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            skipButtonCanvasGroup.alpha = alpha;
            
            yield return null;
        }
        
        skipButtonCanvasGroup.alpha = endAlpha;
    }
    
    public void SkipToNextScene()
    {
        if (textCoroutine != null)
        {
            StopCoroutine(textCoroutine);
            textCoroutine = null;
        }
        
        isDisplaying = false;
        
        if (skipButton != null && skipButtonCanvasGroup != null)
        {
            StartCoroutine(FadeButton(false));
        }
        
        skipButtonVisible = false;
        
        if (textDisplay != null)
        {
            textDisplay.text = "";
        }
        
        StartCoroutine(LoadNextScene());
    }
    
    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(sceneLoadDelay);
        
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("Next scene name is not set!");
        }
    }
    
    private void PlayTextSound()
    {
        if (textSoundEffect != null && audioSource != null)
        {
            audioSource.PlayOneShot(textSoundEffect, soundEffectVolume);
        }
    }
    
    public void StopBackgroundMusic()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (audioSource != null)
        {
            audioSource.volume = musicVolume;
        }
    }
    
    public void SetSoundEffectVolume(float volume)
    {
        soundEffectVolume = Mathf.Clamp01(volume);
    }
}
