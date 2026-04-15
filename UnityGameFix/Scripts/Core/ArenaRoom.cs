using UnityEngine;

namespace SciFiRogueLite.Core
{
    public class ArenaRoom : MonoBehaviour
    {
        [SerializeField] private Vector2 roomSize = new Vector2(30f, 20f);
        [SerializeField] private Color floorColor = new Color(0.2f, 0.2f, 0.25f);
        [SerializeField] private Color wallColor = new Color(0.15f, 0.15f, 0.18f);
        [SerializeField] private float wallThickness = 1f;
        
        private GameObject floor;
        private GameObject[] walls = new GameObject[4];
        
        public Vector2 RoomSize => roomSize;
        
        private void Awake()
        {
            CreateVisuals();
        }
        
        private void CreateVisuals()
        {
            CreateFloor();
            CreateWalls();
            CreateCameraBounds();
        }
        
        private void CreateFloor()
        {
            floor = new GameObject("Floor");
            floor.transform.parent = transform;
            floor.transform.localPosition = Vector3.zero;
            floor.transform.localScale = new Vector3(roomSize.x, roomSize.y, 1f);
            
            var sr = floor.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSolidSprite();
            sr.color = floorColor;
            sr.sortingOrder = -100;
        }
        
        private void CreateWalls()
        {
            Vector2[] wallSizes = new Vector2[]
            {
                new Vector2(roomSize.x + wallThickness * 2, wallThickness),
                new Vector2(roomSize.x + wallThickness * 2, wallThickness),
                new Vector2(wallThickness, roomSize.y),
                new Vector2(wallThickness, roomSize.y)
            };
            
            Vector2[] wallPositions = new Vector2[]
            {
                new Vector2(0, roomSize.y / 2 + wallThickness / 2),
                new Vector2(0, -roomSize.y / 2 - wallThickness / 2),
                new Vector2(roomSize.x / 2 + wallThickness / 2, 0),
                new Vector2(-roomSize.x / 2 - wallThickness / 2, 0)
            };
            
            string[] wallNames = { "Wall_Top", "Wall_Bottom", "Wall_Right", "Wall_Left" };
            
            for (int i = 0; i < 4; i++)
            {
                walls[i] = new GameObject(wallNames[i]);
                walls[i].transform.parent = transform;
                walls[i].transform.localPosition = wallPositions[i];
                walls[i].transform.localScale = wallSizes[i];
                
                var sr = walls[i].AddComponent<SpriteRenderer>();
                sr.sprite = CreateSolidSprite();
                sr.color = wallColor;
                sr.sortingOrder = -99;
                
                var col = walls[i].AddComponent<BoxCollider2D>();
            }
        }
        
        private void CreateCameraBounds()
        {
            var gameCam = Camera.main?.GetComponent<GameCamera>();
            if (gameCam != null)
            {
                gameCam.SetBounds(
                    new Vector2(-roomSize.x / 2, -roomSize.y / 2),
                    new Vector2(roomSize.x / 2, roomSize.y / 2)
                );
            }
        }
        
        private Sprite CreateSolidSprite()
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }
        
        public Vector2 GetRandomSpawnPosition(float margin = 2f)
        {
            float x = Random.Range(-roomSize.x / 2 + margin, roomSize.x / 2 - margin);
            float y = Random.Range(-roomSize.y / 2 + margin, roomSize.y / 2 - margin);
            return new Vector2(x, y);
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(transform.position, new Vector3(roomSize.x, roomSize.y, 0.1f));
        }
    }
}
