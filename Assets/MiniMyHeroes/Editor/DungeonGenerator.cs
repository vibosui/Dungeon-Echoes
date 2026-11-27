using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace MiniMyHeroes {
    public static class DungeonGenerator {
        const string Folder="Assets/MiniMyHeroes/Generated";
        const string ScenePath=Folder+"/DungeonEchoes.unity";
        const string SettingsPath=Folder+"/Balance.asset";
        const string ModelPath="Assets/MiniMyHeroes/Art/Models/Artifact.fbx";
        [MenuItem("Mini MyHeroes/1 - Generate prototype scene")]
        public static void Generate() {
            if(EditorApplication.isPlayingOrWillChangePlaymode) {
                Debug.LogWarning("Exit Play Mode before generating.");
                return;
            }
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            if(File.Exists(ScenePath)&&!EditorUtility.DisplayDialog("Regenerate prototype?","This replaces the generated scene. The Balance asset and custom source scripts are preserved.","Regenerate","Cancel"))return;
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();
            var settings=AssetDatabase.LoadAssetAtPath<DungeonSettings>(SettingsPath);
            if(settings==null) {
                settings=ScriptableObject.CreateInstance<DungeonSettings>();
                AssetDatabase.CreateAsset(settings,SettingsPath);
            }
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var cameraObject=new GameObject("Main Camera");
            cameraObject.tag="MainCamera";
            cameraObject.transform.position=new Vector3(0,0,-10);
            var camera=cameraObject.AddComponent<Camera>();
            camera.orthographic=true;
            camera.orthographicSize=6.15f;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.035f,.045f,.075f);
            cameraObject.AddComponent<AudioListener>();
            var light=new GameObject("Artifact light");
            light.transform.rotation=Quaternion.Euler(35,-25,0);
            var l=light.AddComponent<Light>();
            l.type=LightType.Directional;
            l.intensity=1.2f;
            var root=new GameObject("Dungeon Game");
            var game=root.AddComponent<DungeonGame>();
            game.settings=settings;
            game.artifactModel=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if(!EditorSceneManager.SaveScene(scene,ScenePath)) {
                Debug.LogError("Could not save generated scene.");
                return;
            }
            var scenes=new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if(!scenes.Exists(x=>x.path==ScenePath))scenes.Add(new EditorBuildSettingsScene(ScenePath,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
            Selection.activeObject=settings;
            Debug.Log("Mini MyHeroes: scene generated. Press Play. Balance.asset selected. Blender model: "+(game.artifactModel!=null?"linked":"not imported yet"));
        }
        [MenuItem("Mini MyHeroes/2 - Link imported Blender artifact")]
        public static void Link() {
            var model=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if(model==null) {
                Debug.LogWarning("Run Blender script first. Expected: "+ModelPath);
                return;
            }var game=Object.FindObjectOfType<DungeonGame>();
            if(game==null) {
                Debug.LogWarning("Open generated scene first.");
                return;
            }Undo.RecordObject(game,"Link Blender artifact");
            game.artifactModel=model;
            EditorUtility.SetDirty(game);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Blender artifact linked. Save the scene (Ctrl+S).");
        }
    }
}
