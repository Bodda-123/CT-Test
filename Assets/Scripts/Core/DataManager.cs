using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace CTScanner.Core
{
    [System.Serializable]
    public class PatientRecord
    {
        public string id;
        public string name;
        public string age;
        public string gender;
        public List<ScanRecord> scanHistory = new List<ScanRecord>();
    }

    [System.Serializable]
    public class ScanRecord
    {
        public string scanId;
        public string date;
        public string protocol; 
        public int sliceCount;
        public float scanDuration; // Added KPI
    }

    [System.Serializable]
    public class AppData
    {
        public List<PatientRecord> patients = new List<PatientRecord>();
        public List<string> sessionLogs = new List<string>(); // Simple log
    }

    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance { get; private set; }
        
        private string savePath;
        public AppData CurrentData { get; private set; }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            savePath = Path.Combine(Application.persistentDataPath, "ct_simulator_data.json");
            LoadData();
        }

        public void LoadData()
        {
            if (File.Exists(savePath))
            {
                try {
                    string json = File.ReadAllText(savePath);
                    CurrentData = JsonUtility.FromJson<AppData>(json);
                } catch { CurrentData = new AppData(); SeedData(); }
            }
            else
            {
                CurrentData = new AppData();
                SeedData();
            }
        }

        public void SaveData()
        {
            string json = JsonUtility.ToJson(CurrentData, true);
            File.WriteAllText(savePath, json);
        }

        private void SeedData()
        {
            var p1 = new PatientRecord { id = "P001", name = "Test Patient A", age = "45", gender = "M" };
            CurrentData.patients.Add(p1);
            SaveData();
        }

        public void AddScanToPatient(string patientId, ScanRecord scan)
        {
            var p = CurrentData.patients.Find(x => x.id == patientId);
            if (p != null)
            {
                p.scanHistory.Add(scan);
                SaveData();
            }
        }
        
        public void LogEvent(string msg)
        {
            CurrentData.sessionLogs.Add($"[{System.DateTime.Now}] {msg}");
            // Optimization: Don't save on every log, maybe on Logout.
        }
    }
}
