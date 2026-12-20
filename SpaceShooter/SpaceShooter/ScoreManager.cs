using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceShooter
{
    public class ScoreEntry
    {
        public string difficulty;
        public int score;
        public string date;
    }

    public static class ScoreManager
    {
        private static string filepath = Path.Combine(Application.StartupPath, "scores.txt");

        public static void savescore(string difficulty, int score)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string line = $"{difficulty},{score},{date}";
            File.AppendAllText(filepath, line + Environment.NewLine);
        }

        public static List<ScoreEntry> LoadScores()
        {
            List<ScoreEntry> scoreslist = new List<ScoreEntry>();
            if (!File.Exists(filepath))
            {
                return scoreslist;
            }

            string[] lines = File.ReadAllLines(filepath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length == 3)
                {
                    ScoreEntry entry = new ScoreEntry
                    {
                        difficulty = parts[0],
                        score = int.Parse(parts[1]),
                        date = parts[2]
                    };
                    scoreslist.Add(entry);
                }
            }

            scoreslist.Sort((a, b) => b.score.CompareTo(a.score));
            return scoreslist;
        }

        public static int GetHighestScore(string difficulty)
        {
            List<ScoreEntry> scoreslist = LoadScores();
            foreach (ScoreEntry entry in scoreslist)
            {
                if (entry.difficulty == difficulty)
                {
                    return entry.score;
                }
            }
            return 0;
        }
    }
}
