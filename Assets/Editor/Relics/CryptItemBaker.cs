using System.IO;
using UnityEditor;
using UnityEngine;

// Only the baked sprites and meshes ship in the player. Updating the existing assets
// in place keeps all references in the item variants, collection and shop stable.
internal static class CryptItemBaker
{
    internal const string Output="Assets/Models/CryptRelics/";
    internal static readonly string[] Names={
        "book1","book2","book3","book4","Goblet1","Goblet2","Goblet3","Goblet4",
        "Totem1","Totem2","Totem3","Totem4","Vaza1","Vaza2","Vaza3","Vaza4",
        "Ghost1","Ghost2","Ghost3","Ghost4","Pickaxe","Pumpkin",
        "Picklock","GhostTrap","Heal","Brave","Portal"
    };

    [MenuItem("LD58/Rebuild crypt items")]
    public static void Rebuild()
    {
        if(!AssetDatabase.IsValidFolder(Output.TrimEnd('/')))
            AssetDatabase.CreateFolder("Assets/Models","CryptRelics");
        foreach(var id in Names)
        {
            var shape=new CryptSculpt(id);
            Mesh mesh=shape.Bake(id);
            if(shape.Height>0)
            {
                var file=Output+id+".asset";
                var previous=AssetDatabase.LoadAssetAtPath<Mesh>(file);
                if(previous)
                {
                    EditorUtility.CopySerialized(mesh,previous);
                    EditorUtility.SetDirty(previous);
                    Object.DestroyImmediate(mesh);
                }
                else AssetDatabase.CreateAsset(mesh,file);
            }
            else Object.DestroyImmediate(mesh);
            var sprite=shape.Portrait();
            var png=Output+id+".png";
            File.WriteAllBytes(png,sprite.EncodeToPNG());
            Object.DestroyImmediate(sprite);
            AssetDatabase.ImportAsset(png,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(png);
            if(importer.textureType==TextureImporterType.Sprite) continue;
            importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Single;
            importer.mipmapEnabled=false;
            importer.filterMode=FilterMode.Bilinear;
            importer.alphaIsTransparency=true;
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
        AssetDatabase.SaveAssets();
    }
}
