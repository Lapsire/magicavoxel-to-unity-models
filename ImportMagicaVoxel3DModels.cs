using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;

public class ImportMagicaVoxel3DModels : EditorWindow
{
    // Consts
    private const string ASSETPATH = "Assets";
    // Styles
    GUIStyle labelStyle;
    GUIStyle boldLabelStyle;
    GUIStyle textFieldStyle;
    GUIStyle buttonStyle;
    // Import paths and options
    private ImportPaths Paths;
    private ImportOptions Options;

    // Structures
    private struct ImportPaths
    {
        public string ImportDirectory;
        public string SourceObjectPath;
        public string MeshesFolder;
        public string MeshAssetPath;
        public string MtlPath;
        public string SourceTexturePath;
        public string TexturesFolder;
        public string TextureAssetPath;
        public string MaterialsFolder;
        public string MaterialPath;
        public string PrefabPath;
    }
    private struct ImportOptions
    {
        public bool IsStatic;
        public bool IsScaled;
        public bool EnableInstancing;
        public int ShaderIndex;
        public Shader Shader;
        public string[] ShaderOptions;
        public Vector3 Size;
    }


    // Functions for the add-on
    [MenuItem("Edit/Import Magica Voxel Models")]
    public static void ShowWindow()
    {
        GetWindow<ImportMagicaVoxel3DModels>();
    }
    void OnEnable()
    {
        InitShaderOptions();
        InitStyles();
    }
    void OnGUI()
    {
        GUILayout.Label("Magica Voxels Models Importer", labelStyle);
        GUIImportOptions();
        GUIShaderSelector();
        GUIScaleVector();
        GUIImportButton();
    }
    private void TryImportModel()
    {
        PreparePaths();
        if (!CheckAndPrepareSelection(out GameObject sourceObject, out string objectName, out GameObject finalObject)) return;
        DeleteMtl();
        if (!ImportTexture()) return;
        if (!ImportMesh(sourceObject, finalObject)) return;
        if (!ImportMaterial(finalObject)) return;
        SaveAsPrefabAsset(finalObject);
    }
    private bool CheckAndPrepareSelection(out GameObject sourceObject, out string objectName, out GameObject finalObject)
    {
        // To check the selection
        if (Selection.activeObject == null)
        {
            Debug.LogWarning("You need to select an .obj object");
            sourceObject = null;
            objectName = null;
            finalObject = null;
            return false;
        }
        else if (!GetSelectedObjectExtension().Equals(".obj"))
        {
            Debug.LogWarning("You need to select an .obj object");
            sourceObject = null;
            objectName = null;
            finalObject = null;
            return false;
        }
        Debug.Log("Selected .obj at : " + Paths.SourceObjectPath + " Loading of the ressources.");
        // Affect old object object name and new object
        sourceObject = AssetDatabase.LoadAssetAtPath<GameObject>(Paths.SourceObjectPath);
        objectName = GetSelectedObjectName();
        finalObject = new GameObject(objectName);
        return true;
    }
    private string GetSelectedObjectExtension()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        return Path.GetExtension(path).ToLower();
    }
    private string GetSelectedObjectName()
    {
        string path = AssetDatabase.GetAssetPath(Selection.activeObject);
        return Path.GetFileNameWithoutExtension(path);
    }
    private string GetFullName()
    {
        return GetSelectedObjectName() + GetSelectedObjectExtension();
    }
    private void InitStyles()
    {
        // Label style init
        labelStyle = new GUIStyle(EditorStyles.label);
        labelStyle.fontSize = 20;
        labelStyle.alignment = TextAnchor.MiddleLeft;
        labelStyle.fixedWidth = 350;
        labelStyle.margin = new RectOffset(0, 0, 10, 20);
        labelStyle.fontStyle = FontStyle.Bold;

        // Bold label style init
        boldLabelStyle = new GUIStyle(EditorStyles.boldLabel);
        labelStyle.fontSize = 16;


        // TextField style init
        textFieldStyle = new GUIStyle(EditorStyles.textField);
        textFieldStyle.fixedWidth = 50;

        // Button style init
        buttonStyle = new GUIStyle(EditorStyles.miniButton);
        buttonStyle.fontSize = 12;
        buttonStyle.alignment = TextAnchor.MiddleCenter;
        buttonStyle.margin = new RectOffset(0, 0, 10, 20);
    }
    private void PreparePaths()
    {
        Paths = new ImportPaths();
        Paths.SourceObjectPath = AssetDatabase.GetAssetPath(Selection.activeObject);
        Paths.ImportDirectory = Path.GetDirectoryName(Paths.SourceObjectPath);
        Paths.MeshesFolder = Path.Combine(ASSETPATH, "Meshes");
        Paths.MeshAssetPath = Path.Combine(Paths.MeshesFolder, GetSelectedObjectName() + ".asset");
        Paths.MtlPath = Path.Combine(Paths.ImportDirectory, GetSelectedObjectName() + ".mtl");
        Paths.SourceTexturePath = Path.Combine(Paths.ImportDirectory, GetSelectedObjectName() + ".png");
        Paths.TexturesFolder = Path.Combine(ASSETPATH, "Textures");
        Paths.TextureAssetPath = Path.Combine(Paths.TexturesFolder, GetSelectedObjectName() + ".png");
        Paths.MaterialsFolder = Path.Combine(ASSETPATH, "Materials");
        Paths.MaterialPath = Path.Combine(Paths.MaterialsFolder, GetSelectedObjectName() + ".mat");
        Paths.PrefabPath = Path.Combine(Paths.ImportDirectory, GetSelectedObjectName() + ".prefab");
        Debug.Log("Paths imported with success.");
    }
    private bool ImportMesh(GameObject sourceObject, GameObject finalObject)
    {
        // Refresh the assets
        SaveAndRefreshAssets();
        // Get the MeshFilter
        MeshFilter sourceMeshFilter = sourceObject.GetComponentInChildren<MeshFilter>();
        if (sourceMeshFilter == null)
        {
            Debug.LogError("No MeshFilter found on the source object.");
            return false;
        }
        if (!AssetDatabase.IsValidFolder(Paths.MeshesFolder))
        {
            AssetDatabase.CreateFolder(ASSETPATH, "Meshes");
            Debug.Log("Meshes folder created.");
        }
        // Create the mesh asset
        Mesh meshAsset = UnityEngine.Object.Instantiate<Mesh>(sourceMeshFilter.sharedMesh);
        if (meshAsset == null)
        {
            Debug.LogError("MeshFilter found but Mesh is null.");
            return false;
        }
        AssetDatabase.CreateAsset(meshAsset, Paths.MeshAssetPath);
        // Refresh and save the assets to take in consideration the changes
        SaveAndRefreshAssets();
        // Apply the mesh
        MeshFilter finalMeshFilter = finalObject.AddComponent<MeshFilter>();
        finalMeshFilter.sharedMesh = meshAsset;
        if (finalMeshFilter == null)
        {
            Debug.LogError("The MeshFilter on the final object is null.");
            return false;
        }
        else if (finalMeshFilter.sharedMesh == null)
        {
            Debug.LogError("The Mesh on the MeshFilter is null.");
            return false;
        }
        Debug.Log("MeshFilter and Mesh imported with success.");
        // Refresh and save the assets to take in consideration the changes
        SaveAndRefreshAssets();
        return true;
    }
    private void DeleteMtl()
    {
        if (File.Exists(Paths.MtlPath))
        {
            bool deleteSuccess = AssetDatabase.DeleteAsset(Paths.MtlPath);
            if (deleteSuccess)
            {
                Debug.Log(".mtl file deleted with success : " + Paths.MtlPath);
            }
            else
            {
                Debug.LogWarning("Failed to delete .mtl file: " + Paths.MtlPath);
            }
        }
        else
        {
            Debug.LogWarning(".mtl file not found.");
        }
    }
    private bool ImportTexture()
    {
        SaveAndRefreshAssets();
        // Get the texture
        Texture2D textureAsset = AssetDatabase.LoadAssetAtPath<Texture2D>(Paths.SourceTexturePath);
        // Check texture
        if (textureAsset == null)
        {
            Debug.LogError("Failed to load texture at: " + Paths.SourceTexturePath);
            return false;
        }
        // Create Textures directory if not exist
        if (!AssetDatabase.IsValidFolder(Paths.TexturesFolder))
        {
            AssetDatabase.CreateFolder(ASSETPATH, "Textures");
            Debug.Log("Textures folder created");
        }
        // Move Texture2D asset on the Textures folder
        string error = AssetDatabase.MoveAsset(Paths.SourceTexturePath, Paths.TextureAssetPath);
        if (!string.IsNullOrEmpty(error))
        {
            Debug.Log("The texture can't be moved at: " + Paths.TextureAssetPath + " " + error);
            return false;
        }
        SaveAndRefreshAssets();
        return true;
    }
    private bool ImportMaterial(GameObject finalObject)
    {
        SaveAndRefreshAssets();
        // Create the new Material with the options for 3D model in the Materials folder
        Material material = new Material(Options.Shader);
        if (material == null)
        {
            Debug.Log("The import of the material with the shader specified can't be executed, try to check project settings.");
            return false;
        }
        material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Paths.TextureAssetPath);
        material.enableInstancing = Options.EnableInstancing;
        if (!AssetDatabase.IsValidFolder(Paths.MaterialsFolder))
        {
            AssetDatabase.CreateFolder(ASSETPATH, "Materials");
            Debug.Log("Materials folder created");
        }
        AssetDatabase.CreateAsset(material, Paths.MaterialPath);

        // Affect the Material to the new GameObject MeshRenderer
        MeshRenderer meshRendererTarget = finalObject.AddComponent<MeshRenderer>();
        meshRendererTarget.sharedMaterial = material;
        SaveAndRefreshAssets();
        return true;
    }
    private void SaveAndRefreshAssets()
    {
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
    private void SaveAsPrefabAsset(GameObject finalObject)
    {
        // Save the new object
        finalObject.isStatic = Options.IsStatic;
        PrefabUtility.SaveAsPrefabAsset(finalObject, Paths.PrefabPath);
        if (Options.IsScaled)
        {
            ImportScale(finalObject);
        }
        SaveAndRefreshAssets();
        Debug.Log("The prefab has been imported.");

        // Delete the old object
        if (EditorUtility.DisplayDialog("Delete source object", "Do you want to delete the source object ?", "Yes", "No"))
        {
            AssetDatabase.DeleteAsset(Paths.SourceObjectPath);
            SaveAndRefreshAssets();
        }

        // Delete the instance in memory
        UnityEngine.Object.DestroyImmediate(finalObject);
    }
    private void InitShaderOptions()
    {
        Options.ShaderOptions = new string[] { "URP/Lit", "URP/Unlit", "Standard" };
    }
    private void GUIImportOptions()
    {
        // Import Options
        GUILayout.Label("Import Options", boldLabelStyle);
        Options.IsStatic = EditorGUILayout.Toggle("Mark as Static", Options.IsStatic);
        Options.IsScaled = EditorGUILayout.Toggle("Scale to Unity", Options.IsScaled);
        Options.EnableInstancing = EditorGUILayout.Toggle("Enable GPU Instancing", Options.EnableInstancing);
    }
    private void GUIShaderSelector()
    {
        Options.ShaderIndex = EditorGUILayout.Popup("Shader", Options.ShaderIndex, Options.ShaderOptions);
        switch (Options.ShaderIndex)
        {
            case 0:
                Options.Shader = Shader.Find("Universal Render Pipeline/Lit");
                break;
            case 1:
                Options.Shader = Shader.Find("Universal Render Pipeline/Unlit");
                break;
            case 2:
                Options.Shader = Shader.Find("Standard");
                break;
        }
    }
    private void GUIScaleVector()
    {
        Options.Size = EditorGUILayout.Vector3Field("Scale XYZ", Options.Size);
    }
    private void GUIImportButton()
    {
        if (GUILayout.Button("Import Model Selected", buttonStyle))
        {
            TryImportModel();
        }
    }
    private void ImportScale(GameObject finalObject)
    {
        finalObject.transform.localScale = new Vector3(10 / Options.Size.x, 10 / Options.Size.y, 10 / Options.Size.z);
    }
}

