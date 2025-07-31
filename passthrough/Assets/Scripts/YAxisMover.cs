using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;

public class YAxisMover : MonoBehaviour
{
    [Header("Bewegungsbereich")]
    [SerializeField] private float minYPosition = 0f;
    [SerializeField] private float maxYPosition = 10f;
    
    [Header("Initialisierung")]
    [SerializeField] [Range(0, 21)] private int startValue = 0;
    
    [Header("VR Einstellungen")]
    [SerializeField] private bool constrainToYAxis = true;
    [SerializeField] private float snapThreshold = 0.1f;
    
    [Header("Map Integration")]
    [SerializeField] private GoogleMapsLoader googleMapsLoader;
    
    private int currentValue;
    private Vector3 lastValidPosition;
    private bool isBeingGrabbed = false;
    private HandGrabInteractable handGrabInteractable;
    private HandGrabInteractable parentHandGrab;
    private Rigidbody rb;

    
void Start()
{
    // Get and configure Rigidbody
    rb = GetComponent<Rigidbody>();
    if (rb == null)
    {
        rb = gameObject.AddComponent<Rigidbody>();
    }
    
    // Configure Rigidbody for Y-axis only movement
    rb.isKinematic = false;
    rb.useGravity = false;
    rb.freezeRotation = true;
    rb.linearDamping = 10f; // High drag to prevent drifting
    rb.angularDamping = 10f; // High angular drag to prevent rotation
    
    // Freeze X and Z position, allow Y movement, freeze all rotations
    rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | 
                    RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezeRotationZ;

    SetValue(startValue);

    // Find HandGrabInteractable component on this object
    handGrabInteractable = GetComponent<HandGrabInteractable>();
    if (handGrabInteractable != null)
    {
        // Subscribe to grab events
        handGrabInteractable.WhenSelectingInteractorViewAdded += OnGrabbed;
        handGrabInteractable.WhenSelectingInteractorViewRemoved += OnReleased;
    }

    if (transform.parent != null)
    {
        parentHandGrab = transform.parent.GetComponentInChildren<HandGrabInteractable>();
    }

    // Auto-find GoogleMapsLoader if not assigned
    if (googleMapsLoader == null)
    {
        googleMapsLoader = FindObjectOfType<GoogleMapsLoader>();
    }
}

    
    void Update()
    {
        // Always constrain movement, regardless of grab state
        ConstrainMovement();
        
        // Aktualisiere den Wert basierend auf der aktuellen Position
        UpdateValueFromPosition();
    }
    
    /// <summary>
    /// Beschränkt die Bewegung nur auf die Y-Achse
    /// </summary>
    private void ConstrainMovement()
    {
        Vector3 currentPos = transform.localPosition;
        
        // X und Z auf ursprüngliche Position zurücksetzen
        currentPos.x = lastValidPosition.x;
        currentPos.z = lastValidPosition.z;
        
        // Y-Position auf erlaubten Bereich begrenzen
        currentPos.y = Mathf.Clamp(currentPos.y, minYPosition, maxYPosition);
        
        transform.localPosition = currentPos;
    }
    
    /// <summary>
    /// Aktualisiert den aktuellen Wert basierend auf der Y-Position
    /// </summary>
    private void UpdateValueFromPosition()
    {
        float yPos = transform.localPosition.y;
        float t = Mathf.InverseLerp(minYPosition, maxYPosition, yPos);
        int newValue = Mathf.RoundToInt(t * 21);
        
        if (newValue != currentValue)
        {
            currentValue = Mathf.Clamp(newValue, 0, 21);
            
            // Update Google Maps zoom level
            if (googleMapsLoader != null)
            {
                googleMapsLoader.zoomLevel = currentValue;
                StartCoroutine(googleMapsLoader.LoadGoogleMapImage());
            }
            
            // Optional: Snapping zu exakten Positionen
            if (snapThreshold > 0 && !isBeingGrabbed)
            {
                SnapToValue(currentValue);
            }
        }
    }
    
    /// <summary>
    /// Setzt das Objekt auf eine bestimmte Position basierend auf einem Wert zwischen 0-21
    /// </summary>
    /// <param name="value">Wert zwischen 0 und 21</param>
    public void SetValue(int value)
    {
        // Wert auf gültigen Bereich begrenzen
        currentValue = Mathf.Clamp(value, 0, 21);
        
        // Y-Position basierend auf dem Wert berechnen
        float t = currentValue / 21f; // Normalisierung auf 0-1
        float yPosition = Mathf.Lerp(minYPosition, maxYPosition, t);
        
        // Position relativ zum Parent setzen (X und Z bleiben unverändert)
        Vector3 newLocalPosition = transform.localPosition;
        newLocalPosition.y = yPosition;
        transform.localPosition = newLocalPosition;
        
        lastValidPosition = newLocalPosition;
    }
    
