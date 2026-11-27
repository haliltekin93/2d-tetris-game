using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private int score = 0;
    private int line;
    public int level = 1;

    public int levelinLineCount = 5;

    private int minLine = 1;
    private int maxLine = 4;

    public TextMeshProUGUI lineTxt;
    public TextMeshProUGUI levelTxt;
    public TextMeshProUGUI scoreTxt;

    public bool isLevelJump = false;

    private void Start()
    {
        Reset();
    }

    public void Reset()
    {
        level = 1;
        line = levelinLineCount * level;
        TextUpdate();
    }

    public void lineScore(int n)
    {
        isLevelJump = false;
        n = Mathf.Clamp(n, minLine, maxLine);

        switch (n)
        {
            case 1:
                score += 30 * level;
                break;
            case 2:
                score += 50 * level;
                break;
            case 3:
                score += 150 * level;
                break;
            case 4:
                score += 500 * level;
                break;
        }

        line -= n;

        if(line <= 0) 
        {
            LevelJump();
        }

        TextUpdate();
    }

    void TextUpdate() 
    {
        if(scoreTxt)
        {
            scoreTxt.text = addZero(score,5);
        }

        if (levelTxt)
        {
            levelTxt.text = level.ToString();
        }

        if (lineTxt)
        {
            lineTxt.text = line.ToString();
        }
    }

    string addZero(int score, int number) 
    {
        string scoreString=score.ToString();

        while(scoreString.Length < number) 
        {
            scoreString = "0" + scoreString;
        }

        return scoreString;
    }

    public void LevelJump() 
    {
        level++;
        line = levelinLineCount * level;
        isLevelJump = true;
    }
}
