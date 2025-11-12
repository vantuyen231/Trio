using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ManagerGame : MonoBehaviour
{
    public static ManagerGame Instance;

    public int totalScore = 0; // Diem so hien tai
    public string playerName = "Player1"; // Ten nguoi choi hien tai
    public List<PlayerData> highScores = new List<PlayerData>(); // Danh sach cac "to giay" da luu

    private const string HighScoreKey = "HighScores";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadHighScores();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Ham nay de ban dat ten cho nguoi choi
    public void SetPlayerName(string name)
    {
        playerName = name;
    }

    // Ham nay de cong diem vao diem so hien tai
    public void AddScore(int amount)
    {
        totalScore += amount;
    }

    // Ham nay de luu ten va diem so hien tai vao danh sach
    public void SaveHighScore()
    {
        PlayerData newHighScore = new PlayerData(playerName, totalScore); // Tao "to giay" moi
        highScores.Add(newHighScore); // Them "to giay" vao danh sach
        // (Tuy chon) Sap xep danh sach theo diem so cao nhat truoc
        highScores = highScores.OrderByDescending(p => p.score).ToList();
        // (Tuy chon) Chi giu lai mot so luong nhat dinh (vi du 10)
        if (highScores.Count > 10)
        {
            highScores.RemoveRange(10, highScores.Count - 10);
        }
        // (Ban se can them code o day de thuc su luu danh sach nay vao o cung neu muon giu no sau khi tat game)
        SaveHighScores();
    }

    // Ham nay de lay danh sach tat ca cac "to giay" da luu
    public List<PlayerData> GetHighScores()
    {
        return highScores;
    }

    // Ham nay de dat lai diem so va ten (khi choi van moi)
    public void ResetScore()
    {
        totalScore = 0;
    }
    // Ham de luu danh sach highScores vao PlayerPrefs
    private void SaveHighScores()
    {
        // Xoa du lieu cu truoc khi luu
        PlayerPrefs.DeleteKey(HighScoreKey);

        // Luu so luong diem so
        PlayerPrefs.SetInt(HighScoreKey + "Count", highScores.Count);

        // Luu tung diem so
        for (int i = 0; i < highScores.Count; i++)
        {
            PlayerPrefs.SetString(HighScoreKey + "Name_" + i, highScores[i].name);
            PlayerPrefs.SetInt(HighScoreKey + "Score_" + i, highScores[i].score);
        }

        PlayerPrefs.Save(); // Luu thay doi xuong o cung
        Debug.Log("Da luu High Scores");
    }

    // Ham de tai danh sach highScores tu PlayerPrefs
    private void LoadHighScores()
    {
        highScores.Clear(); // Xoa danh sach hien tai truoc khi tai

        int count = PlayerPrefs.GetInt(HighScoreKey + "Count", 0);

        for (int i = 0; i < count; i++)
        {
            string name = PlayerPrefs.GetString(HighScoreKey + "Name_" + i, "");
            int score = PlayerPrefs.GetInt(HighScoreKey + "Score_" + i, 0);
            highScores.Add(new PlayerData(name, score));
        }

        // Sap xep lai sau khi tai (de phong truong hop du lieu cu khong duoc sap xep)
        highScores = highScores.OrderByDescending(p => p.score).ToList();
        Debug.Log("Da tai High Scores. So luong: " + highScores.Count);
    }
}