    /// <summary>
    /// Gibt den aktuellen Wert zwischen 0-21 zurück
    /// </summary>
    public int GetCurrentValue()
    {
        return currentValue;
    }
    
    /// <summary>
    /// Gibt die aktuelle Y-Position zurück (lokal relativ zum Parent)
    /// </summary>
    public float GetCurrentYPosition()
    {
        return transform.localPosition.y;
    }
    
    /// <summary>
    /// Snappt das Objekt zu einem exakten Wert
    /// </summary>
    /// <param name="value">Zielwert zwischen 0-21</param>
    private void SnapToValue(int value)
    {
        value = Mathf.Clamp(value, 0, 21);
        float t = value / 21f;
        float targetY = Mathf.Lerp(minYPosition, maxYPosition, t);
        
        Vector3 snapPosition = transform.localPosition;
        snapPosition.y = targetY;
        transform.localPosition = snapPosition;
        
        lastValidPosition = snapPosition;
    }
    
    // Event handlers for Oculus Interaction system
    private void OnGrabbed(IInteractorView interactorView)
    {
        isBeingGrabbed = true;
        lastValidPosition = transform.localPosition;

        if (parentHandGrab != null)
        {
            parentHandGrab.enabled = false;
        }
    }

    private void OnReleased(IInteractorView interactorView)
    {
        isBeingGrabbed = false;

        // Immediately stop any movement and lock position
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            
            // Force position to stay exactly where it was released
            Vector3 currentPos = transform.localPosition;
            currentPos.y = Mathf.Clamp(currentPos.y, minYPosition, maxYPosition);
            transform.localPosition = currentPos;
            
            // Temporarily make kinematic to prevent any physics drift
            StartCoroutine(TemporaryKinematicLock());
        }

        if (parentHandGrab != null)
        {
            parentHandGrab.enabled = true;
        }

        if (snapThreshold > 0)
        {
            SnapToValue(currentValue);
        }
    }
    
    private System.Collections.IEnumerator TemporaryKinematicLock()
    {
        if (rb != null)
        {
            rb.isKinematic = true;
            yield return new WaitForSeconds(0.1f); // Brief lock period
            rb.isKinematic = false;
        }
    }

    // Legacy methods (keep for compatibility)
    public void OnGrab()
    {
        OnGrabbed(null);
    }

    public void OnRelease()
    {
        OnReleased(null);
    }

    void OnDestroy()
    {
        if (handGrabInteractable != null)
        {
            handGrabInteractable.WhenSelectingInteractorViewAdded -= OnGrabbed;
            handGrabInteractable.WhenSelectingInteractorViewRemoved -= OnReleased;
        }
    }


    
    /// <summary>
    /// Öffentliche Methoden für externe Steuerung
    /// </summary>
    public void MoveToTop()
    {
        SetValue(21);
    }
    
    public void MoveToBottom()
    {
        SetValue(0);
    }
    
    /// <summary>
    /// Für Debug-Zwecke - zeigt Informationen im Inspector
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // Berechne Weltpositionen für die Gizmos basierend auf lokalen Koordinaten
        Vector3 localBottomPos = new Vector3(transform.localPosition.x, minYPosition, transform.localPosition.z);
        Vector3 localTopPos = new Vector3(transform.localPosition.x, maxYPosition, transform.localPosition.z);
        
        // Konvertiere zu Weltkoordinaten für die Darstellung
        Vector3 worldBottomPos = transform.parent ? transform.parent.TransformPoint(localBottomPos) : localBottomPos;
        Vector3 worldTopPos = transform.parent ? transform.parent.TransformPoint(localTopPos) : localTopPos;
        
        // Zeichne den Bewegungsbereich als Linie
        Gizmos.color = Color.green;
        Gizmos.DrawLine(worldBottomPos, worldTopPos);
        
        // Markiere die Endpunkte
        Gizmos.DrawWireSphere(worldBottomPos, 0.2f);
        Gizmos.DrawWireSphere(worldTopPos, 0.2f);
        
        // Zeige aktuelle Position
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
}