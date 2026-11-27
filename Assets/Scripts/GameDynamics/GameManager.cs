using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem.Interactions;

public class GameManager : MonoBehaviour
{
    SpawnerManager spawner;
    BoardManager board;

    private ShapeManager activeShape;

    [Header("Sayaçlar")]
    [Range(0.02f, 1f)]
    [SerializeField] private float spawnTime = .5f; //Spawn Süresi
    private float spawnCounter; //Spawn Sayacý
    private float spawnDownLevelCounter;
    [Range(0.02f, 1f)]
    [SerializeField] private float leftrightPressButtonTime = 0.25f; //Tuþa Basýlma Süresi
    private float leftrightPressCounter; //Tuþ Sayacý

    [Range(0.02f, 1f)]
    [SerializeField] private float leftrightTurnTime = 0.25f; //Dönme Süresi
    private float leftrightTurnCounter; //Dönme Sayacý

    [Range(0.02f, 1f)]
    [SerializeField] private float downPressButtonTime = 0.25f; //Aþaðý Tuþa Basma Süresi
    private float downPressCounter; //Aþaðý Tuþa Basma Sayaç

    public bool gameOver = false;

    public bool isClockTurn = true;
    public IconManager rotateIcon;

    public GameObject gameOverPanel;

    private ScoreManager scoreManager;
    private FollowShapeManager followShape;

    private ShapeManager handlerShape; //Eldeki Þekil

    public Image handlerShapeImg;

    bool handlerShapeisChange = true;

    bool isMove = true; //Hareket etsin mi?

    public ParticleManager[] levelUPEffects = new ParticleManager[5];
    public ParticleManager[] gameOverEffects = new ParticleManager[5];

    enum Direction {none,left,right,up,down}

    Direction DragWay = Direction.none; //Sürükleme yönü
    Direction DragEndTurn = Direction.none; //Sürükleme bitiþ yönü

    float nextTouchTime; //Sonraki dokunma zamaný
    float nextDragTime; //Sonraki sürükleme zamaný

    [Range(0.05f, 1f)] public float minTouchTime = 0.15f;
    [Range(0.05f, 1f)] public float minDragTime = 0.3f;

    bool isTouch = false;

    private void Awake()
    {
        board = GameObject.FindObjectOfType<BoardManager>();
        spawner = GameObject.FindObjectOfType<SpawnerManager>();
        scoreManager = GameObject.FindObjectOfType<ScoreManager>();
        followShape = GameObject.FindObjectOfType<FollowShapeManager>();
    }

    private void OnEnable()
    {
        TouchManager.DragEvent += OnDrag;
        TouchManager.SwipeEvent += DragEnd;
        TouchManager.TapEvent += Tap;
    }

    private void OnDisable()
    {
        TouchManager.DragEvent -= OnDrag;
        TouchManager.SwipeEvent -= DragEnd;
        TouchManager.TapEvent -= Tap;
    }

    private void Start()
    {
        GameStart();
    }

    public void GameStart()
    {

        if (spawner) 
        {
            spawner.allNull();

            if(activeShape == null) 
            {
                activeShape = spawner.CreateShape();
                activeShape.transform.position = VectortoInt(activeShape.transform.position);
            }

            if (activeShape) 
            {
                activeShape.transform.localScale = Vector3.zero;
                isMove = false;
                activeShape.transform.DOScale(1,.5f).SetEase(Ease.OutBack).OnComplete(()=>isMove=true);

            }

            if(handlerShape == null) 
            {
                handlerShape = spawner.CreateHandlerShape();

                if(handlerShape.name == activeShape.name) 
                {
                    Destroy(handlerShape.gameObject);
                    handlerShape = spawner.CreateHandlerShape();

                    handlerShapeImg.sprite = handlerShape.shapeShape;
                    handlerShape.gameObject.SetActive(false);
                }
                else 
                {
                    handlerShapeImg.sprite = handlerShape.shapeShape;
                    handlerShape.gameObject.SetActive(false);
                }
            }
        }

        if (gameOverPanel) 
        {
            gameOverPanel.SetActive(false);
        }

        spawnDownLevelCounter = spawnTime;
    }

    private void Update()
    {
        if(!board || !spawner || !activeShape || gameOver || !scoreManager || !isMove) 
        {
            return;
        }

        InputControl();

    }

