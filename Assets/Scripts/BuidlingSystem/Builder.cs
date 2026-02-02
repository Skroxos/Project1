using System.Collections.Generic;
using UnityEngine;

public class Builder : MonoBehaviour
{
    // switch to SO Confing
    private WorldGrid _worldGrid;
    [SerializeField] private LayerMask groundLayerMask;
    [SerializeField] private BuildPieceSO[] availableBuildPieces;
    [SerializeField] private LayerMask buildableLayerMask;
    [SerializeField] private float gridSnapThreshold;
    [SerializeField] private Camera cam;
    [SerializeField] private InputReader inputReader;
    
    private bool _isBuildingMode;
    private GameObject _ghostObject;
    private Quaternion _rotation = Quaternion.identity;

    private BuildPieceSO _selectedBuildPiece;
    private List<SocketCompatibility> _cachedGhostSockets;
    private List<SocketCompatibility> _cachedTargetSockets;
    private Renderer[] _cachedGhostRenderers;
    private Bounds _cachedGhostBounds;
    private Collider _lastHitCollider;
    private SocketCompatibility _currentSocket;
    private bool _isSnappedToSocket;

    [SerializeField] private int width = 1;
    [SerializeField] private int height = 1;
    [SerializeField] private float cellSize = 1f;
    private const int ROTATION_STEP = 90;

    private void Start()
    {
        inputReader.EnterBuildingModeEvent += EnterBuildingMode;
        inputReader.ExitBuildingModeEvent += ExitBuildingMode;
        inputReader.SelectBuildPieceEvent += SelectBuildPiece;
        inputReader.BuildEvent += BuildBuildPieceAt;
        Vector3 originPosition = new Vector3(width * cellSize / 2 * -1, 0, height * cellSize / 2 * -1);
        Cursor.lockState = CursorLockMode.Locked;
        _worldGrid = new WorldGrid(width, height, cellSize, originPosition);

        _selectedBuildPiece = availableBuildPieces[0];
    }

   
    private void SelectBuildPiece(int obj)
    {
        if (obj >= 0 && obj < availableBuildPieces.Length)
        {
            _selectedBuildPiece = availableBuildPieces[obj];
            if (_isBuildingMode)
            {
                if (_ghostObject != null)
                {
                    _ghostObject.SetActive(false);
                    _ghostObject = null;
                }
                _ghostObject = ObjectPooler.Instance.GetPooledObject(_selectedBuildPiece.piecePrefab);
                _ghostObject.SetActive(true);
                UpdateGhostObjectCacheRenderers();
                GetGhostObjectSockets();
                _ghostObject.gameObject.GetComponentInChildren<Collider>().enabled = false;
            }
        }
        
    }

    private void ExitBuildingMode()
    {
        ExitBuildMode();
    }

    private void EnterBuildingMode()
    {
        EnterBuildMode();
    }

    private void BuildBuildPieceAt()
    {
        Build();
    }


    private void Update()
    {
        if (_isBuildingMode)
        {
            Vector3 mouseWorldPosition = GetMouseWorldPosition();
            GhostObjectSnapToGrid(mouseWorldPosition);
            RotateGhostObject();
            CheckForSocketConnections();
        }

    }

    private void Build()
    {
        if (CanBuild())
        {
            BuildBuildPieceAt(_ghostObject.transform.position);
        }
    }

