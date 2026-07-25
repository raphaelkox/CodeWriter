using System.IO;
using UnityEngine;
using UnityEditor;

namespace KXL {
    public static class CodeWriterExample
    {
        static string outputFolderPath = $"{Directory.GetCurrentDirectory()}/Assets/Scripts";
        static string outputFileName = "CodeGenerated.cs";

        [MenuItem("Tools/Generate CodeWriter test")]
        public static void GenerateCodeFile()
        {
            FileInfo fi;
            string managerOutputFilePath = $"{outputFolderPath}/{outputFileName}";
            fi = new FileInfo(managerOutputFilePath);

            using (TextWriter tw = new StreamWriter(fi.Open(FileMode.Create)))
            {
                CodeWriter cw = new CodeWriter(tw, true);

                cw.WriteUsing("System", "System.Collections.Generic", "UnityEngine");

                cw.WriteNameSpace("KXL");

                cw.WriteEnum("EnemyStateID", "Idle", "Move", "Track", "Hurt");

                CodeWriter.ClassHeaderBuilder enemyClass = new("EnemyFSM");
                cw.WriteClassHeader(enemyClass);
                cw.WriteProtectedField("int", "health");
                cw.EndClass();

                cw.WriteInterfaceHeader("IDamageable");
                cw.WriteInterfaceFunction("TakeDamage", "void", new()
                {
                    ("float", "damageAmount"),
                    ("bool", "pushDamage")
                });
                cw.EndInterface();

                cw.WriteInterfaceHeader("IShakeable");
                cw.WriteInterfaceFunction("ReceiveImpulse", "void", new()
                {
                    ("float", "intensity"),
                });
                cw.EndInterface();

                CodeWriter.ClassHeaderBuilder skeletonClass = new("SkeletonFSM");

                skeletonClass.WithParent("EnemyFSM");
                skeletonClass.WithInterfaces("IDamageable", "IShakeable");
                cw.WriteClassHeader(skeletonClass);

                CodeWriter.FieldBuilder rigidBody = 
                    new CodeWriter.FieldBuilder("Rigidbody2D","rb")
                    .AsProtected()
                    .AsSerialized()
                    .AsAutomaticProperty(true);
                cw.WriteField(rigidBody);

                cw.WriteProtectedField("int", "boneAmmo");

                CodeWriter.FunctionHeaderBuilder trackFunc = new("Track");
                trackFunc.AsProtected().AsVirtual().WithReturnType("Vector3");
                trackFunc.WithParameters(
                    ("Vector3", "target"),
                    ("float", "deacayTime")
                );
                cw.WriteFunctionHeader(trackFunc);

                cw.StartCommentBlock("placeholde function body");
                cw.WriteComment("some more lines");
                cw.WriteComment("for visual clarity");
                cw.EndCommentBlock("also demonstrating the comment block");
                cw.WriteLine("return Vector3.zero;");

                cw.EndFunction();

                cw.EndClass();

                cw.EndNamespace();
            }

            AssetDatabase.SaveAssets();

            Debug.Log("Code generation finished!");
        }
    }
}