    private void LateUpdate()
    {
        if (!board || !spawner || !activeShape || gameOver || !scoreManager || !followShape || !isMove)
        {
            return;
        }

        if (followShape) 
        {
            followShape.CreateFollowShape(activeShape, board);
        }
    }

    void InputControl() //Giriþ Kontrol 
    {
        if ((Input.GetKey("right") && Time.time > leftrightPressCounter) || Input.GetKeyDown("right"))
        {
            OnRightMove();
        }
        else if ((Input.GetKey("left") && Time.time > leftrightPressCounter) || Input.GetKeyDown("left"))
        {
            OnLeftMove();
        }
        else if ((Input.GetKeyDown("up") && Time.time > leftrightTurnCounter))
        {
            OnRightTurn();
        }
        else if (((Input.GetKey("down") && Time.time > downPressCounter)) || Time.time > spawnCounter)
        {
            OnDownTurn();
        }
        else if ((DragEndTurn == Direction.right && Time.time > nextDragTime) || 
            (DragWay == Direction.right && Time.time > nextTouchTime))
        {
            OnRightMove();
            nextTouchTime = Time.time + minTouchTime;
            nextDragTime = Time.time + minDragTime;
            //DragWay = Direction.none;
            //DragEndTurn = Direction.none;
        }
        else if ((DragEndTurn == Direction.left && Time.time > nextDragTime) || 
            (DragWay == Direction.left && Time.time > nextTouchTime))
        {
            OnLeftMove();
            //DragWay = Direction.none;
            //DragEndTurn = Direction.none;
        }
        else if ((DragEndTurn == Direction.up && Time.time > nextDragTime) || (isTouch))
        {
            OnRightTurn();
            nextDragTime = Time.time + minDragTime;
            //DragEndTurn = Direction.none;
        }
        else if(DragWay == Direction.down && Time.time > nextTouchTime) 
        {
            OnDownTurn();
            //DragWay = Direction.none;
        }

        DragWay = Direction.none;
        DragEndTurn = Direction.none;
        isTouch = false;
    }

    private void OnRightMove() 
    {
        activeShape.RightMove(); //Saða Hareket
        leftrightPressCounter = Time.time + leftrightPressButtonTime;

        if (!board.CurrentPosition(activeShape))
        {
            SoundManager.instance.fxEffectPlay(1);
            activeShape.LeftMove(); //Sola Hareket
        }
        else
        {
            SoundManager.instance.fxEffectPlay(3);
        }
    }
    private void OnLeftMove()
    {
        activeShape.LeftMove(); //Sola Hareket
        leftrightPressCounter = Time.time + leftrightPressButtonTime;

        if (!board.CurrentPosition(activeShape))
        {
            SoundManager.instance.fxEffectPlay(1);
            activeShape.RightMove(); //Saða Hareket
        }
        else
        {
            SoundManager.instance.fxEffectPlay(3);
        }
    }
    private void OnRightTurn() 
    {
        activeShape.RightTurn(); //Sola Dönme
        leftrightTurnCounter = Time.time + leftrightTurnTime;

        if (!board.CurrentPosition(activeShape))
        {
            SoundManager.instance.fxEffectPlay(1);
            activeShape.LeftTurn(); //Sola Hareket
        }
        else
        {
            isClockTurn = !isClockTurn;

            if (rotateIcon)
            {
                rotateIcon.IconOnOff(isClockTurn);
            }

            SoundManager.instance.fxEffectPlay(3);
        }
    }
    private void OnDownTurn()
    {
        spawnCounter = Time.time + spawnDownLevelCounter;
        downPressCounter = Time.time + downPressButtonTime;

        if (activeShape)
        {
            activeShape.DownMove();

            if (!board.CurrentPosition(activeShape)) //Geçerli Pozisyonda mý?
            {
                if (board.OutSide(activeShape))
                {
                    activeShape.UpMove();
                    gameOver = true;
                    //SoundManager.instance.fxEffectPlay(6);

                    if (gameOverPanel)
                    {
                        StartCoroutine(gameOverRoutine());
                    }

                    SoundManager.instance.fxEffectPlay(6);
                }
                else
                {
                    Settled(); //Yerleþti
                }
            }
        }
    }

