using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float _hoverScale = 1.2f;
    [SerializeField] private float _animationSpeed = 10f;
    
    private Image buttonImage;
    private Coroutine animationCoroutine;
    private Vector3 originalScale;
    
    private void Start()
    {
        originalScale = transform. localScale;
    }

    public void SetTargetImage(Image image)
    {
        buttonImage = image;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (animationCoroutine != null)
            {StopCoroutine (animationCoroutine);}
        
        animationCoroutine = StartCoroutine(AnimateScale(originalScale * _hoverScale));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (animationCoroutine != null)
            {StopCoroutine (animationCoroutine);}
        
        animationCoroutine = StartCoroutine(AnimateScale(originalScale));
    }

    private IEnumerator AnimateScale(Vector3 targetScale)
    {
        while (Vector3.Distance(transform.localScale, targetScale) > 0.01f){
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * _animationSpeed);
            yield return null;
        }
    }
}