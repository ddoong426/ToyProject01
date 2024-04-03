using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DataHandler
{
    private string directoryPath = "";
    private string fileName = "";

    public DataHandler(string directoryPath, string fileName)
    {
        this.directoryPath = directoryPath;
        this.fileName = fileName;
    }

    public void DataSave(GameData _data)
    {
        string dataPath = Path.Combine(directoryPath, fileName);

        try
        {
            Debug.Log(dataPath);

            Directory.CreateDirectory(Path.GetDirectoryName(dataPath));
            string serializeData = JsonUtility.ToJson(_data, true); // true : 줄바꿈해준상태로 저장해줌.    
            
            using (FileStream stream = new FileStream(dataPath,FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(serializeData);
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogError("애러 발생" + dataPath + '\n' + e);
        }
    }

    public GameData DataLoad()
    {
        string dataPath = Path.Combine(directoryPath, fileName);
        GameData loadData = null;

        if (File.Exists(dataPath)) // 해당 경로에 파일이 없으면 null을 반환.
        {
            try
            {
                string dataToLoad = "";

                using (FileStream stream = new FileStream(dataPath, FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                loadData = JsonUtility.FromJson<GameData>(dataToLoad);
            }
            catch (Exception e)
            {
                Debug.LogError("애러 발생" + dataPath + '\n' + e);
            }
        }


        return loadData;
    }

    public void DataDelete()
    {
        string delePath = Path.Combine(directoryPath, fileName);

        if (File.Exists(delePath))
        {
            File.Delete(delePath);
        }
    }

    public bool CheckFileExists(string dir, string file)
    {
        if (File.Exists(Path.Combine(dir, file)))
        {
            return true;
        }

        return false;
    }
}
