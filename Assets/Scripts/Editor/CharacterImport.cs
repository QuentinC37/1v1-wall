// Import settings for the animated characters (Assets/Resources/Characters, Quaternius pack):
// Legacy animation, so CharacterBody can play the clips by name without an Animator Controller.
using UnityEditor;

namespace Wall1v1.EditorTools
{
    public class CharacterImport : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.Replace('\\', '/').Contains("/Resources/Characters/")) return;
            var mi = assetImporter as ModelImporter;
            if (mi == null) return;
            mi.animationType = ModelImporterAnimationType.Legacy;
            mi.importAnimation = true;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importBlendShapes = false;
        }
    }
}
