using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class ControllerNavigationHelper : MonoBehaviour
{
    private static ControllerNavigationHelper _instance;
    public static ControllerNavigationHelper Instance => _instance;

    [Header("Navigation Settings")]
    [Tooltip("Whether to enable navigation wrapping (loop from last to first)")]
    public bool wrapNavigation = true;
    
    [Tooltip("Delay in seconds before allowing repeat navigation")]
    public float repeatDelay = 0.2f;
    
    [Tooltip("Axis threshold for detecting directional input")]
    public float axisThreshold = 0.5f;
    
    [Tooltip("Priority weighting for vertical vs horizontal navigation (0 = horizontal only, 1 = vertical only)")]
    [Range(0f, 1f)]
    public float verticalPriority = 0.5f;

    private EventSystem _eventSystem;
    private Selectable _currentSelected;
    private float _horizontalAxis;
    private float _verticalAxis;
    private float _lastInputTime;
    private readonly Dictionary<Selectable, NavigationData> _navigationCache = new Dictionary<Selectable, NavigationData>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        Initialize();
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
        _navigationCache.Clear();
    }

    private void Initialize()
    {
        _eventSystem = EventSystem.current;
        if (_eventSystem == null)
        {
            // Create EventSystem if none exists
            GameObject eventSystemObj = new GameObject("EventSystem");
            _eventSystem = eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<StandaloneInputModule>();
        }
    }

    private void Update()
    {
        HandleControllerInput();
    }

    /// <summary>
    /// Sets up controller navigation for all selectable UI elements in the scene
    /// </summary>
    public void SetupControllerNavigation()
    {
        _navigationCache.Clear();
        
        var selectables = FindObjectsByType<Selectable>(FindObjectsInactive.Include);
        foreach (var selectable in selectables)
        {
            if (selectable.IsActive() && selectable.IsInteractable())
            {
                CacheNavigationData(selectable);
            }
        }
    }

    /// <summary>
    /// Gets the next selectable element based on controller input
    /// </summary>
    /// <param name="horizontal">Horizontal axis input (-1 to 1)</param>
    /// <param name="vertical">Vertical axis input (-1 to 1)</param>
    /// <returns>Next selectable element or null if no valid navigation</returns>
    public Selectable GetNextSelectable(float horizontal, float vertical)
    {
        if (_eventSystem == null) return null;
        
        _currentSelected = _eventSystem.currentSelectedGameObject?.GetComponent<Selectable>();
        if (_currentSelected == null)
        {
            // Find first available selectable
var selectables = FindObjectsByType<Selectable>(FindObjectsInactive.Include);
            _currentSelected = selectables.FirstOrDefault(s => s.IsActive() && s.IsInteractable());
            if (_currentSelected == null) return null;
            
            _eventSystem.SetSelectedGameObject(_currentSelected.gameObject);
            return _currentSelected;
        }

        // Check if enough time has passed for repeat input
        if (Time.unscaledTime - _lastInputTime < repeatDelay)
        {
            return _currentSelected;
        }

        // Determine primary direction
        bool horizontalInput = Mathf.Abs(horizontal) > axisThreshold;
        bool verticalInput = Mathf.Abs(vertical) > axisThreshold;
        
        if (!horizontalInput && !verticalInput)
        {
            return _currentSelected;
        }

        // Calculate weighted direction
        float weightH = horizontalInput ? Mathf.Abs(horizontal) * (1f - verticalPriority) : 0f;
        float weightV = verticalInput ? Mathf.Abs(vertical) * verticalPriority : 0f;
        
        bool preferHorizontal = weightH >= weightV;
        
        Selectable next = null;
        
        if (preferHorizontal && horizontalInput)
        {
            next = FindNextSelectable(_currentSelected, horizontal > 0 ? Axis.Horizontal : Axis.Horizontal, true);
        }
        else if (!preferHorizontal && verticalInput)
        {
            next = FindNextSelectable(_currentSelected, vertical > 0 ? Axis.Vertical : Axis.Vertical, true);
        }
        else
        {
            // Try primary direction first
            if (preferHorizontal && horizontalInput)
            {
                next = FindNextSelectable(_currentSelected, horizontal > 0 ? Axis.Horizontal : Axis.Horizontal, true);
            }
            else if (!preferHorizontal && verticalInput)
            {
                next = FindNextSelectable(_currentSelected, vertical > 0 ? Axis.Vertical : Axis.Vertical, true);
            }
            
            // If no element found in primary direction, try secondary
            if (next == null)
            {
                bool triedHorizontal = preferHorizontal && horizontalInput;
                bool triedVertical = !preferHorizontal && verticalInput;
                
                if (triedHorizontal && verticalInput)
                {
                    next = FindNextSelectable(_currentSelected, vertical > 0 ? Axis.Vertical : Axis.Vertical, true);
                }
                else if (triedVertical && horizontalInput)
                {
                    next = FindNextSelectable(_currentSelected, horizontal > 0 ? Axis.Horizontal : Axis.Horizontal, true);
                }
            }
        }

        if (next != null)
        {
            _lastInputTime = Time.unscaledTime;
            _eventSystem.SetSelectedGameObject(next.gameObject);
            return next;
        }

        return _currentSelected;
    }

    /// <summary>
    /// Handles controller input for UI navigation
    /// </summary>
    public void HandleControllerInput()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        GetNextSelectable(horizontal, vertical);
    }

    private Selectable FindNextSelectable(Selectable current, Axis primaryAxis, bool findNext)
    {
        if (!_navigationCache.TryGetValue(current, out var currentData))
        {
            CacheNavigationData(current);
            if (!_navigationCache.TryGetValue(current, out currentData))
            {
                return null;
            }
        }

        List<Selectable> candidates = new List<Selectable>();
        
        if (primaryAxis == Axis.Horizontal)
        {
            if (findNext)
            {
                candidates.AddRange(currentData.Right);
                if (wrapNavigation && candidates.Count == 0)
                {
                    candidates.AddRange(currentData.Left);
                }
            }
            else
            {
                candidates.AddRange(currentData.Left);
                if (wrapNavigation && candidates.Count == 0)
                {
                    candidates.AddRange(currentData.Right);
                }
            }
        }
        else // Vertical
        {
            if (findNext)
            {
                candidates.AddRange(currentData.Up);
                if (wrapNavigation && candidates.Count == 0)
                {
                    candidates.AddRange(currentData.Down);
                }
            }
            else
            {
                candidates.AddRange(currentData.Down);
                if (wrapNavigation && candidates.Count == 0)
                {
                    candidates.AddRange(currentData.Up);
                }
            }
        }

        // Filter out inactive or non-interactable elements
        candidates = candidates.Where(c => c.IsActive() && c.IsInteractable()).ToList();
        
        if (candidates.Count == 0) return null;
        
        // Return the closest candidate based on distance
        return FindClosestSelectable(current.transform.position, candidates);
    }

    private void CacheNavigationData(Selectable selectable)
    {
        if (_navigationCache.ContainsKey(selectable)) return;
        
        var navigation = selectable.navigation;
        var data = new NavigationData();
        
        switch (navigation.mode)
        {
            case Navigation.Mode.Automatic:
                // For automatic mode, we'll calculate based on spatial layout
                data = CalculateAutomaticNavigation(selectable);
                break;
            case Navigation.Mode.Explicit:
                if (navigation.selectOnLeft != null) data.Left.Add(navigation.selectOnLeft);
                if (navigation.selectOnRight != null) data.Right.Add(navigation.selectOnRight);
                if (navigation.selectOnUp != null) data.Up.Add(navigation.selectOnUp);
                if (navigation.selectOnDown != null) data.Down.Add(navigation.selectOnDown);
                break;
        }
        
        _navigationCache[selectable] = data;
    }

    private NavigationData CalculateAutomaticNavigation(Selectable selectable)
    {
        var data = new NavigationData();
var selectables = FindObjectsByType<Selectable>(FindObjectsInactive.Include);
			var currentPos = selectable.transform.position;
        
        foreach (var other in selectables)
        {
            if (!other.IsActive() || !other.IsInteractable() || other == selectable) continue;
            
            var otherPos = other.transform.position;
            float angle = Mathf.Atan2(otherPos.y - currentPos.y, otherPos.x - currentPos.x) * Mathf.Rad2Deg;
            
            // Normalize angle to 0-360
            if (angle < 0) angle += 360f;
            
            // Categorize into quadrants
            if (angle >= 315 || angle < 45) // Right
            {
                data.Right.Add(other);
            }
            else if (angle >= 45 && angle < 135) // Up
            {
                data.Up.Add(other);
            }
            else if (angle >= 135 && angle < 225) // Left
            {
                data.Left.Add(other);
            }
            else // Down (225 to 315)
            {
                data.Down.Add(other);
            }
        }
        
        // Sort each list by distance
        data.Left = data.Left.OrderBy(s => Vector3.Distance(s.transform.position, currentPos)).ToList();
        data.Right = data.Right.OrderBy(s => Vector3.Distance(s.transform.position, currentPos)).ToList();
        data.Up = data.Up.OrderBy(s => Vector3.Distance(s.transform.position, currentPos)).ToList();
        data.Down = data.Down.OrderBy(s => Vector3.Distance(s.transform.position, currentPos)).ToList();
        
        return data;
    }

    private Selectable GetSelectableIfValid(Selectable selectable)
    {
        if (selectable == null) return null;
        return selectable.IsActive() && selectable.IsInteractable() ? selectable : null;
    }

    private Selectable FindClosestSelectable(Vector3 position, List<Selectable> candidates)
    {
        if (candidates.Count == 0) return null;
        
        return candidates.OrderBy(c => Vector3.Distance(c.transform.position, position)).FirstOrDefault();
    }

    private enum Axis { Horizontal, Vertical }
    
    private class NavigationData
    {
        public List<Selectable> Left = new List<Selectable>();
        public List<Selectable> Right = new List<Selectable>();
        public List<Selectable> Up = new List<Selectable>();
        public List<Selectable> Down = new List<Selectable>();
    }
}