using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const int SaveVersion = 1;

    private static SaveData currentData;

    private static bool canSave;
    private static bool primaryIsValid;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");
    private static string BackupPath => SavePath + ".bak";
    private static string TemporaryPath => SavePath + ".tmp";

    // INITIALIZATION

    public static int Initialize(int startingGold)
    {
        canSave = true;
        primaryIsValid = false;

        Debug.Log($"Save file location: {SavePath}");

        if (TryReadSave(SavePath, out currentData))
        {
            primaryIsValid = true;

            Debug.Log($"Save loaded. Total Gold: {currentData.totalGold}");

            return currentData.totalGold;
        }

        if (TryReadSave(BackupPath, out currentData))
        {
            Debug.LogWarning("Primary save unavailable. Loaded backup save.");

            Save();

            return currentData.totalGold;
        }

        currentData = new SaveData
        {
            version = SaveVersion,
            totalGold = Mathf.Max(0, startingGold)
        };

        if (File.Exists(SavePath) || File.Exists(BackupPath))
        {
            canSave = false;

            Debug.LogError("Existing save files could not be loaded. Saving is disabled to protect existing data.");
        }
        else
        {
            Debug.Log("No existing save found. Creating new save.");

            Save();
        }

        return currentData.totalGold;
    }

    // GOLD

    public static void SaveGold(int totalGold)
    {
        if (currentData == null)
        {
            Debug.LogError("SaveSystem has not been initialized.");
            return;
        }

        currentData.totalGold = Mathf.Max(0, totalGold);

        Save();
    }

    // SOUL BRANDS

    public static bool IsSoulBrandUnlocked(string brandId)
    {
        if (currentData == null || string.IsNullOrWhiteSpace(brandId))
            return false;

        return currentData.unlockedRuneIds.Contains(brandId);
    }

    public static bool TryPurchaseSoulBrand(string brandId, int cost)
    {
        if (currentData == null || !canSave)
            return false;

        if (string.IsNullOrWhiteSpace(brandId) || cost <= 0)
            return false;

        if (IsSoulBrandUnlocked(brandId))
            return false;

        if (currentData.totalGold < cost)
            return false;

        SaveData updatedData = new SaveData
        {
            version = currentData.version,
            totalGold = currentData.totalGold - cost,
            unlockedRuneIds = new List<string>(currentData.unlockedRuneIds)
        };

        updatedData.unlockedRuneIds.Add(brandId);

        if (!Save(updatedData))
            return false;

        currentData = updatedData;

        return true;
    }

    // LOADING

    private static bool TryReadSave(string path, out SaveData data)
    {
        data = null;

        if (!File.Exists(path))
            return false;

        try
        {
            string json = File.ReadAllText(path);

            SaveData loadedData = new SaveData();

            JsonUtility.FromJsonOverwrite(json, loadedData);

            if (loadedData.version != SaveVersion || loadedData.totalGold < 0)
                throw new InvalidDataException("Invalid or unsupported save data.");

            if (loadedData.unlockedRuneIds == null)
                loadedData.unlockedRuneIds = new System.Collections.Generic.List<string>();

            data = loadedData;

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Failed to load save: {path}\n{exception.Message}");

            return false;
        }
    }

    // SAVING

    private static void Save()
    {
        Save(currentData);
    }

    private static bool Save(SaveData data)
    {
        if (!canSave || data == null)
            return false;

        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);

            string json = JsonUtility.ToJson(data, true);

            File.WriteAllText(TemporaryPath, json);

            if (File.Exists(SavePath))
            {
                File.Replace(TemporaryPath, SavePath, primaryIsValid ? BackupPath : null);
            }
            else
            {
                File.Move(TemporaryPath, SavePath);
            }

            primaryIsValid = true;

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to save game: {exception.Message}");

            return false;
        }
    }

    public static bool TryResetSave()
    {
        SaveData freshData = new SaveData
        {
            version = SaveVersion,
            totalGold = 0,
            unlockedRuneIds = new List<string>()
        };

        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);

            string json = JsonUtility.ToJson(freshData, true);

            File.WriteAllText(TemporaryPath, json);

            // Remove the old backup so progression cannot be restored.
            File.Delete(BackupPath);

            // Replace the existing save without backing it up.
            if (File.Exists(SavePath))
                File.Replace(TemporaryPath, SavePath, null);
            else
                File.Move(TemporaryPath, SavePath);

            currentData = freshData;
            canSave = true;
            primaryIsValid = true;

            Debug.Log("Save file successfully reset.");

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to reset save file: {exception.Message}");

            return false;
        }
    }
}