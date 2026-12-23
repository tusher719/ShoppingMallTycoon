// Assets/_Game/Scripts/UI/StoryUI.cs
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Short picture story that tells new players why the mall needs them.
public class StoryUI : MonoBehaviour
{
    [Serializable]
    private class Page
    {
        public Sprite picture;
        public string title;
        [TextArea] public string text;
    }

    [SerializeField] private GameObject panel;
    [SerializeField] private Image picture;
    [SerializeField] private RectTransform pictureCard;
    [SerializeField] private TextMeshProUGUI txtTitle;
    [SerializeField] private TextMeshProUGUI txtBody;
    [SerializeField] private Image[] dots;
    [SerializeField] private Button btnNext;
    [SerializeField] private TextMeshProUGUI txtNext;
    [SerializeField] private Button btnSkip;
    [SerializeField] private Color dotOn = Color.white, dotOff = Color.grey;
    [SerializeField] private Page[] pages;

    public bool IsOpen => panel.activeSelf;

    private int _page;
    private bool _typing;
    private Action _onDone;

    void Awake()
    {
        btnNext.onClick.AddListener(Next);
        btnSkip.onClick.AddListener(Close);
    }

    public void Play(Action onDone)
    {
        _onDone = onDone;
        _page = 0;
        Time.timeScale = 0f;    // the mall waits until the story is read
        panel.SetActive(true);
        Show();
    }

    private void Next()
    {
        // The first tap finishes the text, the second one turns the page
        if (_typing) { StopAllCoroutines(); FinishText(); return; }
        if (++_page >= pages.Length) Close();
        else Show();
    }

    private void Close()
    {
        StopAllCoroutines();
        Time.timeScale = 1f;
        panel.SetActive(false);
        _onDone?.Invoke();
    }

    private void Show()
    {
        Page p = pages[_page];
        picture.sprite = p.picture;
        txtTitle.text = p.title;
        txtBody.text = p.text;
        txtNext.text = _page == pages.Length - 1 ? "Let's Go!" : "Next";
        for (int i = 0; i < dots.Length; i++) dots[i].color = i == _page ? dotOn : dotOff;
        StopAllCoroutines();
        StartCoroutine(Reveal());
    }

    private IEnumerator Reveal()
    {
        _typing = true;
        float chars = 0f;
        for (float t = 0f; chars < txtBody.text.Length; t += Time.unscaledDeltaTime)
        {
            pictureCard.localScale = Vector3.one * UIAnim.EaseOutBack(0.85f, 1f, t / 0.4f);
            chars = t * 45f;
            txtBody.maxVisibleCharacters = (int)chars;
            yield return null;
        }
        FinishText();
    }

    private void FinishText()
    {
        _typing = false;
        pictureCard.localScale = Vector3.one;
        txtBody.maxVisibleCharacters = int.MaxValue;
    }
}
