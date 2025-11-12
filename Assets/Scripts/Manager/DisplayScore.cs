using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class DisplayScore : MonoBehaviour
{
    [SerializeField] protected TextMeshProUGUI highScoreText; 
    private void OnEnable()
    {
        // Kiem tra xem "nguoi quan ly" co ton tai khong
        if (ManagerGame.Instance != null)
        {
            // Lay danh sach cac "to giay" da luu tu "nguoi quan ly"
            List<PlayerData> scores = ManagerGame.Instance.GetHighScores();
            // Hien thi danh sach nay len man hinh
            DisplayHighScores(scores);
        }
        else
        {
            Debug.LogError("Khong tim thay nguoi quan ly tro choi!");
            highScoreText.text = "Loi: Khong co du lieu diem so.";
        }
    }

    // Ham nay nhan danh sach cac "to giay" va hien thi chung
    private void DisplayHighScores(List<PlayerData> highScores)
    {
        if (highScores != null)
        {
            Debug.Log("So luong diem so trong danh sach: " + highScores.Count);
            foreach (var data in highScores)
            {
                Debug.Log($"Da luu - Ten: {data.name}, Diem: {data.score}");
            }
            if (highScores != null && highScoreText != null && highScores.Count > 0)
            {
                string displayText = "Diem So Cao:\n";
                for (int i = 0; i < highScores.Count; i++)
                {
                    displayText += $"{i + 1}. {highScores[i].name}: {highScores[i].score}\n";
                }
                highScoreText.text = displayText;
            }
            else if (highScoreText != null)
            {
                highScoreText.text = "Chua co diem so nao duoc luu.";
            }
        }


    }
}