    private Vector3 GetMouseWorldPosition()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hitInfo))
        {
            return hitInfo.point;
        }

        return Vector3.zero;
    }

   

    private void OnDrawGizmos()
    {
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(ray.origin, ray.direction * 100f);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(GetMouseWorldPosition(), 0.5f);

        if (_ghostObject != null)
        {
            Vector3 boxCenter = GetCenterOfGhostObject();
            Quaternion boxRotation = _ghostObject.transform.rotation;
  
            Vector3 drawSize = _ghostObject.transform.localScale * 0.9f;
            
            bool canBuild = CanBuild();
            Gizmos.color = canBuild ? Color.green : Color.red;
            
            Matrix4x4 oldMatrix = Gizmos.matrix;
            Gizmos.matrix = Matrix4x4.TRS(boxCenter, boxRotation, Vector3.one);
            
            Gizmos.DrawWireCube(Vector3.zero, drawSize);
            
            Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.25f);
            Gizmos.DrawCube(Vector3.zero, drawSize);
            
            Gizmos.matrix = oldMatrix;
        }
    }



    private void EnterBuildMode()
    {
            _isBuildingMode = true;
            _ghostObject = ObjectPooler.Instance.GetPooledObject(_selectedBuildPiece.piecePrefab);
            _ghostObject.SetActive(true);
            UpdateGhostObjectCacheRenderers();
            GetGhostObjectSockets(); 
            _ghostObject.gameObject.GetComponentInChildren<Collider>().enabled = false;
    }

    private void ExitBuildMode()
    {
        _isBuildingMode = false;
        if (_ghostObject != null)
        {
            _ghostObject.SetActive(false);
            _ghostObject = null;
        }
    }

    private void RotateGhostObject()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            _rotation *= Quaternion.Euler(0, ROTATION_STEP, 0);
        }
    }

   

    // put in an interface later 

    private void CheckForSocketConnections()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, buildableLayerMask))
        {
            if (hitInfo.collider != _lastHitCollider)
            {
                _lastHitCollider = hitInfo.collider;
                _cachedTargetSockets = hitInfo.collider.GetComponentInParent<BuildPiece>().mySockets;
            }

            foreach (SocketCompatibility sockets in _cachedTargetSockets)
            {
                float distanceSquared = (sockets.transform.position - hitInfo.point).sqrMagnitude;
                float thresholdSquared = gridSnapThreshold * gridSnapThreshold;
                if (distanceSquared < thresholdSquared)
                {
                    _currentSocket = sockets;
                    foreach (var myGhostSocket in _cachedGhostSockets)
                    {
                        if (_currentSocket.IsCompatible(myGhostSocket))
                        {
                            _ghostObject.transform.position = sockets.transform.position - (myGhostSocket.transform.position - _ghostObject.transform.position);
                            _isSnappedToSocket = true;
                            return;
                        }
                    }
                }
                _isSnappedToSocket = false;
            }
        }
        else
        {
            _lastHitCollider = null;
        }
    }
 
   

    private void GetGhostObjectSockets()
    {
        _cachedGhostSockets = new List<SocketCompatibility>();
        SocketCompatibility[] sockets = _ghostObject.GetComponentsInChildren<SocketCompatibility>();
        foreach (var socket in sockets)
        {
            _cachedGhostSockets.Add(socket);
        }
    }
    
    
    
    private bool CanBuild()
    {
        if (_ghostObject == null) return false;
        Vector3 detectionBoxSize = _cachedGhostBounds.extents * 0.9f;
        return !Physics.CheckBox(GetCenterOfGhostObject(), detectionBoxSize, _ghostObject.transform.rotation, buildableLayerMask);
    }
    
    private Vector3 GetCenterOfGhostObject()
    {
        CalculateGhostObjectBounds();
        return _cachedGhostBounds.center;
    }
    
    private void UpdateGhostObjectCacheRenderers()
    {
        if (_ghostObject == null)
        {
            return;
        }
        _cachedGhostRenderers = _ghostObject.GetComponentsInChildren<Renderer>();
        CalculateGhostObjectBounds();
    }
    
    private void CalculateGhostObjectBounds()
    {
        if (_ghostObject == null)
        {
            return;
        }
        _cachedGhostBounds = new Bounds(_ghostObject.transform.position, Vector3.zero);
        foreach (Renderer renderer in _cachedGhostRenderers)
        {
            _cachedGhostBounds.Encapsulate(renderer.bounds);
        }
    }
    private void GhostObjectSnapToGrid(Vector3 mouseWorldPosition)
    {
        Vector3 snapPosition = _worldGrid.GetClosestEdgeWorldPosition(mouseWorldPosition);
        _ghostObject.transform.position = snapPosition;

        Quaternion basePrefabRotation = _selectedBuildPiece.piecePrefab.transform.rotation;
        _ghostObject.transform.rotation = _rotation * basePrefabRotation;
    }

    private void BuildBuildPieceAt(Vector3 worldPosition)
    {
        Vector3 finalPosition;
        Quaternion finalRotation;
        
        if (_isSnappedToSocket)
        {
            finalPosition = _ghostObject.transform.position;
            finalRotation = _ghostObject.transform.rotation;
        }
        else
        {
            finalPosition = _worldGrid.GetClosestEdgeWorldPosition(worldPosition);
            Quaternion basePrefabRotation = _selectedBuildPiece.piecePrefab.transform.rotation;
            finalRotation = _rotation * basePrefabRotation;
        }
        
        GameObject newBuilding = ObjectPooler.Instance.GetPooledObject(_selectedBuildPiece.piecePrefab);
        if (newBuilding != null)
        {
            newBuilding.transform.position = finalPosition;
            newBuilding.transform.rotation = finalRotation;
            newBuilding.SetActive(true);
        }
        _isSnappedToSocket = false;
    }

    
    
}