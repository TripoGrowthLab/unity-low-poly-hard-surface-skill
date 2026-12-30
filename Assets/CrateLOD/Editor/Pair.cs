// Editor-only utility for a rigid, single-material FBX pair.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CrateLOD
{
    public static class Pair
    {
        const string Sample = "Assets/CrateLOD/Example";
        const string Menu = "Tools/Field Crate LOD/";
        const int FarLimit = 2400;

        static void Check(bool pass, string message)
        {
            if (!pass) throw new InvalidOperationException(message);
        }

        [MenuItem(Menu + "Build sample")]
        public static void SamplePair() => Selection.activeObject = Build(Sample);

        [MenuItem(Menu + "Build selected folder")]
        public static void SelectedPair()
        {
            var dir = AssetDatabase.GetAssetPath(Selection.activeObject);
            Check(dir.StartsWith("Assets/") && AssetDatabase.IsValidFolder(dir),
                  "Select a folder under Assets with Near and Far FBXs and maps.");
            Selection.activeObject = Build(dir);
        }

        static Texture2D Map(string path, bool normal)
        {
            var matches = new[] { ".png", ".jpg", ".jpeg" }.Select(ext => path + ext)
                .Where(File.Exists).ToArray();
            Check(matches.Length == 1, "Need exactly one PNG or JPEG at " + path);
            var importer = AssetImporter.GetAtPath(matches[0]) as TextureImporter;
            Check(importer, "Texture import failed " + path);
            if (normal && importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.convertToNormalmap = false;
                importer.SaveAndReimport();
            }
            var image = AssetDatabase.LoadAssetAtPath<Texture2D>(matches[0]);
            Check(image, "Map failed to load " + path);
            return image;
        }

        static Renderer Load(Transform root, string folder, string name, Shader shader)
        {
            var path = folder + "/" + name;
            var source = AssetDatabase.LoadAssetAtPath<GameObject>(path + ".fbx");
            Check(source, "Missing " + path + ".fbx");
            var copy = Object.Instantiate(source, root, false);
            copy.name = name;
            var renderers = copy.GetComponentsInChildren<MeshRenderer>();
            Check(renderers.Length == 1, "Supply one mesh in " + path);
            var renderer = renderers[0];
            var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
            Check(mesh && mesh.subMeshCount == 1 && mesh.HasVertexAttribute(
                UnityEngine.Rendering.VertexAttribute.TexCoord0), "Need one UV-mapped submesh.");
            var color = Map(path + "Color", false);
            var normal = Map(path + "Normal", true);
            var mat = new Material(shader) { name = name, mainTexture = color };
            mat.SetTexture("_BumpMap", normal);
            mat.EnableKeyword("_NORMALMAP");
            mat.SetFloat("_Glossiness", 0.3f);
            renderer.sharedMaterial = mat;
            return renderer;
        }

        public static long Triangles(Renderer r) =>
            r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3;

        static void Validate(Renderer near, Renderer far)
        {
            var a = near.bounds;
            var b = far.bounds;
            var size = Mathf.Max(a.size.x, a.size.y, a.size.z);
            Check(size > 0 && Triangles(near) > Triangles(far) && Triangles(far) > 0 &&
                  Triangles(far) <= FarLimit, "Far mesh must be lighter and under the triangle cap.");
            Check(Mathf.Abs(a.min.y) < size * .005f && Mathf.Abs(b.min.y) < size * .005f,
                  "Recenter the ground pivot before import.");
            Check((a.center - b.center).magnitude < size * .012f,
                  "LOD change shifts the box. Align both pivots.");
            Check((a.size - b.size).magnitude < size * .025f,
                  "Box dimensions changed. Use a less aggressive reduction.");
        }



        public static GameObject Build(string folder)
        {
            Check(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline == null,
                  "This sample material expects the Built-in Render Pipeline.");
            var shader = Shader.Find("Standard");
            Check(shader, "Standard shader unavailable.");
            var root = new GameObject("CrateLOD");
            try
            {
                var a = Load(root.transform, folder, "Near", shader);
                var b = Load(root.transform, folder, "Far", shader);
                Validate(a, b);
                var lod = root.AddComponent<LODGroup>();
                lod.SetLODs(new[] { new LOD(.35f, new[] { a }), new LOD(.015f, new[] { b }) });
                lod.RecalculateBounds();
                var box = root.AddComponent<BoxCollider>();
                box.center = a.bounds.center;
                box.size = a.bounds.size;
                var target = AssetDatabase.GenerateUniqueAssetPath(folder + "/CrateLOD");
                Check(AssetDatabase.CreateFolder(folder, Path.GetFileName(target)) != "",
                      "Could not create the prefab output directory.");
                AssetDatabase.CreateAsset(a.sharedMaterial, target + "/Near.mat");
                AssetDatabase.CreateAsset(b.sharedMaterial, target + "/Far.mat");
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, target + "/CrateLOD.prefab");
                Check(prefab, "Prefab save failed.");
                AssetDatabase.SaveAssets();
                Debug.Log("CrateLOD saved " + target + " (" + Triangles(a) + " / " + Triangles(b) + " triangles)");
                return prefab;
            }
            finally
            {
                foreach (var r in root.GetComponentsInChildren<MeshRenderer>())
                    if (r.sharedMaterial && !EditorUtility.IsPersistent(r.sharedMaterial))
                        Object.DestroyImmediate(r.sharedMaterial);
                Object.DestroyImmediate(root);
            }
        }

        // Integration check. This never edits the user's scene or an existing prefab.
        public static void Verify()
        {
            var asset = Build(Sample);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GetAssetPath(asset));
            var instance = Object.Instantiate(prefab);
            try
            {
                var lod = instance.GetComponent<LODGroup>();
                Check(lod && lod.lodCount == 2, "Expected two LODs after saving.");
                var pair = lod.GetLODs().Select(x => x.renderers.Single()).ToArray();
                Validate(pair[0], pair[1]);
                foreach (var r in pair)
                    Check(r.sharedMaterial.mainTexture && r.sharedMaterial.GetTexture("_BumpMap"),
                          "Color or normal lost on reload.");
                var box = instance.GetComponent<BoxCollider>();
                Check(box && (box.size - pair[0].bounds.size).sqrMagnitude < .000001f,
                      "Box must match the near mesh.");
                pair[1].transform.position += Vector3.up * pair[0].bounds.size.y;
                bool rejected = false;
                try { Validate(pair[0], pair[1]); }
                catch (InvalidOperationException) { rejected = true; }
                Check(rejected, "A lifted far mesh should fail.");
                Debug.Log("PAIR PASS CrateLOD near=" + Triangles(pair[0]) +
                          " far=" + Triangles(pair[1]) + " maps=ok lifted=rejected" +
                          " size=" + pair[0].bounds.size.ToString("F4"));
            }
            finally { Object.DestroyImmediate(instance); }
        }
    }
}
