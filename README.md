# MagicaVoxel 3D Models Importer – Unity Editor Plugin

## Description

MagicaVoxel 3D Models Importer is a Unity plugin that simplifies importing 3D models created with MagicaVoxel. It automates the creation of prefabs with meshes, textures, and materials, while offering options like shader selection, scaling, and GPU instancing support.

This plugin is designed for Unity developers who want to quickly bring voxel models into their projects without manually configuring materials or prefabs.

## Features

- Automatic import of .obj files exported from MagicaVoxel.
- Handles associated .png textures.
- Automatically creates materials and assigns them to the MeshRenderer.
- Supports multiple shaders (URP Lit, URP Unlit, Standard).
- Option to mark imported objects as static.
- Option to enable GPU Instancing.
- Automatic scaling to fit Unity units.
- Creates and saves a prefab ready to use.
- Optional deletion of the source object after import.

## Installation

Copy the file ImportMagicaVoxel3DModels.cs into the Editor folder of your Unity project:

```
Assets/Editor/ImportMagicaVoxel3DModels.cs
```

Important: The script must be in an Editor folder to work correctly.

Ensure your .obj models and .png textures are imported into your Unity project.

If you are using Universal Render Pipeline (URP), URP shaders are available. Otherwise, the plugin will fall back to the Standard shader.

## Usage

1. In Unity, select the .obj model you want to import in the Project Window.
2. Open the plugin from the menu:

```
Edit > Import Magica Voxel Models
```

The Importer Window will appear. Here you can:

- Toggle Mark as Static.
- Toggle Scale to Unity.
- Toggle Enable GPU Instancing.
- Select the desired Shader.
- Adjust the Scale XYZ vector if scaling is enabled.

Click Import Model Selected to import the model. The plugin will:

- Copy the texture to Assets/Textures.
- Create a material in Assets/Materials.
- Create a mesh asset in Assets/Meshes.
- Generate a prefab in the same folder as the original .obj.

After import, you will have a fully set up prefab with mesh, material, and texture applied. You can optionally delete the original .obj file.
