// Assets/_Game/Scripts/UI/EmoteUI.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Small bubbles above customers: happy, angry, VIP, waiting.
public class EmoteUI : MonoBehaviour
{
    [SerializeField] private Image template;
    [SerializeField] private Sprite happy;
    [SerializeField] private Sprite angry;
    [SerializeField] private Sprite vip;
    [SerializeField] private Sprite waiting;
    [SerializeField] private Sprite wish;       // empty bubble, the shop icon goes inside
    private readonly Stack<Image> _pool = new();

    void Awake() => template.gameObject.SetActive(false);
    void OnEnable() { CustomerController.OnEmote += Show; CustomerController.OnWish += ShowWish; }
    void OnDisable() { CustomerController.OnEmote -= Show; CustomerController.OnWish -= ShowWish; }

    // The template's only child shows the wished shop
    private Image Take(Sprite inside)
    {
        Image img = _pool.Count > 0 ? _pool.Pop() : Instantiate(template, transform);
        var icon = img.transform.GetChild(0).GetComponent<Image>();
        icon.sprite = inside;
        icon.gameObject.SetActive(inside != null);
        return img;
    }

    private void ShowWish(Transform target, Sprite shopIcon)
    {
        Image img = Take(shopIcon);
        img.sprite = wish;
        StartCoroutine(Follow(img, target, 2.6f));
    }

    private void Show(Transform target, CustomerController.Emote emote)
    {
        Image img = Take(null);
        img.sprite = emote switch
        {
            CustomerController.Emote.Angry => angry,
            CustomerController.Emote.Vip => vip,
            CustomerController.Emote.Waiting => waiting,
            _ => happy
        };
        StartCoroutine(Follow(img, target, emote == CustomerController.Emote.Vip ? 3f : 1.4f));
    }

    private IEnumerator Follow(Image img, Transform target, float duration)
    {
        img.gameObject.SetActive(true);
        for (float t = 0f; t < duration && target != null; t += Time.deltaTime)
        {
            Vector3 p = Camera.main.WorldToScreenPoint(target.position + Vector3.up * 1.9f);
            p.z = 0f;
            img.transform.position = p;
            float scale = t < 0.25f ? UIAnim.EaseOutBack(0.2f, 1f, t / 0.25f) : 1f;
            img.transform.localScale = Vector3.one * (duration - t < 0.2f ? (duration - t) / 0.2f : scale);
            yield return null;
        }
        img.gameObject.SetActive(false);
        _pool.Push(img);
    }
}
