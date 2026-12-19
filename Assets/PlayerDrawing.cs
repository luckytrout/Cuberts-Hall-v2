using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class PlayerDrawing : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    public Image drawingImage;
    public float penWidth = 10f;
    public Color penColor = Color.black;

    private RectTransform canvasRectTransform;
    private RectTransform imageRectTransform;

    private List<Image> drawnImages = new List<Image>();
    private bool isDrawing = false;

    private void Start()
    {
        canvasRectTransform = GetComponent<RectTransform>();
        imageRectTransform = drawingImage.GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDrawing = true;
        Draw(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isDrawing)
        {
            Draw(eventData.position);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDrawing = false;
    }

    private void Draw(Vector2 screenPos)
    {
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform, screenPos, null, out localPos);

        // Check if the local position is within the bounds of the image
        if (RectTransformUtility.RectangleContainsScreenPoint(imageRectTransform, screenPos))
        {
            // Check if there's already a drawn image at the current position
            Image existingImage = drawnImages.Find(image => RectTransformUtility.RectangleContainsScreenPoint(image.rectTransform, screenPos));

            if (existingImage != null)
            {
                // Update the color of the existing image
                existingImage.color = penColor;
            }
            else
            {
                // Instantiate a new image if there's no existing image at the position
                Image newImage = Instantiate(drawingImage, transform);
                newImage.rectTransform.anchoredPosition = localPos;
                newImage.color = penColor;
                newImage.rectTransform.sizeDelta = new Vector2(penWidth, penWidth);

                // Keep track of the drawn images
                drawnImages.Add(newImage);
            }
        }
    }
}
