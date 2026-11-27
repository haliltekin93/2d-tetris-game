using System.Collections;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private Transform tilePrefabs;

    public int height = 22;
    public int width = 10;

    private Transform[,] grid; //Izgara dizisi

    public int okeyLine = 0; //Tamamlanan satýr

    public ParticleManager[] lineEffects = new ParticleManager[4]; //Satýr efekti

    private void Awake()
    {
        grid = new Transform[width, height];
    }

    private void Start()
    {
        CreateEmptySquire();
    }

    bool BoardInside(int x, int y) //Boardýn içinde mi? 
    {
        return (x >= 0 && x < width && y >= 0);
    }

    bool SquareisFull(int x, int y, ShapeManager shape) 
    {
        return (grid[x,y] != null && grid[x,y].parent != shape.transform);
    }

    public bool CurrentPosition(ShapeManager shape) //Geçerli Pozisyonda mý?
    {
        foreach(Transform child in shape.transform) 
        {
            Vector2 pos = VectortoInt(child.position);

            if (!BoardInside((int)pos.x, (int)pos.y)) 
            {
                return false;
            }

            if(pos.y < height)
            {
                if (SquareisFull((int)pos.x, (int)pos.y, shape))
                {
                    return false;
                }
            }
        }

        return true;
    }

    void CreateEmptySquire() //Boþ Kareleri Oluþtur.
    {
        if (tilePrefabs != null) 
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Transform tile = Instantiate(tilePrefabs, new Vector3(x, y, 0), Quaternion.identity);
                    tile.name = "x " + x.ToString() + " ," + " y" + y.ToString();
                    tile.parent = this.transform;
                }
            }
        }
        else 
        {
            print("Tile Prefabs eklenmedi!");
        }
    }

    public void TakeShapeGrid(ShapeManager shape) //Þekilleri Izgara içerisine alýyoruz.
    {
        if(shape == null) 
        {
            return;
        }

        foreach(Transform child in shape.transform) 
        {
            Vector2 pos = VectortoInt(child.position);
            grid[(int)pos.x, (int)pos.y] = child;
        }
    }

    bool LineisDone(int y) //Satýrlar tamamlandý mý?
    {
        for(int x = 0; x < width; ++x) 
        {
            if (grid[x,y] == null) 
            {
                return false;
            }
        }

        return true;
    }

    void LineClear(int y) //Satýr Temizleme Fonksiyonu
    {
        for(int x = 0; x < width; ++x) 
        {
            if (grid[x,y] != null) 
            {
                Destroy(grid[x,y].gameObject);
            }

            grid[x,y] = null;
        }
    }

    void OneLineDown(int y) //Bir Satýrý Aþaðý Ýndirme Fonksiyonu
    {
        for (int x = 0; x < width; ++x)
        {
            if (grid[x, y] != null)
            {
                grid[x, y - 1] = grid[x, y];
                grid[x, y] = null;
                grid[x, y - 1].position += Vector3.down;
            }
        }
    }

    void AllLinesDown(int startY) 
    {
        for(int i = startY; i < height; ++i) 
        {
            OneLineDown(i);
        }
    }

    public IEnumerator AllLinesClear() 
    {
        okeyLine = 0;

        for (int y = 0; y < height; y++)
        {
            if (LineisDone(y)) 
            {
                PlayLineEffect(okeyLine, y);
                okeyLine++;
            }
        }

        yield return new WaitForSeconds(.5f);

        for (int y = 0; y < height; y++)
        {
            if (LineisDone(y)) 
            {
                LineClear(y);
                AllLinesDown(y + 1);
                yield return new WaitForSeconds(.2f);
                y--;
            }
        }
    }

    public bool OutSide(ShapeManager shape) //Dýþarý Taþtý mý? 
    {
        foreach (Transform child in shape.transform)
        {
            if(child.transform.position.y >= height - 1) 
            {
                return true;
            } 
        }

        return false;
    }

    Vector2 VectortoInt(Vector2 vector)
    {
        return new Vector2(Mathf.Round(vector.x), Mathf.Round(vector.y));
    }

    public void PlayLineEffect(int countLine,int y) 
    {
        //if (lineEffect) 
        //{
        //    lineEffect.transform.position = new Vector3(0, y, 0);
        //    lineEffect.PlayEffect();
        //}

        if (lineEffects[countLine]) 
        {
            lineEffects[countLine].transform.position = new Vector3(0, y, 0);
            lineEffects[countLine].PlayEffect();
        }
    }
}