    private void Settled() //Yerleþti
    {
        if (activeShape) 
        {
            leftrightPressCounter = Time.time;
            leftrightTurnCounter = Time.time;
            downPressCounter = Time.time;

            activeShape.UpMove();

            activeShape.settleEffect();

            board.TakeShapeGrid(activeShape);
            SoundManager.instance.fxEffectPlay(5);

            handlerShapeisChange = true;

            if (spawner)
            {
                activeShape = spawner.CreateShape();

                if (activeShape)
                {
                    activeShape.transform.localScale = Vector3.zero;
                    isMove = false;
                    activeShape.transform.DOScale(1, .5f).SetEase(Ease.OutBack).OnComplete(() => isMove = true);
                }

                handlerShape = spawner.CreateHandlerShape();

                if (handlerShape.name == activeShape.name)
                {
                    Destroy(handlerShape.gameObject);
                    handlerShape = spawner.CreateHandlerShape();

                    handlerShapeImg.sprite = handlerShape.shapeShape;
                    handlerShape.gameObject.SetActive(false);
                }
                else
                {
                    handlerShapeImg.sprite = handlerShape.shapeShape;
                    handlerShape.gameObject.SetActive(false);
                }
            }

            if (followShape)
            {
                followShape.Reset();
            }

            StartCoroutine(board.AllLinesClear());

            if (board.okeyLine > 0)
            {
                //satýrlarý kontrol
                scoreManager.lineScore(board.okeyLine);

                if (scoreManager.isLevelJump)
                {
                    SoundManager.instance.fxEffectPlay(2);
                    spawnDownLevelCounter = spawnTime - Mathf.Clamp(((float)scoreManager.level - 1) * .1f, 0.05f, 1f);

                    StartCoroutine(levelUPRoutine());
                }
                else
                {
                    if (board.okeyLine > 1)
                    {
                        SoundManager.instance.vocalPlay();
                    }
                }

                SoundManager.instance.fxEffectPlay(4);
            }
        }
    }

    Vector2 VectortoInt(Vector2 vector) 
    {
        return new Vector2(Mathf.Round(vector.x), Mathf.Round(vector.y));
    }

    public void RotationIconWay() 
    {
        isClockTurn = !isClockTurn;

        activeShape.ClockisTurn(isClockTurn);

        if (!board.CurrentPosition(activeShape)) 
        {
            activeShape.ClockisTurn(!isClockTurn);
            SoundManager.instance.fxEffectPlay(1);
        }
        else 
        {
            if (rotateIcon) 
            {
                rotateIcon.IconOnOff(isClockTurn);
            }
            SoundManager.instance.fxEffectPlay(0);
        }
    }

    public void HandlerShapeChange() 
    {
        if (handlerShapeisChange) 
        {
            handlerShapeisChange = false;

            activeShape.gameObject.SetActive(false);
            handlerShape.gameObject.SetActive(true);

            handlerShape.transform.position = activeShape.transform.position;

            activeShape = handlerShape;

        }

        if (followShape) 
        {
            followShape.Reset();
        }
    }

    IEnumerator levelUPRoutine() 
    {
        yield return new WaitForSeconds(.2f);

        int counter = 0;

        while (counter < levelUPEffects.Length) 
        {
            levelUPEffects[counter].PlayEffect();
            yield return new WaitForSeconds(.1f);
            counter++;
        }
    }

    IEnumerator gameOverRoutine()
    {
        yield return new WaitForSeconds(.2f);

        int counter = 0;

        while (counter < gameOverEffects.Length)
        {
            gameOverEffects[counter].PlayEffect();
            yield return new WaitForSeconds(.1f);
            counter++;
        }

        yield return new WaitForSeconds(.1f);


        if (gameOverPanel)
        {
            gameOverPanel.transform.localScale = Vector3.zero;
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.DOScale(1, .5f).SetEase(Ease.OutBack);
        }
    }

    void OnDrag(Vector2 DragMove)
    {
        DragWay = TakeOnWay(DragMove);
    }

    void DragEnd(Vector2 DragMove)
    {
        DragEndTurn = TakeOnWay(DragMove);
    }

    void Tap(Vector2 DragDiag) 
    {
        isTouch = true;
    }

    Direction TakeOnWay(Vector2 DragMove) 
    {
        Direction DragWay = Direction.none;

        if (Mathf.Abs(DragMove.x) > Mathf.Abs(DragMove.y)) 
        {
            DragWay = (DragMove.x >= 0) ? Direction.right :Direction.left;
        }
        else
        {
            DragWay = (DragMove.y >= 0) ? Direction.up : Direction.down;
        }

        return DragWay;
    }

}
